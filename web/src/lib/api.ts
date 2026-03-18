import axios, { AxiosError, AxiosInstance } from 'axios';
import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  User,
  Job,
  JobSummary,
  CreateJobRequest,
  Quote,
  QuoteSummary,
  CreateQuoteRequest,
  EscrowAccount,
  EscrowTransaction,
  FundEscrowRequest,
  FundEscrowResponse,
  ReleaseEscrowRequest,
  ReleaseEscrowResponse,
  EscrowStatusResponse,
  Wallet,
  WalletSummary,
  WalletTransaction,
  Payout,
  PayoutSummary,
  WithdrawalRequest,
  ConversationSummary,
  Conversation,
  Message,
  SendMessageRequest,
  StartConversationRequest,
  Notification,
  NotificationSummary,
  PagedResult,
  ClientProfile,
  TradieProfile,
  ApiError,
  UserRole,
  Review,
  ReviewSummary,
  CreateReviewRequest,
  TradieRespondRequest,
  TradieRatingSummary,
  MilestoneDetail,
  MilestoneProgress,
  SubmitMilestoneRequest,
  ApproveMilestoneRequest,
  RejectMilestoneRequest,
} from '@/types';

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5175/api';

class ApiClient {
  private client: AxiosInstance;

  constructor() {
    this.client = axios.create({
      baseURL: API_URL,
      headers: {
        'Content-Type': 'application/json',
      },
      // Send HttpOnly cookies with every request
      withCredentials: true,
    });

    // Response interceptor for error handling and token refresh
    this.client.interceptors.response.use(
      (response) => response,
      async (error: AxiosError<ApiError>) => {
        if (error.response?.status === 401 && error.config && !('_retry' in error.config)) {
          // Mark to prevent infinite retry loops
          (error.config as Record<string, unknown>)._retry = true;
          try {
            // Refresh token is sent via HttpOnly cookie automatically
            await this.client.post('/auth/refresh');
            // Retry the original request (new cookie is set by server)
            return this.client.request(error.config);
          } catch {
            // Refresh failed - redirect to login
            if (typeof window !== 'undefined') {
              window.location.href = '/login';
            }
          }
        }

        // Extract meaningful error message from server response
        if (error.response?.data) {
          const data = error.response.data;
          // Handle ErrorResponse { message: "..." }
          if (data.message) {
            error.message = data.message;
          }
          // Handle ValidationProblemDetails { title: "...", errors: { ... } }
          else if (data.errors) {
            const messages = Object.values(data.errors).flat();
            error.message = messages.join('. ') || error.message;
          }
        }

        return Promise.reject(error);
      }
    );
  }

  // ── Auth endpoints ──────────────────────────────────────────────

  async login(data: LoginRequest): Promise<AuthResponse> {
    const response = await this.client.post<AuthResponse>('/auth/login', data);
    return response.data;
  }

  async register(data: RegisterRequest): Promise<AuthResponse> {
    const response = await this.client.post<AuthResponse>('/auth/register', data);
    return response.data;
  }

  async refreshToken(): Promise<AuthResponse> {
    // Refresh token is in HttpOnly cookie, sent automatically
    const response = await this.client.post<AuthResponse>('/auth/refresh');
    return response.data;
  }

  async logout(): Promise<void> {
    try {
      await this.client.post('/auth/logout');
    } catch {
      // Ignore errors during logout - cookies cleared server-side
    }
  }

  async getCurrentUser(): Promise<User> {
    interface MeResponse {
      id?: string;
      userId?: string;
      email: string;
      firstName: string;
      lastName: string;
      phoneNumber?: string;
      role?: string;
      roles?: string[];
      isEmailVerified?: boolean;
      isPhoneVerified?: boolean;
      createdAt?: string;
      updatedAt?: string;
    }
    const response = await this.client.get<MeResponse>('/auth/me');
    const data = response.data;
    const userRole = data.role || (data.roles && data.roles[0]) || 'Client';
    return {
      id: data.id || data.userId || '',
      email: data.email,
      firstName: data.firstName,
      lastName: data.lastName,
      phoneNumber: data.phoneNumber,
      role: userRole as UserRole,
      isEmailVerified: data.isEmailVerified ?? false,
      isPhoneVerified: data.isPhoneVerified ?? false,
      createdAt: data.createdAt || new Date().toISOString(),
      updatedAt: data.updatedAt || new Date().toISOString(),
    };
  }

