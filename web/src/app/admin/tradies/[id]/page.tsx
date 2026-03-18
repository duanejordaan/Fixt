'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminTradieListItem } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Loader2, ArrowLeft, CheckCircle, XCircle } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminTradieDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [tradie, setTradie] = useState<AdminTradieListItem | null>(null);
  const [loading, setLoading] = useState(true);

  const load = async () => {
    try {
      const data = await adminApi.getTradie(id);
      setTradie(data);
    } catch {
      toast.error('Failed to load tradie');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [id]);

  const handleVerify = async () => {
    await adminApi.verifyTradie(id);
    toast.success('Tradie verified');
    load();
  };

  const handleReject = async (reason?: string) => {
    if (!reason) return;
    await adminApi.rejectTradie(id, reason);
    toast.success('Tradie rejected');
    load();
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!tradie) {
    return <div className="text-center text-gray-500 py-10">Tradie not found.</div>;
  }

  return (
    <div>
      <AdminPageHeader
        title={tradie.businessName}
        description={`${tradie.userName} - ${tradie.userEmail}`}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle>Profile Details</CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-gray-500">Business Name</dt>
                <dd className="font-medium">{tradie.businessName}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Primary Trade</dt>
                <dd>{tradie.primaryTrade}</dd>
              </div>
              {tradie.additionalTrades && (
                <div>
                  <dt className="text-sm text-gray-500">Additional Trades</dt>
                  <dd>{tradie.additionalTrades}</dd>
                </div>
              )}
              <div>
                <dt className="text-sm text-gray-500">Experience</dt>
                <dd>{tradie.yearsExperience} years</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Verification Status</dt>
                <dd><StatusBadge status={tradie.verificationStatus} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">KYC Status</dt>
                <dd><StatusBadge status={tradie.kycStatus} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Rating</dt>
                <dd>{tradie.averageRating > 0 ? `${tradie.averageRating.toFixed(1)} (${tradie.totalReviews} reviews)` : 'No reviews'}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Completed Jobs</dt>
                <dd>{tradie.completedJobs}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Registered</dt>
                <dd>{new Date(tradie.createdAt).toLocaleString()}</dd>
              </div>
              {tradie.verifiedAt && (
                <div>
                  <dt className="text-sm text-gray-500">Verified At</dt>
                  <dd>{new Date(tradie.verifiedAt).toLocaleString()}</dd>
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
            {tradie.verificationStatus === 'Pending' && (
              <>
                <ConfirmDialog
                  trigger={
                    <Button className="w-full bg-green-600 hover:bg-green-700 text-white">
                      <CheckCircle className="h-4 w-4 mr-2" /> Approve Verification
                    </Button>
                  }
                  title="Verify Tradie"
                  description={`Approve ${tradie.businessName} as a verified tradie on the platform?`}
                  confirmLabel="Verify"
                  onConfirm={handleVerify}
                />
                <ConfirmDialog
                  trigger={
                    <Button variant="destructive" className="w-full">
                      <XCircle className="h-4 w-4 mr-2" /> Reject Verification
                    </Button>
                  }
                  title="Reject Tradie"
                  description={`Reject ${tradie.businessName}'s verification application?`}
                  confirmLabel="Reject"
                  variant="destructive"
                  requireReason
                  reasonLabel="Rejection Reason"
                  onConfirm={handleReject}
                />
              </>
            )}
            {tradie.verificationStatus === 'Verified' && (
              <p className="text-sm text-green-600 text-center">This tradie is verified.</p>
            )}
            {tradie.verificationStatus === 'Rejected' && (
              <p className="text-sm text-red-600 text-center">This tradie was rejected.</p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
