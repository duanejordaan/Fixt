// User & Auth Types
export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  role: UserRole;
  isEmailVerified: boolean;
  isPhoneVerified: boolean;
  createdAt: string;
  updatedAt: string;
}

export enum UserRole {
  Client = 'Client',
  Tradie = 'Tradie',
  Subcontractor = 'Subcontractor',
  Admin = 'Admin',
}

export interface AuthResponse {
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  accessToken: string;
  refreshToken: string;
  accessTokenExpiry: string;
  roles: string[];
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  role: UserRole;
}

// Profile Types
export interface ClientProfile {
  id: string;
  userId: string;
  companyName?: string;
  address?: string;
  city?: string;
  province?: string;
  postalCode?: string;
  verificationStatus: VerificationStatus;
}

export interface TradieProfile {
  id: string;
  userId: string;
  businessName: string;
  tradeLicenseNumber?: string;
  skills: string[];
  hourlyRate?: number;
  bio?: string;
  address?: string;
  city?: string;
  province?: string;
  postalCode?: string;
  verificationStatus: VerificationStatus;
  rating: number;
  totalReviews: number;
  totalJobsCompleted: number;
}

export interface SubcontractorProfile {
  id: string;
  userId: string;
  skills: string[];
  hourlyRate?: number;
  bio?: string;
  invitedByTradieId?: string;
}

export enum VerificationStatus {
  Pending = 'Pending',
  Verified = 'Verified',
  Rejected = 'Rejected',
}

// Job Types — matches backend JobDto
export interface Job {
  id: string;
  clientProfileId: string;
  clientName: string;
  title: string;
  description: string;
  category: string;
  address: string;
  city: string;
  province: string;
  postalCode?: string;
  latitude?: number;
  longitude?: number;
  googlePlaceId?: string;
  budgetMin?: number;
  budgetMax?: number;
  preferredStartDate?: string;
  urgency?: string;
  status: JobStatus;
  publishedAt?: string;
  createdAt: string;
  quoteCount: number;
  acceptedQuoteId?: string;
}

// Matches backend JobSummaryDto
export interface JobSummary {
  id: string;
  title: string;
  category: string;
  city: string;
  province: string;
  budgetMin?: number;
  budgetMax?: number;
  status: JobStatus;
  publishedAt?: string;
  quoteCount: number;
}

export enum JobStatus {
  Draft = 'Draft',
  Open = 'Open',
  QuotesReceived = 'QuotesReceived',
  Accepted = 'Accepted',
  EscrowFunded = 'EscrowFunded',
  InProgress = 'InProgress',
  PendingCompletion = 'PendingCompletion',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
  Disputed = 'Disputed',
}

export interface CreateJobRequest {
  title: string;
  description: string;
  category: string;
  address: string;
  city: string;
  province: string;
  postalCode?: string;
  latitude?: number;
  longitude?: number;
  googlePlaceId?: string;
  budgetMin?: number;
  budgetMax?: number;
  preferredStartDate?: string;
  urgency?: string;
}

// Quote Types — matches backend QuoteDto
export interface Quote {
  id: string;
  jobId: string;
  jobTitle: string;
  tradieProfileId: string;
  tradieBusinessName: string;
  averageRating: number;
  totalReviews: number;
  amount: number;
  description: string;
  estimatedDuration?: string;
  proposedStartDate?: string;
  validUntil?: string;
  termsAndConditions?: string;
  status: QuoteStatus;
  createdAt: string;
  proposedMilestones?: MilestoneDto[];
}

// Matches backend QuoteSummaryDto
export interface QuoteSummary {
  id: string;
  tradieProfileId: string;
  tradieBusinessName: string;
  averageRating: number;
  amount: number;
  estimatedDuration?: string;
  status: QuoteStatus;
  createdAt: string;
}

export interface MilestoneDto {
  order: number;
  title: string;
  description?: string;
  amount: number;
}

export enum QuoteStatus {
  Pending = 'Pending',
  Accepted = 'Accepted',
  Rejected = 'Rejected',
  Withdrawn = 'Withdrawn',
}

export interface CreateQuoteRequest {
  jobId: string;
  amount: number;
  description: string;
  estimatedDuration?: string;
  proposedStartDate?: string;
  validUntil?: string;
  termsAndConditions?: string;
  proposedMilestones?: CreateMilestoneRequest[];
}