  // ── Profile endpoints ───────────────────────────────────────────

  async getClientProfile(): Promise<ClientProfile> {
    const response = await this.client.get<ClientProfile>('/profiles/client');
    return response.data;
  }

  async getTradieProfile(): Promise<TradieProfile> {
    const response = await this.client.get<TradieProfile>('/profiles/tradie');
    return response.data;
  }

  async updateClientProfile(data: Partial<ClientProfile>): Promise<ClientProfile> {
    const response = await this.client.put<ClientProfile>('/profiles/client', data);
    return response.data;
  }

  async updateTradieProfile(data: Partial<TradieProfile>): Promise<TradieProfile> {
    const response = await this.client.put<TradieProfile>('/profiles/tradie', data);
    return response.data;
  }

  // ── Job endpoints ───────────────────────────────────────────────

  /** Search/list published jobs (public). */
  async searchJobs(params?: {
    category?: string;
    location?: string;
    page?: number;
    pageSize?: number;
  }): Promise<PagedResult<JobSummary>> {
    const response = await this.client.get<PagedResult<JobSummary>>('/jobs', { params });
    return response.data;
  }

  /** Get current client's own jobs. */
  async getMyJobs(): Promise<JobSummary[]> {
    const response = await this.client.get<JobSummary[]>('/jobs/my');
    return response.data;
  }

  /** Get single job by ID. */
  async getJob(id: string): Promise<Job> {
    const response = await this.client.get<Job>(`/jobs/${id}`);
    return response.data;
  }

  async createJob(data: CreateJobRequest): Promise<Job> {
    const response = await this.client.post<Job>('/jobs', data);
    return response.data;
  }

  async updateJob(id: string, data: Partial<CreateJobRequest>): Promise<Job> {
    const response = await this.client.put<Job>(`/jobs/${id}`, data);
    return response.data;
  }

  async publishJob(id: string): Promise<Job> {
    const response = await this.client.post<Job>(`/jobs/${id}/publish`);
    return response.data;
  }

  async cancelJob(id: string): Promise<Job> {
    const response = await this.client.post<Job>(`/jobs/${id}/cancel`);
    return response.data;
  }

  // ── Quote endpoints ─────────────────────────────────────────────

  /** Submit a quote for a job (tradie). */
  async createQuote(jobId: string, data: Omit<CreateQuoteRequest, 'jobId'>): Promise<Quote> {
    const response = await this.client.post<Quote>(`/jobs/${jobId}/quotes`, {
      jobId,
      ...data,
    });
    return response.data;
  }

  /** Get quotes for a specific job. */
  async getQuotesForJob(jobId: string): Promise<QuoteSummary[]> {
    const response = await this.client.get<QuoteSummary[]>(`/jobs/${jobId}/quotes`);
    return response.data;
  }

  /** Get single quote by ID. */
  async getQuote(id: string): Promise<Quote> {
    const response = await this.client.get<Quote>(`/quotes/${id}`);
    return response.data;
  }

  /** Get current tradie's submitted quotes. */
  async getMyQuotes(): Promise<QuoteSummary[]> {
    const response = await this.client.get<QuoteSummary[]>('/quotes/my');
    return response.data;
  }

  async acceptQuote(quoteId: string): Promise<Quote> {
    const response = await this.client.post<Quote>(`/quotes/${quoteId}/accept`);
    return response.data;
  }

  async rejectQuote(quoteId: string, reason?: string): Promise<Quote> {
    const response = await this.client.post<Quote>(`/quotes/${quoteId}/reject`, { reason });
    return response.data;
  }

