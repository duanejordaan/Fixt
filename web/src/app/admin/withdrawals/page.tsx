'use client';

import { useEffect, useState, useCallback } from 'react';
import Link from 'next/link';
import { useSearchParams } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminWithdrawalListItem, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, ChevronLeft, ChevronRight, CheckCircle, XCircle } from 'lucide-react';
import { toast } from 'sonner';

const STATUSES = ['All', 'Pending', 'AwaitingApproval', 'Processing', 'Completed', 'Rejected', 'Failed'];

export default function AdminWithdrawalsPage() {
  const searchParams = useSearchParams();
  const [data, setData] = useState<AdminPagedResult<AdminWithdrawalListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [status, setStatus] = useState(searchParams.get('status') || 'All');
  const [page, setPage] = useState(1);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await adminApi.getWithdrawals({
        status: status === 'All' ? undefined : status,
        page,
        pageSize: 20,
      });
      setData(result);
    } catch (error) {
      console.error('Failed to load withdrawals:', error);
    } finally {
      setLoading(false);
    }
  }, [status, page]);

  useEffect(() => { load(); }, [load]);

  const handleApprove = async (id: string) => {
    await adminApi.approveWithdrawal(id);
    toast.success('Withdrawal approved');
    load();
  };

  const handleReject = async (id: string, reason?: string) => {
    if (!reason) return;
    await adminApi.rejectWithdrawal(id, reason);
    toast.success('Withdrawal rejected');
    load();
  };

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  return (
    <div>
      <AdminPageHeader
        title="Withdrawal Approval"
        description="Review and approve withdrawal requests"
      />

      <Card className="mb-6">
        <CardContent className="p-4">
          <div className="flex gap-1 flex-wrap">
            {STATUSES.map((s) => (
              <Button
                key={s}
                variant={status === s ? 'default' : 'outline'}
                size="sm"
                onClick={() => { setStatus(s); setPage(1); }}
              >
                {s === 'AwaitingApproval' ? 'Awaiting' : s}
              </Button>
            ))}
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardContent className="p-0">
          {loading ? (
            <div className="flex items-center justify-center py-20">
              <Loader2 className="h-6 w-6 animate-spin text-gray-400" />
            </div>
          ) : !data || data.items.length === 0 ? (
            <div className="text-center py-20 text-gray-500">No withdrawals found.</div>
          ) : (
            <>
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Tradie</TableHead>
                      <TableHead className="text-right">Amount</TableHead>
                      <TableHead className="text-right">Fee</TableHead>
                      <TableHead className="text-right">Net</TableHead>
                      <TableHead>Method</TableHead>
                      <TableHead>Status</TableHead>
                      <TableHead>Requested</TableHead>
                      <TableHead className="w-[150px]">Actions</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {data.items.map((w) => (
                      <TableRow key={w.id}>
                        <TableCell className="font-medium">{w.tradieName}</TableCell>
                        <TableCell className="text-right">{formatCurrency(w.amount)}</TableCell>
                        <TableCell className="text-right text-gray-500">{formatCurrency(w.feeAmount)}</TableCell>
                        <TableCell className="text-right font-medium">{formatCurrency(w.netAmount)}</TableCell>
                        <TableCell><StatusBadge status={w.method} /></TableCell>
                        <TableCell><StatusBadge status={w.status} /></TableCell>
                        <TableCell className="text-gray-500 text-sm">
                          {new Date(w.createdAt).toLocaleDateString()}
                        </TableCell>
                        <TableCell>
                          <div className="flex gap-1">
                            {(w.status === 'Pending' || w.status === 'AwaitingApproval') && (
                              <>
                                <ConfirmDialog
                                  trigger={
                                    <Button variant="outline" size="sm" className="text-green-600">
                                      <CheckCircle className="h-4 w-4" />
                                    </Button>
                                  }
                                  title="Approve Withdrawal"
                                  description={`Approve ${w.tradieName}'s withdrawal of ${formatCurrency(w.amount)}?`}
                                  confirmLabel="Approve"
                                  onConfirm={() => handleApprove(w.id)}
                                />
                                <ConfirmDialog
                                  trigger={
                                    <Button variant="outline" size="sm" className="text-red-600">
                                      <XCircle className="h-4 w-4" />
                                    </Button>
                                  }
                                  title="Reject Withdrawal"
                                  description={`Reject ${w.tradieName}'s withdrawal of ${formatCurrency(w.amount)}? The amount will be returned to their wallet.`}
                                  confirmLabel="Reject"
                                  variant="destructive"
                                  requireReason
                                  reasonLabel="Rejection Reason"
                                  onConfirm={(reason) => handleReject(w.id, reason)}
                                />
                              </>
                            )}
                            <Button asChild variant="ghost" size="sm">
                              <Link href={`/admin/withdrawals/${w.id}`}>View</Link>
                            </Button>
                          </div>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </div>

              {data.totalPages > 1 && (
                <div className="flex items-center justify-between border-t px-4 py-3">
                  <span className="text-sm text-gray-500">{data.totalCount} withdrawals total</span>
                  <div className="flex gap-2">
                    <Button variant="outline" size="sm" disabled={!data.hasPreviousPage} onClick={() => setPage(p => p - 1)}>
                      <ChevronLeft className="h-4 w-4" />
                    </Button>
                    <Button variant="outline" size="sm" disabled={!data.hasNextPage} onClick={() => setPage(p => p + 1)}>
                      <ChevronRight className="h-4 w-4" />
                    </Button>
                  </div>
                </div>
              )}
            </>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
