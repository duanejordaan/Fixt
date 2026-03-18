'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import { useAuth } from '@/contexts/auth-context';
import type { AdminDisputeDetail } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Loader2, ArrowLeft, UserCheck, CheckCircle } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminDisputeDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const { user } = useAuth();
  const [dispute, setDispute] = useState<AdminDisputeDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [resolution, setResolution] = useState('');
  const [resolutionNotes, setResolutionNotes] = useState('');
  const [resolving, setResolving] = useState(false);

  const load = async () => {
    try {
      const data = await adminApi.getDispute(id);
      setDispute(data);
    } catch {
      toast.error('Failed to load dispute');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [id]);

  const handleAssignToMe = async () => {
    if (!user) return;
    await adminApi.assignDispute(id, user.id);
    toast.success('Dispute assigned to you');
    load();
  };

  const handleResolve = async () => {
    if (!resolution.trim()) return;
    setResolving(true);
    try {
      await adminApi.resolveDispute(id, resolution, resolutionNotes || undefined);
      toast.success('Dispute resolved');
      load();
    } catch {
      toast.error('Failed to resolve dispute');
    } finally {
      setResolving(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!dispute) {
    return <div className="text-center text-gray-500 py-10">Dispute not found.</div>;
  }

  const isResolved = dispute.status === 'Resolved' || dispute.status === 'Closed';

  return (
    <div>
      <AdminPageHeader
        title={`Dispute: ${dispute.category}`}
        description={`Job: ${dispute.jobTitle}`}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle>Dispute Details</CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-gray-500">Status</dt>
                <dd><StatusBadge status={dispute.status} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Category</dt>
                <dd>{dispute.category}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Raised By</dt>
                <dd>{dispute.raisedByName}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Assigned To</dt>
                <dd>{dispute.assignedToAdminName || 'Unassigned'}</dd>
              </div>
              <div className="sm:col-span-2">
                <dt className="text-sm text-gray-500">Description</dt>
                <dd className="mt-1 whitespace-pre-wrap">{dispute.description}</dd>
              </div>
              {dispute.desiredResolution && (
                <div className="sm:col-span-2">
                  <dt className="text-sm text-gray-500">Desired Resolution</dt>
                  <dd className="mt-1">{dispute.desiredResolution}</dd>
                </div>
              )}
              {dispute.evidenceUrls && (
                <div className="sm:col-span-2">
                  <dt className="text-sm text-gray-500">Evidence</dt>
                  <dd className="mt-1 text-sm break-all">{dispute.evidenceUrls}</dd>
                </div>
              )}
              <div>
                <dt className="text-sm text-gray-500">Created</dt>
                <dd>{new Date(dispute.createdAt).toLocaleString()}</dd>
              </div>
              {dispute.resolvedAt && (
                <div>
                  <dt className="text-sm text-gray-500">Resolved At</dt>
                  <dd>{new Date(dispute.resolvedAt).toLocaleString()}</dd>
                </div>
              )}
            </dl>

            {dispute.resolution && (
              <div className="mt-6 p-4 bg-green-50 rounded-lg">
                <h3 className="font-medium text-green-800 mb-1">Resolution</h3>
                <p className="text-green-700">{dispute.resolution}</p>
                {dispute.resolutionNotes && (
                  <p className="text-green-600 text-sm mt-2">{dispute.resolutionNotes}</p>
                )}
              </div>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Actions</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            {!isResolved && !dispute.assignedToAdminId && (
              <ConfirmDialog
                trigger={
                  <Button className="w-full">
                    <UserCheck className="h-4 w-4 mr-2" /> Assign to Me
                  </Button>
                }
                title="Assign Dispute"
                description="Assign this dispute to yourself for resolution?"
                confirmLabel="Assign"
                onConfirm={handleAssignToMe}
              />
            )}

            {!isResolved && (
              <div className="space-y-3 border-t pt-4">
                <h3 className="font-medium text-sm">Resolve Dispute</h3>
                <div>
                  <Label htmlFor="resolution">Resolution</Label>
                  <Input
                    id="resolution"
                    value={resolution}
                    onChange={(e) => setResolution(e.target.value)}
                    placeholder="Enter resolution..."
                  />
                </div>
                <div>
                  <Label htmlFor="notes">Notes (optional)</Label>
                  <Input
                    id="notes"
                    value={resolutionNotes}
                    onChange={(e) => setResolutionNotes(e.target.value)}
                    placeholder="Additional notes..."
                  />
                </div>
                <Button
                  className="w-full"
                  onClick={handleResolve}
                  disabled={resolving || !resolution.trim()}
                >
                  {resolving ? (
                    <Loader2 className="h-4 w-4 animate-spin mr-2" />
                  ) : (
                    <CheckCircle className="h-4 w-4 mr-2" />
                  )}
                  Resolve Dispute
                </Button>
              </div>
            )}

            {isResolved && (
              <p className="text-sm text-green-600 text-center">This dispute has been resolved.</p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
