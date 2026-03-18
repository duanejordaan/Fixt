'use client';

import { useEffect, useState, useCallback } from 'react';
import Link from 'next/link';
import { useSearchParams } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminTradieListItem, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, Search, ChevronLeft, ChevronRight, CheckCircle, XCircle } from 'lucide-react';
import { toast } from 'sonner';

const STATUSES = ['All', 'Pending', 'Verified', 'Rejected', 'NotSubmitted'];

export default function AdminTradiesPage() {
  const searchParams = useSearchParams();
  const [data, setData] = useState<AdminPagedResult<AdminTradieListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState(searchParams.get('verificationStatus') || 'All');
  const [page, setPage] = useState(1);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await adminApi.getTradies({
        verificationStatus: status === 'All' ? undefined : status,
        search: search || undefined,
        page,
        pageSize: 20,
      });
      setData(result);
    } catch (error) {
      console.error('Failed to load tradies:', error);
    } finally {
      setLoading(false);
    }
  }, [status, search, page]);

  useEffect(() => { load(); }, [load]);

  const handleVerify = async (tradieId: string) => {
    await adminApi.verifyTradie(tradieId);
    toast.success('Tradie verified');
    load();
  };

  const handleReject = async (tradieId: string, reason?: string) => {
    if (!reason) return;
    await adminApi.rejectTradie(tradieId, reason);
    toast.success('Tradie rejected');
    load();
  };

  return (
    <div>
      <AdminPageHeader
        title="Tradie Verification"
        description="Review and verify tradie applications"
      />

      <Card className="mb-6">
        <CardContent className="p-4">
          <div className="flex flex-col gap-4 sm:flex-row sm:items-center">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                placeholder="Search by business name or trade..."
                value={search}
                onChange={(e) => { setSearch(e.target.value); setPage(1); }}
                className="pl-9"
              />
            </div>
            <div className="flex gap-1 flex-wrap">
              {STATUSES.map((s) => (
                <Button
                  key={s}
                  variant={status === s ? 'default' : 'outline'}
                  size="sm"
                  onClick={() => { setStatus(s); setPage(1); }}
                >
                  {s === 'NotSubmitted' ? 'Not Submitted' : s}
                </Button>
              ))}
            </div>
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
            <div className="text-center py-20 text-gray-500">No tradies found.</div>
          ) : (
            <>
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Business</TableHead>
                      <TableHead>Owner</TableHead>
                      <TableHead>Trade</TableHead>
                      <TableHead>Experience</TableHead>
                      <TableHead>Status</TableHead>
                      <TableHead>Rating</TableHead>
                      <TableHead className="w-[180px]">Actions</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {data.items.map((tradie) => (
                      <TableRow key={tradie.id}>
                        <TableCell className="font-medium">{tradie.businessName}</TableCell>
                        <TableCell className="text-gray-500 text-sm">
                          <div>{tradie.userName}</div>
                          <div className="text-xs">{tradie.userEmail}</div>
                        </TableCell>
                        <TableCell>{tradie.primaryTrade}</TableCell>
                        <TableCell>{tradie.yearsExperience}y</TableCell>
                        <TableCell><StatusBadge status={tradie.verificationStatus} /></TableCell>
                        <TableCell>
                          {tradie.averageRating > 0
                            ? `${tradie.averageRating.toFixed(1)} (${tradie.totalReviews})`
                            : 'N/A'}
                        </TableCell>
                        <TableCell>
                          <div className="flex gap-1">
                            {tradie.verificationStatus === 'Pending' && (
                              <>
                                <ConfirmDialog
                                  trigger={
                                    <Button variant="outline" size="sm" className="text-green-600">
                                      <CheckCircle className="h-4 w-4" />
                                    </Button>
                                  }
                                  title="Verify Tradie"
                                  description={`Approve ${tradie.businessName} as a verified tradie?`}
                                  confirmLabel="Verify"
                                  onConfirm={() => handleVerify(tradie.id)}
                                />
                                <ConfirmDialog
                                  trigger={
                                    <Button variant="outline" size="sm" className="text-red-600">
                                      <XCircle className="h-4 w-4" />
                                    </Button>
                                  }
                                  title="Reject Tradie"
                                  description={`Reject ${tradie.businessName}'s verification application?`}
                                  confirmLabel="Reject"
                                  variant="destructive"
                                  requireReason
                                  reasonLabel="Rejection Reason"
                                  onConfirm={(reason) => handleReject(tradie.id, reason)}
                                />
                              </>
                            )}
                            <Button asChild variant="ghost" size="sm">
                              <Link href={`/admin/tradies/${tradie.id}`}>View</Link>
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
                  <span className="text-sm text-gray-500">
                    {data.totalCount} tradies total
                  </span>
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
