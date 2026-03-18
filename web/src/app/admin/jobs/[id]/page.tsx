'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminJobDetail } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Loader2, ArrowLeft, XCircle } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminJobDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [job, setJob] = useState<AdminJobDetail | null>(null);
  const [loading, setLoading] = useState(true);

  const load = async () => {
    try {
      const data = await adminApi.getJob(id);
      setJob(data);
    } catch {
      toast.error('Failed to load job');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [id]);

  const handleForceCancel = async () => {
    await adminApi.forceCancel(id);
    toast.success('Job cancelled');
    load();
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!job) {
    return <div className="text-center text-gray-500 py-10">Job not found.</div>;
  }

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  return (
    <div>
      <AdminPageHeader
        title={job.title}
        description={`${job.category} - ${job.city}, ${job.province}`}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle>Job Details</CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-gray-500">Status</dt>
                <dd><StatusBadge status={job.status} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Client</dt>
                <dd>{job.clientName}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Category</dt>
                <dd>{job.category}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Urgency</dt>
                <dd>{job.urgency || 'Normal'}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Budget</dt>
                <dd>
                  {job.budgetMin || job.budgetMax
                    ? `${job.budgetMin ? formatCurrency(job.budgetMin) : '?'} - ${job.budgetMax ? formatCurrency(job.budgetMax) : '?'}`
                    : 'Open budget'}
                </dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Quotes</dt>
                <dd>{job.quoteCount}</dd>
              </div>
              <div className="sm:col-span-2">
                <dt className="text-sm text-gray-500">Address</dt>
                <dd>{[job.address, job.city, job.province, job.postalCode].filter(Boolean).join(', ')}</dd>
              </div>
              <div className="sm:col-span-2">
                <dt className="text-sm text-gray-500">Description</dt>
                <dd className="mt-1 whitespace-pre-wrap">{job.description}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Created</dt>
                <dd>{new Date(job.createdAt).toLocaleString()}</dd>
              </div>
              {job.publishedAt && (
                <div>
                  <dt className="text-sm text-gray-500">Published</dt>
                  <dd>{new Date(job.publishedAt).toLocaleString()}</dd>
                </div>
              )}
            </dl>

            <div className="flex gap-2 mt-4">
              {job.hasEscrow && <StatusBadge status="Escrow Active" />}
              {job.hasDispute && <StatusBadge status="Disputed" />}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Admin Actions</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {job.status !== 'Cancelled' && job.status !== 'Completed' ? (
              <ConfirmDialog
                trigger={
                  <Button variant="destructive" className="w-full">
                    <XCircle className="h-4 w-4 mr-2" /> Force Cancel Job
                  </Button>
                }
                title="Force Cancel Job"
                description="This will cancel the job immediately. This action cannot be undone. Any escrow funds may need manual handling."
                confirmLabel="Cancel Job"
                variant="destructive"
                onConfirm={handleForceCancel}
              />
            ) : (
              <p className="text-sm text-gray-500 text-center">
                Job is {job.status.toLowerCase()}. No actions available.
              </p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
