import { describe, it, expect } from 'vitest';
import type {
  DashboardStats,
  AdminUserListItem,
  AdminDisputeListItem,
  AdminEscrowListItem,
  AdminWithdrawalListItem,
  AdminJobListItem,
  AdminReviewListItem,
  FraudAlert,
  AdminPagedResult,
} from '@/types/admin';

// Type-level tests to ensure admin types are well-formed
describe('Admin Types', () => {
  it('DashboardStats has all required fields', () => {
    const stats: DashboardStats = {
      totalUsers: 100,
      totalClients: 60,
      totalTradies: 30,
      totalSubcontractors: 5,
      totalAdmins: 2,
      activeJobs: 25,
      completedJobs: 150,
      totalJobs: 200,
      totalEscrowHeld: 500000,
      pendingDisputes: 3,
      pendingWithdrawals: 5,
      pendingVerifications: 8,
      totalRevenue: 1000000,
      generatedAt: '2026-01-01T00:00:00Z',
    };
    expect(stats.totalUsers).toBe(100);
    expect(stats.totalEscrowHeld).toBe(500000);
  });

  it('AdminPagedResult wraps items correctly', () => {
    const result: AdminPagedResult<AdminUserListItem> = {
      items: [
        {
          id: '1',
          email: 'test@test.com',
          firstName: 'John',
          lastName: 'Doe',
          role: 'Client',
          isActive: true,
          emailConfirmed: true,
          walletFrozen: false,
          createdAt: '2026-01-01',
        },
      ],
      totalCount: 1,
      page: 1,
      pageSize: 20,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    };
    expect(result.items).toHaveLength(1);
    expect(result.items[0].email).toBe('test@test.com');
  });

  it('FraudAlert has severity levels', () => {
    const alert: FraudAlert = {
      alertType: 'HighValueWithdrawal',
      severity: 'Critical',
      description: 'Large withdrawal detected',
      entityType: 'Payout',
      entityId: 'payout-1',
      userName: 'Test Business',
      amount: 100000,
      detectedAt: '2026-01-01',
    };
    expect(alert.severity).toBe('Critical');
    expect(alert.amount).toBe(100000);
  });

  it('AdminDisputeListItem tracks assignment', () => {
    const dispute: AdminDisputeListItem = {
      id: '1',
      jobId: 'job-1',
      jobTitle: 'Test Job',
      raisedByName: 'John',
      category: 'Quality',
      status: 'Open',
      createdAt: '2026-01-01',
    };
    expect(dispute.assignedToAdminId).toBeUndefined();
    expect(dispute.assignedToAdminName).toBeUndefined();
  });

  it('AdminEscrowListItem tracks financial state', () => {
    const escrow: AdminEscrowListItem = {
      id: '1',
      jobId: 'job-1',
      jobTitle: 'Reno',
      totalAmount: 50000,
      fundedAmount: 50000,
      heldAmount: 30000,
      releasedAmount: 20000,
      refundedAmount: 0,
      isFullyFunded: true,
      isClosed: false,
      createdAt: '2026-01-01',
    };
    expect(escrow.heldAmount + escrow.releasedAmount + escrow.refundedAmount).toBe(escrow.fundedAmount);
  });

  it('AdminWithdrawalListItem tracks approval flow', () => {
    const withdrawal: AdminWithdrawalListItem = {
      id: '1',
      walletId: 'w-1',
      tradieName: 'Test Plumbing',
      amount: 10000,
      feeAmount: 100,
      netAmount: 9900,
      method: 'BankEFT',
      status: 'AwaitingApproval',
      createdAt: '2026-01-01',
    };
    expect(withdrawal.netAmount).toBe(withdrawal.amount - withdrawal.feeAmount);
  });

  it('AdminReviewListItem tracks visibility', () => {
    const review: AdminReviewListItem = {
      id: '1',
      jobId: 'job-1',
      jobTitle: 'Test Job',
      clientName: 'Client',
      tradieBusinessName: 'Tradie',
      rating: 4,
      isVisible: true,
      createdAt: '2026-01-01',
    };
    expect(review.isVisible).toBe(true);
    expect(review.rating).toBeGreaterThanOrEqual(1);
    expect(review.rating).toBeLessThanOrEqual(5);
  });
});
