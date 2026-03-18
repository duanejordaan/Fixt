// ── Dashboard ──────────────────────────────────────────────────

export interface DashboardStats {
  totalUsers: number;
  totalClients: number;
  totalTradies: number;
  totalSubcontractors: number;
  totalAdmins: number;
  activeJobs: number;
  completedJobs: number;
  totalJobs: number;
  totalEscrowHeld: number;
  pendingDisputes: number;
  pendingWithdrawals: number;
  pendingVerifications: number;
  totalRevenue: number;
  generatedAt: string;
}

export interface RecentActivity {
  type: string;
  description: string;
  referenceId?: string;
  occurredAt: string;
}

// ── User Management ────────────────────────────────────────────

export interface AdminUserListItem {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  role: string;
  isActive: boolean;
  emailConfirmed: boolean;
  walletFrozen: boolean;
  createdAt: string;
  lastLoginAt?: string;
}

export interface AdminUserDetail {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  role: string;
  isActive: boolean;
  emailConfirmed: boolean;
  createdAt: string;
  lastLoginAt?: string;
  clientProfile?: AdminClientProfile;
  tradieProfile?: AdminTradieProfile;
  wallet?: AdminWalletSummary;
  totalJobs: number;
  totalReviews: number;
  totalDisputes: number;
}

export interface AdminClientProfile {
  id: string;
  companyName?: string;
  city?: string;
  province?: string;
  verificationStatus: string;
}

export interface AdminTradieProfile {
  id: string;
  businessName: string;
  primaryTrade: string;
  yearsExperience: number;
  verificationStatus: string;
  kycStatus: string;
  averageRating: number;
  totalReviews: number;
  completedJobs: number;
  verifiedAt?: string;
}

export interface AdminWalletSummary {
  id: string;
  availableBalance: number;
  pendingBalance: number;
  totalEarnings: number;
  totalWithdrawals: number;
  isFrozen: boolean;
  freezeReason?: string;
  frozenAt?: string;
}

// ── Tradie Verification ────────────────────────────────────────

export interface AdminTradieListItem {
  id: string;
  userId: string;
  userName: string;
  userEmail: string;
  businessName: string;
  primaryTrade: string;
  additionalTrades?: string;
  yearsExperience: number;
  verificationStatus: string;
  kycStatus: string;
  averageRating: number;
  totalReviews: number;
  completedJobs: number;
  createdAt: string;
  verifiedAt?: string;
}

// ── Disputes ───────────────────────────────────────────────────

export interface AdminDisputeListItem {
  id: string;
  jobId: string;
  jobTitle: string;
  raisedByName: string;
  category: string;
  status: string;
  assignedToAdminId?: string;
  assignedToAdminName?: string;
  createdAt: string;
  assignedAt?: string;
  resolvedAt?: string;
}

export interface AdminDisputeDetail {
  id: string;
  jobId: string;
  jobTitle: string;
  raisedByUserId: string;
  raisedByName: string;
  category: string;
  description: string;
  desiredResolution?: string;
  evidenceUrls?: string;
  status: string;
  assignedToAdminId?: string;
  assignedToAdminName?: string;
  assignedAt?: string;
  resolvedAt?: string;
  resolution?: string;
  resolutionNotes?: string;
  createdAt: string;
}

// ── Escrow ─────────────────────────────────────────────────────

export interface AdminEscrowListItem {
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
  createdAt: string;
}

export interface AdminEscrowDetail extends AdminEscrowListItem {
  fullyFundedAt?: string;
  closedAt?: string;
  transactions: AdminEscrowTransaction[];
}

export interface AdminEscrowTransaction {
  id: string;
  referenceNumber: string;
  type: string;
  amount: number;
  description: string;
  createdAt: string;
}

// ── Withdrawals ────────────────────────────────────────────────

export interface AdminWithdrawalListItem {
  id: string;
  walletId: string;
  tradieName: string;
  amount: number;
  feeAmount: number;
  netAmount: number;
  method: string;
  status: string;
  createdAt: string;
  approvedAt?: string;
  completedAt?: string;
}

export interface AdminWithdrawalDetail extends AdminWithdrawalListItem {
  walletBalance: number;
  bankName?: string;
  bankAccountNumber?: string;
  eWalletNumber?: string;
  externalReference?: string;
  description?: string;
  failureReason?: string;
  processedAt?: string;
  failedAt?: string;
}

// ── Jobs ───────────────────────────────────────────────────────

export interface AdminJobListItem {
  id: string;
  title: string;
  clientName: string;
  tradieName?: string;
  category: string;
  city: string;
  province: string;
  status: string;
  budgetMin?: number;
  budgetMax?: number;
  quoteCount: number;
  createdAt: string;
}

export interface AdminJobDetail {
  id: string;
  title: string;
  description: string;
  clientName: string;
  clientProfileId: string;
  category: string;
  address: string;
  city: string;
  province: string;
  postalCode?: string;
  budgetMin?: number;
  budgetMax?: number;
  urgency?: string;
  status: string;
  createdAt: string;
  publishedAt?: string;
  quoteCount: number;
  acceptedQuoteId?: string;
  hasEscrow: boolean;
  hasDispute: boolean;
}

// ── Reviews ────────────────────────────────────────────────────

export interface AdminReviewListItem {
  id: string;
  jobId: string;
  jobTitle: string;
  clientName: string;
  tradieBusinessName: string;
  rating: number;
  comment?: string;
  isVisible: boolean;
  createdAt: string;
}

// ── Fraud ──────────────────────────────────────────────────────

export interface FraudAlert {
  alertType: string;
  severity: string;
  description: string;
  entityType?: string;
  entityId?: string;
  userName?: string;
  amount?: number;
  detectedAt: string;
}

export interface AdminTransaction {
  id: string;
  referenceNumber: string;
  type: string;
  amount: number;
  description: string;
  walletId?: string;
  escrowAccountId?: string;
  balanceAfter?: number;
  createdAt: string;
}

// ── Common ─────────────────────────────────────────────────────

export interface AdminPagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}