export interface CreateMilestoneRequest {
  order: number;
  title: string;
  description?: string;
  amount: number;
}

// Escrow Types — matches backend EscrowDto
export interface EscrowAccount {
  id: string;
  jobId: string;
  jobTitle: string;
  totalAmount: number;
  fundedAmount: number;
  heldAmount: number;
  releasedAmount: number;
  refundedAmount: number;
  isFullyFunded: boolean;
  isClosed: boolean;
  fullyFundedAt?: string;
  closedAt?: string;
  createdAt: string;
}

export interface EscrowTransaction {
  id: string;
  referenceNumber: string;
  type: TransactionType;
  amount: number;
  description: string;
  balanceAfter?: number;
  createdAt: string;
}

export interface FundEscrowRequest {
  idempotencyKey: string;
}

export interface FundEscrowResponse {
  escrowId: string;
  externalReference: string;
  redirectUrl?: string;
  status: string;
}

export interface ReleaseEscrowRequest {
  idempotencyKey: string;
  amount?: number;
}

export interface ReleaseEscrowResponse {
  escrowId: string;
  transactionId: string;
  amountReleased: number;
  remainingHeld: number;
}

export interface EscrowStatusResponse {
  escrowId: string;
  isFullyFunded: boolean;
  isClosed: boolean;
  totalAmount: number;
  fundedAmount: number;
  heldAmount: number;
  releasedAmount: number;
}

// Wallet Types — matches backend WalletDto
export interface Wallet {
  id: string;
  tradieProfileId: string;
  availableBalance: number;
  pendingBalance: number;
  totalEarnings: number;
  totalWithdrawals: number;
  totalSubcontractorPayouts: number;
  isFrozen: boolean;
  freezeReason?: string;
  createdAt: string;
}

// Matches backend WalletSummaryDto
export interface WalletSummary {
  id: string;
  availableBalance: number;
  pendingBalance: number;
  isFrozen: boolean;
}

// Matches backend WalletTransactionDto
export interface WalletTransaction {
  id: string;
  referenceNumber: string;
  type: TransactionType;
  amount: number;
  description: string;
  balanceAfter?: number;
  externalReference?: string;
  createdAt: string;
}

export enum TransactionType {
  EscrowFunding = 'EscrowFunding',
  EscrowRelease = 'EscrowRelease',
  EscrowRefund = 'EscrowRefund',
  WalletCredit = 'WalletCredit',
  WalletDebit = 'WalletDebit',
  Withdrawal = 'Withdrawal',
  SubcontractorPayment = 'SubcontractorPayment',
}

// Payout Types — matches backend PayoutDto
export interface Payout {
  id: string;
  walletId: string;
  amount: number;
  feeAmount: number;
  netAmount: number;
  method: WithdrawalMethod;
  status: WithdrawalStatus;
  bankName?: string;
  bankAccountNumber?: string;
  eWalletNumber?: string;
  externalReference?: string;
  description?: string;
  failureReason?: string;
  createdAt: string;
  approvedAt?: string;
  processedAt?: string;
  completedAt?: string;
  failedAt?: string;
}

// Matches backend PayoutSummaryDto
export interface PayoutSummary {
  id: string;
  amount: number;
  netAmount: number;
  method: WithdrawalMethod;
  status: WithdrawalStatus;
  createdAt: string;
  completedAt?: string;
}

export enum WithdrawalMethod {
  BankEFT = 'BankEFT',
  InstantEFT = 'InstantEFT',
  EWallet = 'EWallet',
}

export enum WithdrawalStatus {
  Pending = 'Pending',
  Processing = 'Processing',
  Completed = 'Completed',
  Failed = 'Failed',
  Cancelled = 'Cancelled',
}

export interface WithdrawalRequest {
  idempotencyKey: string;
  amount: number;
  method: WithdrawalMethod;
  bankName?: string;
  bankAccountNumber?: string;
  bankBranchCode?: string;
  bankAccountHolderName?: string;
  eWalletNumber?: string;
}

// Messaging Types — matches backend ConversationDto
export interface Conversation {
  id: string;
  jobId: string;
  jobTitle: string;
  clientUserId: string;
  clientName: string;
  tradieUserId: string;
  tradieName: string;
  lastMessageAt?: string;
  unreadCount: number;
  lastMessage?: Message;
  createdAt: string;
}