  async withdrawQuote(quoteId: string): Promise<Quote> {
    const response = await this.client.post<Quote>(`/quotes/${quoteId}/withdraw`);
    return response.data;
  }

  // ── Escrow endpoints ────────────────────────────────────────────

  async getEscrow(jobId: string): Promise<EscrowAccount> {
    const response = await this.client.get<EscrowAccount>(`/jobs/${jobId}/escrow`);
    return response.data;
  }

  async getEscrowTransactions(jobId: string): Promise<EscrowTransaction[]> {
    const response = await this.client.get<EscrowTransaction[]>(`/jobs/${jobId}/escrow/transactions`);
    return response.data;
  }

  async fundEscrow(jobId: string, data: FundEscrowRequest): Promise<FundEscrowResponse> {
    const response = await this.client.post<FundEscrowResponse>(`/jobs/${jobId}/escrow/fund`, data);
    return response.data;
  }

  async releaseEscrow(jobId: string, data: ReleaseEscrowRequest): Promise<ReleaseEscrowResponse> {
    const response = await this.client.post<ReleaseEscrowResponse>(`/jobs/${jobId}/escrow/release`, data);
    return response.data;
  }

  async refundEscrow(jobId: string, data?: { idempotencyKey: string; amount?: number; reason?: string }): Promise<EscrowAccount> {
    const response = await this.client.post<EscrowAccount>(`/jobs/${jobId}/escrow/refund`, data);
    return response.data;
  }

  async getEscrowStatus(jobId: string): Promise<EscrowStatusResponse> {
    const response = await this.client.get<EscrowStatusResponse>(`/jobs/${jobId}/escrow/status`);
    return response.data;
  }

  // ── Wallet endpoints ────────────────────────────────────────────

  async getWallet(): Promise<Wallet> {
    const response = await this.client.get<Wallet>('/wallet');
    return response.data;
  }

  async getWalletSummary(): Promise<WalletSummary> {
    const response = await this.client.get<WalletSummary>('/wallet/summary');
    return response.data;
  }

  async getWalletTransactions(params?: { page?: number; pageSize?: number }): Promise<PagedResult<WalletTransaction>> {
    const response = await this.client.get<PagedResult<WalletTransaction>>('/wallet/transactions', { params });
    return response.data;
  }

  async requestWithdrawal(data: WithdrawalRequest): Promise<Payout> {
    const response = await this.client.post<Payout>('/wallet/withdraw', data);
    return response.data;
  }

  async getWithdrawals(): Promise<PayoutSummary[]> {
    const response = await this.client.get<PayoutSummary[]>('/wallet/withdrawals');
    return response.data;
  }

  async getWithdrawalDetail(payoutId: string): Promise<Payout> {
    const response = await this.client.get<Payout>(`/wallet/withdrawals/${payoutId}`);
    return response.data;
  }

  async cancelWithdrawal(payoutId: string): Promise<Payout> {
    const response = await this.client.post<Payout>(`/wallet/withdrawals/${payoutId}/cancel`);
    return response.data;
  }

  // ── Messaging endpoints ─────────────────────────────────────────

  async getConversations(): Promise<ConversationSummary[]> {
    const response = await this.client.get<ConversationSummary[]>('/conversations');
    return response.data;
  }

  async getConversation(id: string): Promise<Conversation> {
    const response = await this.client.get<Conversation>(`/conversations/${id}`);
    return response.data;
  }

  async sendMessage(conversationId: string, data: SendMessageRequest): Promise<Message> {
    const response = await this.client.post<Message>(`/conversations/${conversationId}/messages`, data);
    return response.data;
  }

  async markConversationAsRead(conversationId: string): Promise<void> {
    await this.client.post(`/conversations/${conversationId}/read`);
  }

  async startConversation(jobId: string, data: StartConversationRequest): Promise<Conversation> {
    const response = await this.client.post<Conversation>(`/jobs/${jobId}/conversations`, data);
    return response.data;
  }

  // ── Notification endpoints ──────────────────────────────────────

