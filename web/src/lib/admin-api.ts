import axios, { AxiosInstance, AxiosError } from 'axios';
import type {
  DashboardStats,
  RecentActivity,
  AdminUserListItem,
  AdminUserDetail,
  AdminTradieListItem,
  AdminDisputeListItem,
  AdminDisputeDetail,
  AdminEscrowListItem,
  AdminEscrowDetail,
  AdminWithdrawalListItem,
  AdminWithdrawalDetail,
  AdminJobListItem,
  AdminJobDetail,
  AdminReviewListItem,
  FraudAlert,
  AdminTransaction,
  AdminPagedResult,
} from '@/types/admin';
import type { ApiError } from '@/types';

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5175/api';

class AdminApiClient {
  private client: AxiosInstance;

  constructor() {
    this.client = axios.create({
      baseURL: `${API_URL}/admin`,
      headers: { 'Content-Type': 'application/json' },
      withCredentials: true,
    });

    this.client.interceptors.response.use(
      (response) => response,
      async (error: AxiosError<ApiError>) => {
        if (error.response?.status === 401 && error.config && !('_retry' in error.config)) {
          (error.config as Record<string, unknown>)._retry = true;
          try {
            await axios.post(`${API_URL}/auth/refresh`, null, { withCredentials: true });
            return this.client.request(error.config);
          } catch {
            if (typeof window !== 'undefined') {
              window.location.href = '/login';
            }
          }
        }
        return Promise.reject(error);
      }
    );
  }

  // ── Dashboard ──────────────────────────────────────────────

  async getStats(): Promise<DashboardStats> {
    const response = await this.client.get<DashboardStats>('/dashboard/stats');
    return response.data;
  }

  async getRecentActivity(count?: number): Promise<RecentActivity[]> {
    const response = await this.client.get<RecentActivity[]>('/dashboard/activity', {
      params: { count },
    });
    return response.data;
  }

  // ── Users ──────────────────────────────────────────────────

  async getUsers(params?: {
    search?: string;
    role?: string;
    isActive?: boolean;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminUserListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminUserListItem>>('/users', { params });
    return response.data;
  }

  async getUser(id: string): Promise<AdminUserDetail> {
    const response = await this.client.get<AdminUserDetail>(`/users/${id}`);
    return response.data;
  }

  async freezeAccount(id: string, reason: string): Promise<void> {
    await this.client.post(`/users/${id}/freeze`, { reason });
  }

  async unfreezeAccount(id: string): Promise<void> {
    await this.client.post(`/users/${id}/unfreeze`);
  }

  async changeUserRole(id: string, newRole: string): Promise<void> {
    await this.client.put(`/users/${id}/role`, { newRole });
  }

  // ── Tradies ────────────────────────────────────────────────

  async getTradies(params?: {
    verificationStatus?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminTradieListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminTradieListItem>>('/tradies', { params });
    return response.data;
  }

  async getTradie(id: string): Promise<AdminTradieListItem> {
    const response = await this.client.get<AdminTradieListItem>(`/tradies/${id}`);
    return response.data;
  }

  async verifyTradie(id: string, notes?: string): Promise<void> {
    await this.client.post(`/tradies/${id}/verify`, { notes });
  }

  async rejectTradie(id: string, reason: string): Promise<void> {
    await this.client.post(`/tradies/${id}/reject`, { reason });
  }

  // ── Disputes ───────────────────────────────────────────────

  async getDisputes(params?: {
    status?: string;
    unassignedOnly?: boolean;
    assignedToAdminId?: string;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminDisputeListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminDisputeListItem>>('/disputes', { params });
    return response.data;
  }

  async getDispute(id: string): Promise<AdminDisputeDetail> {
    const response = await this.client.get<AdminDisputeDetail>(`/disputes/${id}`);
    return response.data;
  }

  async assignDispute(id: string, adminId: string): Promise<void> {
    await this.client.post(`/disputes/${id}/assign`, { adminId });
  }

  async resolveDispute(id: string, resolution: string, resolutionNotes?: string): Promise<void> {
    await this.client.post(`/disputes/${id}/resolve`, { resolution, resolutionNotes });
  }

  // ── Escrow ─────────────────────────────────────────────────

  async getEscrowAccounts(params?: {
    isOpen?: boolean;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminEscrowListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminEscrowListItem>>('/escrow', { params });
    return response.data;
  }

  async getEscrowDetail(id: string): Promise<AdminEscrowDetail> {
    const response = await this.client.get<AdminEscrowDetail>(`/escrow/${id}`);
    return response.data;
  }

  // ── Withdrawals ────────────────────────────────────────────

  async getWithdrawals(params?: {
    status?: string;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminWithdrawalListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminWithdrawalListItem>>('/withdrawals', { params });
    return response.data;
  }

  async getWithdrawalDetail(id: string): Promise<AdminWithdrawalDetail> {
    const response = await this.client.get<AdminWithdrawalDetail>(`/withdrawals/${id}`);
    return response.data;
  }

  async approveWithdrawal(id: string): Promise<void> {
    await this.client.post(`/withdrawals/${id}/approve`);
  }

  async rejectWithdrawal(id: string, reason: string): Promise<void> {
    await this.client.post(`/withdrawals/${id}/reject`, { reason });
  }

  // ── Jobs ───────────────────────────────────────────────────

  async getJobs(params?: {
    status?: string;
    search?: string;
    category?: string;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminJobListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminJobListItem>>('/jobs', { params });
    return response.data;
  }

  async getJob(id: string): Promise<AdminJobDetail> {
    const response = await this.client.get<AdminJobDetail>(`/jobs/${id}`);
    return response.data;
  }

  async forceCancel(id: string): Promise<void> {
    await this.client.post(`/jobs/${id}/cancel`);
  }

  // ── Reviews ────────────────────────────────────────────────

  async getReviews(params?: {
    isVisible?: boolean;
    minRating?: number;
    maxRating?: number;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminReviewListItem>> {
    const response = await this.client.get<AdminPagedResult<AdminReviewListItem>>('/reviews', { params });
    return response.data;
  }

  async hideReview(id: string): Promise<void> {
    await this.client.post(`/reviews/${id}/hide`);
  }

  async showReview(id: string): Promise<void> {
    await this.client.post(`/reviews/${id}/show`);
  }

  // ── Fraud ──────────────────────────────────────────────────

  async getFraudAlerts(): Promise<FraudAlert[]> {
    const response = await this.client.get<FraudAlert[]>('/fraud/alerts');
    return response.data;
  }

  async getTransactions(params?: {
    type?: string;
    minAmount?: number;
    maxAmount?: number;
    page?: number;
    pageSize?: number;
  }): Promise<AdminPagedResult<AdminTransaction>> {
    const response = await this.client.get<AdminPagedResult<AdminTransaction>>('/fraud/transactions', { params });
    return response.data;
  }

  // ── Reconciliation (existing endpoint) ─────────────────────

  async reconcileWallets(): Promise<unknown> {
    const response = await axios.get(`${API_URL}/admin/reconciliation/wallets`, {
      withCredentials: true,
    });
    return response.data;
  }

  async reconcileEscrow(): Promise<unknown> {
    const response = await axios.get(`${API_URL}/admin/reconciliation/escrow`, {
      withCredentials: true,
    });
    return response.data;
  }
}

export const adminApi = new AdminApiClient();
export { AdminApiClient };
