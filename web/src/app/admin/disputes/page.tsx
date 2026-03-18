'use client';

import { useEffect, useState, useCallback } from 'react';
import Link from 'next/link';
import { useSearchParams } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminDisputeListItem, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, ChevronLeft, ChevronRight } from 'lucide-react';

const STATUSES = ['All', 'Open', 'UnderReview', 'Resolved', 'Escalated', 'Closed'];

export default function AdminDisputesPage() {
  const searchParams = useSearchParams();
  const [data, setData] = useState<AdminPagedResult<AdminDisputeListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [status, setStatus] = useState(searchParams.get('status') || 'All');
  const [unassignedOnly, setUnassignedOnly] = useState(false);
  const [page, setPage] = useState(1);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await adminApi.getDisputes({
        status: status === 'All' ? undefined : status,
        unassignedOnly: unassignedOnly || undefined,
        page,
        pageSize: 20,
      });
      setData(result);
    } catch (error) {
      console.error('Failed to load disputes:', error);
    } finally {
      setLoading(false);
    }
  }, [status, unassignedOnly, page]);

  useEffect(() => { load(); }, [load]);

  return (
    <div>
      <AdminPageHeader
        title="Dispute Resolution"
        description="Review and resolve platform disputes"
      />

      <Card className="mb-6">
        <CardContent className="p-4">
          <div className="flex flex-col gap-4 sm:flex-row sm:items-center">
            <div className="flex gap-1 flex-wrap flex-1">
              {STATUSES.map((s) => (
                <Button
                  key={s}
                  variant={status === s ? 'default' : 'outline'}
                  size="sm"
                  onClick={() => { setStatus(s); setPage(1); }}
                >
                  {s === 'UnderReview' ? 'Under Review' : s}
                </Button>
              ))}
            </div>
            <Button
              variant={unassignedOnly ? 'default' : 'outline'}
              size="sm"
              onClick={() => { setUnassignedOnly(!unassignedOnly); setPage(1); }}
            >
              Unassigned Only
            </Button>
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
            <div className="text-center py-20 text-gray-500">No disputes found.</div>
          ) : (
            <>
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Job</TableHead>
                      <TableHead>Raised By</TableHead>
                      <TableHead>Category</TableHead>
                      <TableHead>Status</TableHead>
                      <TableHead>Assigned To</TableHead>
                      <TableHead>Created</TableHead>
                      <TableHead className="w-[80px]"></TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {data.items.map((dispute) => (
                      <TableRow key={dispute.id}>
                        <TableCell className="font-medium max-w-[200px] truncate">{dispute.jobTitle}</TableCell>
                        <TableCell>{dispute.raisedByName}</TableCell>
                        <TableCell>{dispute.category}</TableCell>
                        <TableCell><StatusBadge status={dispute.status} /></TableCell>
                        <TableCell className="text-gray-500">{dispute.assignedToAdminName || 'Unassigned'}</TableCell>
                        <TableCell className="text-gray-500 text-sm">
                          {new Date(dispute.createdAt).toLocaleDateString()}
                        </TableCell>
                        <TableCell>
                          <Button asChild variant="ghost" size="sm">
                            <Link href={`/admin/disputes/${dispute.id}`}>View</Link>
                          </Button>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </div>

              {data.totalPages > 1 && (
                <div className="flex items-center justify-between border-t px-4 py-3">
                  <span className="text-sm text-gray-500">{data.totalCount} disputes total</span>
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
