import { describe, it, expect, vi, beforeEach } from 'vitest';
import axios from 'axios';
import { AdminApiClient } from '@/lib/admin-api';

vi.mock('axios', () => {
  const mockAxiosInstance = {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    interceptors: {
      response: { use: vi.fn() },
    },
  };
  return {
    default: {
      create: vi.fn(() => mockAxiosInstance),
      get: vi.fn(),
      post: vi.fn(),
    },
  };
});

describe('AdminApiClient', () => {
  let client: AdminApiClient;
  let mockHttp: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    vi.clearAllMocks();
    client = new AdminApiClient();
    // Access the internal axios instance through the mock
    const axiosCreate = axios.create as unknown as ReturnType<typeof vi.fn>;
    mockHttp = axiosCreate.mock.results[0]?.value;
  });

  describe('Dashboard', () => {
    it('getStats calls GET /dashboard/stats', async () => {
      const statsData = {
        totalUsers: 100,
        totalClients: 60,
        totalTradies: 30,
        activeJobs: 25,
      };
      mockHttp.get.mockResolvedValueOnce({ data: statsData });

      const result = await client.getStats();

      expect(mockHttp.get).toHaveBeenCalledWith('/dashboard/stats');
      expect(result.totalUsers).toBe(100);
    });

    it('getRecentActivity calls GET /dashboard/activity with count param', async () => {
      mockHttp.get.mockResolvedValueOnce({ data: [] });

      await client.getRecentActivity(10);

      expect(mockHttp.get).toHaveBeenCalledWith('/dashboard/activity', { params: { count: 10 } });
    });
  });

  describe('Users', () => {
    it('getUsers calls GET /users with params', async () => {
      const pagedResult = { items: [], totalCount: 0, page: 1, pageSize: 20 };
      mockHttp.get.mockResolvedValueOnce({ data: pagedResult });

      await client.getUsers({ search: 'john', role: 'Client', page: 1, pageSize: 20 });

      expect(mockHttp.get).toHaveBeenCalledWith('/users', {
        params: { search: 'john', role: 'Client', page: 1, pageSize: 20 },
      });
    });

    it('freezeAccount calls POST /users/:id/freeze', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.freezeAccount('user-1', 'Suspicious activity');

      expect(mockHttp.post).toHaveBeenCalledWith('/users/user-1/freeze', {
        reason: 'Suspicious activity',
      });
    });

    it('unfreezeAccount calls POST /users/:id/unfreeze', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.unfreezeAccount('user-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/users/user-1/unfreeze');
    });

    it('changeUserRole calls PUT /users/:id/role', async () => {
      mockHttp.put.mockResolvedValueOnce({ data: {} });

      await client.changeUserRole('user-1', 'Admin');

      expect(mockHttp.put).toHaveBeenCalledWith('/users/user-1/role', { newRole: 'Admin' });
    });
  });

  describe('Tradies', () => {
    it('verifyTradie calls POST /tradies/:id/verify', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.verifyTradie('tradie-1', 'Looks good');

      expect(mockHttp.post).toHaveBeenCalledWith('/tradies/tradie-1/verify', { notes: 'Looks good' });
    });

    it('rejectTradie calls POST /tradies/:id/reject', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.rejectTradie('tradie-1', 'Invalid license');

      expect(mockHttp.post).toHaveBeenCalledWith('/tradies/tradie-1/reject', {
        reason: 'Invalid license',
      });
    });
  });

  describe('Disputes', () => {
    it('assignDispute calls POST /disputes/:id/assign', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.assignDispute('dispute-1', 'admin-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/disputes/dispute-1/assign', {
        adminId: 'admin-1',
      });
    });

    it('resolveDispute calls POST /disputes/:id/resolve', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.resolveDispute('dispute-1', 'Refund issued', 'Full refund');

      expect(mockHttp.post).toHaveBeenCalledWith('/disputes/dispute-1/resolve', {
        resolution: 'Refund issued',
        resolutionNotes: 'Full refund',
      });
    });
  });

  describe('Withdrawals', () => {
    it('approveWithdrawal calls POST /withdrawals/:id/approve', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.approveWithdrawal('payout-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/withdrawals/payout-1/approve');
    });

    it('rejectWithdrawal calls POST /withdrawals/:id/reject', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.rejectWithdrawal('payout-1', 'Fraud suspected');

      expect(mockHttp.post).toHaveBeenCalledWith('/withdrawals/payout-1/reject', {
        reason: 'Fraud suspected',
      });
    });
  });

  describe('Reviews', () => {
    it('hideReview calls POST /reviews/:id/hide', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.hideReview('review-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/reviews/review-1/hide');
    });

    it('showReview calls POST /reviews/:id/show', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.showReview('review-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/reviews/review-1/show');
    });
  });

  describe('Jobs', () => {
    it('forceCancel calls POST /jobs/:id/cancel', async () => {
      mockHttp.post.mockResolvedValueOnce({ data: {} });

      await client.forceCancel('job-1');

      expect(mockHttp.post).toHaveBeenCalledWith('/jobs/job-1/cancel');
    });
  });

  describe('Fraud', () => {
    it('getFraudAlerts calls GET /fraud/alerts', async () => {
      mockHttp.get.mockResolvedValueOnce({ data: [] });

      await client.getFraudAlerts();

      expect(mockHttp.get).toHaveBeenCalledWith('/fraud/alerts');
    });

    it('getTransactions calls GET /fraud/transactions with filters', async () => {
      mockHttp.get.mockResolvedValueOnce({ data: { items: [], totalCount: 0 } });

      await client.getTransactions({ minAmount: 1000, maxAmount: 50000, page: 1, pageSize: 50 });

      expect(mockHttp.get).toHaveBeenCalledWith('/fraud/transactions', {
        params: { minAmount: 1000, maxAmount: 50000, page: 1, pageSize: 50 },
      });
    });
  });
});