  async getNotifications(params?: { isRead?: boolean; page?: number; pageSize?: number }): Promise<PagedResult<Notification>> {
    const response = await this.client.get<PagedResult<Notification>>('/notifications', { params });
    return response.data;
  }

  async getUnreadNotificationCount(): Promise<NotificationSummary> {
    const response = await this.client.get<NotificationSummary>('/notifications/unread-count');
    return response.data;
  }

  async markNotificationAsRead(id: string): Promise<void> {
    await this.client.post(`/notifications/${id}/read`);
  }

  async markAllNotificationsAsRead(): Promise<void> {
    await this.client.post('/notifications/read-all');
  }

  // ── Milestone endpoints ────────────────────────────────────────

  /** Get all milestones for a job, ordered by sequence. */
  async getMilestones(jobId: string): Promise<MilestoneDetail[]> {
    const response = await this.client.get<MilestoneDetail[]>(`/jobs/${jobId}/milestones`);
    return response.data;
  }

  /** Get milestone progress summary for a job. */
  async getMilestoneProgress(jobId: string): Promise<MilestoneProgress> {
    const response = await this.client.get<MilestoneProgress>(`/jobs/${jobId}/milestones/progress`);
    return response.data;
  }

  /** Get a single milestone by ID. */
  async getMilestone(milestoneId: string): Promise<MilestoneDetail> {
    const response = await this.client.get<MilestoneDetail>(`/milestone/${milestoneId}`);
    return response.data;
  }

  /** Tradie marks a milestone as started. */
  async startMilestone(milestoneId: string): Promise<MilestoneDetail> {
    const response = await this.client.post<MilestoneDetail>(`/milestone/${milestoneId}/start`);
    return response.data;
  }

  /** Tradie submits a milestone for client review with evidence. */
  async submitMilestone(milestoneId: string, data: SubmitMilestoneRequest): Promise<MilestoneDetail> {
    const response = await this.client.post<MilestoneDetail>(`/milestone/${milestoneId}/submit`, data);
    return response.data;
  }

  /** Client approves a milestone, triggering partial escrow release. */
  async approveMilestone(milestoneId: string, data: ApproveMilestoneRequest): Promise<MilestoneDetail> {
    const response = await this.client.post<MilestoneDetail>(`/milestone/${milestoneId}/approve`, data);
    return response.data;
  }

  /** Client rejects a milestone with a reason. */
  async rejectMilestone(milestoneId: string, data: RejectMilestoneRequest): Promise<MilestoneDetail> {
    const response = await this.client.post<MilestoneDetail>(`/milestone/${milestoneId}/reject`, data);
    return response.data;
  }

  // ── Review endpoints ──────────────────────────────────────────

  /** Create a review for a completed job (client only). */
  async createReview(jobId: string, data: CreateReviewRequest): Promise<Review> {
    const response = await this.client.post<Review>(`/reviews/${jobId}`, data);
    return response.data;
  }

  /** Get the review for a specific job. */
  async getReviewForJob(jobId: string): Promise<Review> {
    const response = await this.client.get<Review>(`/reviews/job/${jobId}`);
    return response.data;
  }

  /** Get all visible reviews for a tradie (public). */
  async getReviewsForTradie(tradieProfileId: string): Promise<ReviewSummary[]> {
    const response = await this.client.get<ReviewSummary[]>(`/reviews/tradie/${tradieProfileId}`);
    return response.data;
  }

  /** Get rating summary for a tradie (public). */
  async getTradieRatingSummary(tradieProfileId: string): Promise<TradieRatingSummary> {
    const response = await this.client.get<TradieRatingSummary>(`/reviews/tradie/${tradieProfileId}/summary`);
    return response.data;
  }

  /** Tradie responds to a review. */
  async respondToReview(reviewId: string, data: TradieRespondRequest): Promise<Review> {
    const response = await this.client.put<Review>(`/reviews/${reviewId}/respond`, data);
    return response.data;
  }
}

// Export singleton instance
export const api = new ApiClient();

// Export for testing
export { ApiClient };
