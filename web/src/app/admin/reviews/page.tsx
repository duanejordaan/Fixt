'use client';

import { useEffect, useState, useCallback } from 'react';
import { adminApi } from '@/lib/admin-api';
import type { AdminReviewListItem, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, ChevronLeft, ChevronRight, Eye, EyeOff, Star } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminReviewsPage() {
  const [data, setData] = useState<AdminPagedResult<AdminReviewListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<'all' | 'visible' | 'hidden'>('all');
  const [page, setPage] = useState(1);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await adminApi.getReviews({
        isVisible: filter === 'all' ? undefined : filter === 'visible',
        page,
        pageSize: 20,
      });
      setData(result);
    } catch (error) {
      console.error('Failed to load reviews:', error);
    } finally {
      setLoading(false);
    }
  }, [filter, page]);

  useEffect(() => { load(); }, [load]);

  const handleHide = async (id: string) => {
    await adminApi.hideReview(id);
    toast.success('Review hidden');
    load();
  };

  const handleShow = async (id: string) => {
    await adminApi.showReview(id);
    toast.success('Review visible again');
    load();
  };

  const renderStars = (rating: number) => {
    return (
      <div className="flex items-center gap-0.5">
        {Array.from({ length: 5 }).map((_, i) => (
          <Star
            key={i}
            className={`h-3.5 w-3.5 ${i < rating ? 'text-yellow-400 fill-yellow-400' : 'text-gray-200'}`}
          />
        ))}
      </div>
    );
  };

  return (
    <div>
      <AdminPageHeader
        title="Review Moderation"
        description="Manage review visibility across the platform"
      />

      <Card className="mb-6">
        <CardContent className="p-4">
          <div className="flex gap-1">
            {(['all', 'visible', 'hidden'] as const).map((f) => (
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
            <div className="text-center py-20 text-gray-500">No reviews found.</div>
          ) : (
            <>
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Job</TableHead>
                      <TableHead>Client</TableHead>
                      <TableHead>Tradie</TableHead>
                      <TableHead>Rating</TableHead>
                      <TableHead>Comment</TableHead>
                      <TableHead>Visibility</TableHead>
                      <TableHead>Date</TableHead>
                      <TableHead className="w-[100px]">Actions</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {data.items.map((review) => (
                      <TableRow key={review.id} className={!review.isVisible ? 'opacity-60' : ''}>
                        <TableCell className="font-medium max-w-[150px] truncate">{review.jobTitle}</TableCell>
                        <TableCell className="text-gray-500">{review.clientName}</TableCell>
                        <TableCell className="text-gray-500">{review.tradieBusinessName}</TableCell>
                        <TableCell>{renderStars(review.rating)}</TableCell>
                        <TableCell className="max-w-[200px] truncate text-gray-500 text-sm">
                          {review.comment || 'No comment'}
                        </TableCell>
                        <TableCell>
                          <StatusBadge status={review.isVisible ? 'Visible' : 'Hidden'} />
                        </TableCell>
                        <TableCell className="text-gray-500 text-sm">
                          {new Date(review.createdAt).toLocaleDateString()}
                        </TableCell>
                        <TableCell>
                          {review.isVisible ? (
                            <ConfirmDialog
                              trigger={
                                <Button variant="outline" size="sm" className="text-gray-500">
                                  <EyeOff className="h-4 w-4" />
                                </Button>
                              }
                              title="Hide Review"
                              description="This review will be hidden from public view. The tradie's rating will be recalculated."
                              confirmLabel="Hide"
                              variant="destructive"
                              onConfirm={() => handleHide(review.id)}
                            />
                          ) : (
                            <ConfirmDialog
                              trigger={
                                <Button variant="outline" size="sm" className="text-green-600">
                                  <Eye className="h-4 w-4" />
                                </Button>
                              }
                              title="Show Review"
                              description="This review will be visible to the public again."
                              confirmLabel="Show"
                              onConfirm={() => handleShow(review.id)}
                            />
                          )}
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </div>

              {data.totalPages > 1 && (
                <div className="flex items-center justify-between border-t px-4 py-3">
                  <span className="text-sm text-gray-500">{data.totalCount} reviews total</span>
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
