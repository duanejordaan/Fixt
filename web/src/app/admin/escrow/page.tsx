'use client';

import { useEffect, useState, useCallback } from 'react';
import Link from 'next/link';
import { adminApi } from '@/lib/admin-api';
import type { AdminEscrowListItem, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, ChevronLeft, ChevronRight, RefreshCw } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminEscrowPage() {
  const [data, setData] = useState<AdminPagedResult<AdminEscrowListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<'all' | 'open' | 'closed'>('all');
  const [page, setPage] = useState(1);
  const [reconciling, setReconciling] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await adminApi.getEscrowAccounts({
        isOpen: filter === 'all' ? undefined : filter === 'open',
        page,
        pageSize: 20,
      });
      setData(result);
    } catch (error) {
      console.error('Failed to load escrow accounts:', error);
    } finally {
      setLoading(false);
    }
  }, [filter, page]);

  useEffect(() => { load(); }, [load]);

  const handleReconcile = async () => {
    setReconciling(true);
    try {
      const result = await adminApi.reconcileEscrow() as { isHealthy: boolean; mismatchCount: number };
      if (result.isHealthy) {
        toast.success('Escrow reconciliation healthy - no mismatches');
      } else {
        toast.warning(`Reconciliation found ${result.mismatchCount} mismatch(es)`);
      }
    } catch {
      toast.error('Reconciliation failed');
    } finally {
      setReconciling(false);
    }
  };

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  return (
    <div>
      <AdminPageHeader
        title="Escrow Oversight"
        description="Monitor all escrow accounts and reconciliation"
        actions={
          <Button variant="outline" size="sm" onClick={handleReconcile} disabled={reconciling}>
            <RefreshCw className={`h-4 w-4 mr-2 ${reconciling ? 'animate-spin' : ''}`} />
            Reconcile
          </Button>
        }
      />

      <Card className="mb-6">
        <CardContent className="p-4">
          <div className="flex gap-1">
            {(['all', 'open', 'closed'] as const).map((f) => (
              <Button
                key={f}
                variant={filter === f ? 'default' : 'outline'}
                size="sm"
                onClick={() => { setFilter(f); setPage(1); }}
              >
                {f.charAt(0).toUpperCase() + f.slice(1)}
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
            <div className="text-center py-20 text-gray-500">No escrow accounts found.</div>
          ) : (
            <>
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Job</TableHead>
                      <TableHead className="text-right">Total</TableHead>
                      <TableHead className="text-right">Funded</TableHead>
                      <TableHead className="text-right">Held</TableHead>
                      <TableHead className="text-right">Released</TableHead>
                      <TableHead>Status</TableHead>
                      <TableHead>Created</TableHead>
                      <TableHead className="w-[80px]"></TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {data.items.map((escrow) => (
                      <TableRow key={escrow.id}>
                        <TableCell className="font-medium max-w-[200px] truncate">{escrow.jobTitle}</TableCell>
                        <TableCell className="text-right">{formatCurrency(escrow.totalAmount)}</TableCell>
                        <TableCell className="text-right">{formatCurrency(escrow.fundedAmount)}</TableCell>
                        <TableCell className="text-right font-medium">{formatCurrency(escrow.heldAmount)}</TableCell>
                        <TableCell className="text-right">{formatCurrency(escrow.releasedAmount)}</TableCell>
                        <TableCell>
                          <StatusBadge status={escrow.isClosed ? 'Closed' : escrow.isFullyFunded ? 'Funded' : 'Pending'} />
                        </TableCell>
                        <TableCell className="text-gray-500 text-sm">
                          {new Date(escrow.createdAt).toLocaleDateString()}
                        </TableCell>
                        <TableCell>
                          <Button asChild variant="ghost" size="sm">
                            <Link href={`/admin/escrow/${escrow.id}`}>View</Link>
                          </Button>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </div>

              {data.totalPages > 1 && (
                <div className="flex items-center justify-between border-t px-4 py-3">
                  <span className="text-sm text-gray-500">{data.totalCount} accounts total</span>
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
