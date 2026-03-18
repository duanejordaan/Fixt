'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminWithdrawalDetail } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Loader2, ArrowLeft, CheckCircle, XCircle } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminWithdrawalDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [withdrawal, setWithdrawal] = useState<AdminWithdrawalDetail | null>(null);
  const [loading, setLoading] = useState(true);

  const load = async () => {
    try {
      const data = await adminApi.getWithdrawalDetail(id);
      setWithdrawal(data);
    } catch {
      toast.error('Failed to load withdrawal');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [id]);

  const handleApprove = async () => {
    await adminApi.approveWithdrawal(id);
    toast.success('Withdrawal approved');
    load();
  };

  const handleReject = async (reason?: string) => {
    if (!reason) return;
    await adminApi.rejectWithdrawal(id, reason);
    toast.success('Withdrawal rejected');
    load();
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!withdrawal) {
    return <div className="text-center text-gray-500 py-10">Withdrawal not found.</div>;
  }

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  const canActOn = withdrawal.status === 'Pending' || withdrawal.status === 'AwaitingApproval';

  return (
    <div>
      <AdminPageHeader
        title={`Withdrawal: ${formatCurrency(withdrawal.amount)}`}
        description={`${withdrawal.tradieName} via ${withdrawal.method}`}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle>Withdrawal Details</CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-gray-500">Status</dt>
                <dd><StatusBadge status={withdrawal.status} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Method</dt>
                <dd><StatusBadge status={withdrawal.method} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Amount</dt>
                <dd className="text-xl font-bold">{formatCurrency(withdrawal.amount)}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Fee</dt>
                <dd>{formatCurrency(withdrawal.feeAmount)}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Net Amount</dt>
                <dd className="font-medium">{formatCurrency(withdrawal.netAmount)}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Wallet Balance</dt>
                <dd>{formatCurrency(withdrawal.walletBalance)}</dd>
              </div>
              {withdrawal.bankName && (
                <div>
                  <dt className="text-sm text-gray-500">Bank</dt>
                  <dd>{withdrawal.bankName}</dd>
                </div>
              )}
              {withdrawal.bankAccountNumber && (
                <div>
                  <dt className="text-sm text-gray-500">Account Number</dt>
                  <dd className="font-mono">****{withdrawal.bankAccountNumber.slice(-4)}</dd>
                </div>
              )}
              {withdrawal.eWalletNumber && (
                <div>
                  <dt className="text-sm text-gray-500">E-Wallet</dt>
                  <dd>{withdrawal.eWalletNumber}</dd>
                </div>
              )}
              <div>
                <dt className="text-sm text-gray-500">Requested</dt>
                <dd>{new Date(withdrawal.createdAt).toLocaleString()}</dd>
              </div>
              {withdrawal.approvedAt && (
                <div>
                  <dt className="text-sm text-gray-500">Approved</dt>
                  <dd>{new Date(withdrawal.approvedAt).toLocaleString()}</dd>
                </div>
              )}
              {withdrawal.completedAt && (
                <div>
                  <dt className="text-sm text-gray-500">Completed</dt>
                  <dd>{new Date(withdrawal.completedAt).toLocaleString()}</dd>
                </div>
              )}
              {withdrawal.failureReason && (
                <div className="sm:col-span-2">
                  <dt className="text-sm text-red-500">Failure Reason</dt>
                  <dd className="text-red-600">{withdrawal.failureReason}</dd>
                </div>
              )}
            </dl>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Actions</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {canActOn ? (
              <>
                <ConfirmDialog
                  trigger={
                    <Button className="w-full bg-green-600 hover:bg-green-700 text-white">
                      <CheckCircle className="h-4 w-4 mr-2" /> Approve
                    </Button>
                  }
                  title="Approve Withdrawal"
                  description={`Approve withdrawal of ${formatCurrency(withdrawal.amount)} for ${withdrawal.tradieName}?`}
                  confirmLabel="Approve"
                  onConfirm={handleApprove}
                />
                <ConfirmDialog
                  trigger={
                    <Button variant="destructive" className="w-full">
                      <XCircle className="h-4 w-4 mr-2" /> Reject
                    </Button>
                  }
                  title="Reject Withdrawal"
                  description={`Reject withdrawal of ${formatCurrency(withdrawal.amount)}? The amount will be refunded to the wallet.`}
                  confirmLabel="Reject"
                  variant="destructive"
                  requireReason
                  reasonLabel="Rejection Reason"
                  onConfirm={handleReject}
                />
              </>
            ) : (
              <p className="text-sm text-gray-500 text-center">
                No actions available for {withdrawal.status.toLowerCase()} withdrawals.
              </p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
