'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import { useAuth } from '@/contexts/auth-context';
import type { AdminUserDetail } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { ConfirmDialog } from '@/components/admin/confirm-dialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Loader2, ArrowLeft, ShieldOff, ShieldCheck, AlertTriangle } from 'lucide-react';
import { toast } from 'sonner';
import Link from 'next/link';

export default function AdminUserDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const { user: currentUser } = useAuth();
  const [user, setUser] = useState<AdminUserDetail | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function load() {
      try {
        const data = await adminApi.getUser(id);
        setUser(data);
      } catch {
        toast.error('Failed to load user');
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [id]);

  const handleFreeze = async (reason?: string) => {
    if (!reason) return;
    await adminApi.freezeAccount(id, reason);
    toast.success('Account frozen');
    const data = await adminApi.getUser(id);
    setUser(data);
  };

  const handleUnfreeze = async () => {
    await adminApi.unfreezeAccount(id);
    toast.success('Account unfrozen');
    const data = await adminApi.getUser(id);
    setUser(data);
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!user) {
    return <div className="text-center text-gray-500 py-10">User not found.</div>;
  }

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  return (
    <div>
      <AdminPageHeader
        title={`${user.firstName} ${user.lastName}`}
        description={user.email}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        {/* User Info */}
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle>User Information</CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm text-gray-500">Role</dt>
                <dd><StatusBadge status={user.role} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Status</dt>
                <dd><StatusBadge status={user.isActive ? 'Active' : 'Inactive'} /></dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Email Confirmed</dt>
                <dd>{user.emailConfirmed ? 'Yes' : 'No'}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Phone</dt>
                <dd>{user.phoneNumber || 'Not provided'}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Registered</dt>
                <dd>{new Date(user.createdAt).toLocaleString()}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Last Login</dt>
                <dd>{user.lastLoginAt ? new Date(user.lastLoginAt).toLocaleString() : 'Never'}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Jobs</dt>
                <dd>{user.totalJobs}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Reviews</dt>
                <dd>{user.totalReviews}</dd>
              </div>
              <div>
                <dt className="text-sm text-gray-500">Disputes</dt>
                <dd>{user.totalDisputes}</dd>
              </div>
            </dl>
          </CardContent>
        </Card>

        {/* Actions */}
        <Card>
          <CardHeader>
            <CardTitle>Actions</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {user.isActive ? (
              <ConfirmDialog
                trigger={
                  <Button variant="destructive" className="w-full">
                    <ShieldOff className="h-4 w-4 mr-2" /> Freeze Account
                  </Button>
                }
                title="Freeze Account"
                description={`This will deactivate the user and freeze their wallet. ${user.firstName} will be unable to use the platform.`}
                confirmLabel="Freeze"
                variant="destructive"
                requireReason
                reasonLabel="Freeze Reason"
                onConfirm={handleFreeze}
              />
            ) : (
              <ConfirmDialog
                trigger={
                  <Button variant="default" className="w-full">
                    <ShieldCheck className="h-4 w-4 mr-2" /> Unfreeze Account
                  </Button>
                }
                title="Unfreeze Account"
                description={`This will reactivate ${user.firstName}'s account and unfreeze their wallet.`}
                confirmLabel="Unfreeze"
                onConfirm={handleUnfreeze}
              />
            )}
          </CardContent>
        </Card>

        {/* Tradie Profile */}
        {user.tradieProfile && (
          <Card className="lg:col-span-2">
            <CardHeader>
              <CardTitle>Tradie Profile</CardTitle>
            </CardHeader>
            <CardContent>
              <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                <div>
                  <dt className="text-sm text-gray-500">Business Name</dt>
                  <dd className="font-medium">{user.tradieProfile.businessName}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Primary Trade</dt>
                  <dd>{user.tradieProfile.primaryTrade}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Experience</dt>
                  <dd>{user.tradieProfile.yearsExperience} years</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Verification</dt>
                  <dd><StatusBadge status={user.tradieProfile.verificationStatus} /></dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">KYC Status</dt>
                  <dd><StatusBadge status={user.tradieProfile.kycStatus} /></dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Rating</dt>
                  <dd>{user.tradieProfile.averageRating.toFixed(1)} ({user.tradieProfile.totalReviews} reviews)</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Completed Jobs</dt>
                  <dd>{user.tradieProfile.completedJobs}</dd>
                </div>
              </dl>
            </CardContent>
          </Card>
        )}

        {/* Wallet */}
        {user.wallet && (
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                Wallet
                {user.wallet.isFrozen && <StatusBadge status="Frozen" />}
              </CardTitle>
            </CardHeader>
            <CardContent>
              <dl className="space-y-3">
                <div>
                  <dt className="text-sm text-gray-500">Available Balance</dt>
                  <dd className="text-xl font-bold">{formatCurrency(user.wallet.availableBalance)}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Pending Balance</dt>
                  <dd>{formatCurrency(user.wallet.pendingBalance)}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Total Earnings</dt>
                  <dd>{formatCurrency(user.wallet.totalEarnings)}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Total Withdrawals</dt>
                  <dd>{formatCurrency(user.wallet.totalWithdrawals)}</dd>
                </div>
                {user.wallet.freezeReason && (
                  <div>
                    <dt className="text-sm text-gray-500 flex items-center gap-1">
                      <AlertTriangle className="h-3 w-3 text-red-500" /> Freeze Reason
                    </dt>
                    <dd className="text-red-600 text-sm">{user.wallet.freezeReason}</dd>
                  </div>
                )}
              </dl>
            </CardContent>
          </Card>
        )}

        {/* Client Profile */}
        {user.clientProfile && (
          <Card>
            <CardHeader>
              <CardTitle>Client Profile</CardTitle>
            </CardHeader>
            <CardContent>
              <dl className="space-y-3">
                <div>
                  <dt className="text-sm text-gray-500">Company</dt>
                  <dd>{user.clientProfile.companyName || 'Not provided'}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Location</dt>
                  <dd>{[user.clientProfile.city, user.clientProfile.province].filter(Boolean).join(', ') || 'Not provided'}</dd>
                </div>
                <div>
                  <dt className="text-sm text-gray-500">Verification</dt>
                  <dd><StatusBadge status={user.clientProfile.verificationStatus} /></dd>
                </div>
              </dl>
            </CardContent>
          </Card>
        )}
      </div>
    </div>
  );
}