// Matches backend ConversationSummaryDto
export interface ConversationSummary {
  id: string;
  jobId: string;
  jobTitle: string;
  otherPartyName: string;
  lastMessageAt?: string;
  unreadCount: number;
  lastMessagePreview?: string;
}

// Matches backend MessageDto
export interface Message {
  id: string;
  conversationId: string;
  senderUserId: string;
  senderName: string;
  content: string;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}

export interface SendMessageRequest {
  content: string;
}

export interface StartConversationRequest {
  initialMessage: string;
}

// Notification Types — matches backend NotificationDto
export interface Notification {
  id: string;
  type: NotificationType;
  title: string;
  message: string;
  referenceId?: string;
  referenceType?: string;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}

export interface NotificationSummary {
  unreadCount: number;
  totalCount: number;
}

export enum NotificationType {
  JobPosted = 'JobPosted',
  QuoteReceived = 'QuoteReceived',
  QuoteAccepted = 'QuoteAccepted',
  QuoteRejected = 'QuoteRejected',
  EscrowFunded = 'EscrowFunded',
  EscrowReleased = 'EscrowReleased',
  PaymentReceived = 'PaymentReceived',
  WithdrawalCompleted = 'WithdrawalCompleted',
  NewMessage = 'NewMessage',
  JobCompleted = 'JobCompleted',
}

// Review Types — matches backend ReviewDto
export interface Review {
  id: string;
  jobId: string;
  jobTitle: string;
  clientProfileId: string;
  clientName: string;
  tradieProfileId: string;
  tradieBusinessName: string;
  rating: number;
  qualityRating?: number;
  communicationRating?: number;
  timelinessRating?: number;
  valueRating?: number;
  comment?: string;
  wouldRecommend?: boolean;
  tradieResponse?: string;
  tradieRespondedAt?: string;
  isVisible: boolean;
  createdAt: string;
}

// Matches backend ReviewSummaryDto
export interface ReviewSummary {
  id: string;
  jobId: string;
  jobTitle: string;
  clientName: string;
  rating: number;
  comment?: string;
  wouldRecommend?: boolean;
  hasTradieResponse: boolean;
  createdAt: string;
}

export interface CreateReviewRequest {
  rating: number;
  qualityRating?: number;
  communicationRating?: number;
  timelinessRating?: number;
  valueRating?: number;
  comment?: string;
  wouldRecommend?: boolean;
}

export interface TradieRespondRequest {
  response: string;
}

// Matches backend TradieRatingSummaryDto
export interface TradieRatingSummary {
  tradieProfileId: string;
  businessName: string;
  averageRating: number;
  totalReviews: number;
  averageQualityRating?: number;
  averageCommunicationRating?: number;
  averageTimelinessRating?: number;
  averageValueRating?: number;
  recommendCount: number;
  ratingDistribution: number[];
}

// Milestone Lifecycle Types — matches backend MilestoneDetailDto
export enum MilestoneStatus {
  Pending = 'Pending',
  InProgress = 'InProgress',
  SubmittedForReview = 'SubmittedForReview',
  Approved = 'Approved',
  Rejected = 'Rejected',
  Released = 'Released',
  Disputed = 'Disputed',
}

export interface MilestoneDetail {
  id: string;
  jobId: string;
  jobTitle: string;
  quoteId?: string;
  order: number;
  title: string;
  description: string;
  amount: number;
  status: MilestoneStatus;
  dueDate?: string;
  startedAt?: string;
  submittedAt?: string;
  approvedAt?: string;
  rejectedAt?: string;
  releasedAt?: string;
  autoApprovalDeadline?: string;
  isAutoApproved: boolean;
  completionNotes?: string;
  rejectionReason?: string;
  evidenceUrls?: string[];
  createdAt: string;
}

export interface MilestoneProgress {
  jobId: string;
  totalMilestones: number;
  pendingCount: number;
  inProgressCount: number;
  submittedCount: number;
  approvedCount: number;
  releasedCount: number;
  rejectedCount: number;
  totalAmount: number;
  releasedAmount: number;
  pendingAmount: number;
  allCompleted: boolean;
}

export interface SubmitMilestoneRequest {
  completionNotes: string;
  evidenceUrls?: string[];
}

export interface ApproveMilestoneRequest {
  idempotencyKey: string;
}

export interface RejectMilestoneRequest {
  reason: string;
}

// Common Types
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface ApiError {
  message: string;
  errors?: Record<string, string[]>;
}
