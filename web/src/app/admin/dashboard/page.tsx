'use client';

import { useEffect, useState } from 'react';
import Link from 'next/link';
import { adminApi } from '@/lib/admin-api';
import type { DashboardStats, RecentActivity } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatCard } from '@/components/admin/stat-card';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import {
  Users,
  Briefcase,
  Landmark,
  AlertTriangle,
  ArrowDownToLine,
  ShieldCheck,
  DollarSign,
  CheckCircle,
  Loader2,
} from 'lucide-react';

export default function AdminDashboardPage() {
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [activity, setActivity] = useState<RecentActivity[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function load() {
      try {
        const [statsData, activityData] = await Promise.all([
          adminApi.getStats(),
          adminApi.getRecentActivity(15),
        ]);
        setStats(statsData);
        setActivity(activityData);
      } catch (error) {
        console.error('Failed to load dashboard:', error);
      } finally {
        setLoading(false);
      }
    }
    load();
  }, []);

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!stats) {
    return <div className="text-center text-gray-500 py-10">Failed to load dashboard data.</div>;
  }

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  const activityTypeColors: Record<string, string> = {
    UserRegistered: 'bg-blue-100 text-blue-800',
    JobCreated: 'bg-green-100 text-green-800',
    DisputeOpened: 'bg-red-100 text-red-800',
    WithdrawalRequested: 'bg-yellow-100 text-yellow-800',
  };

  return (
    <div>
      <AdminPageHeader
        title="Dashboard"
        description="Platform overview and key metrics"
      />

      {/* KPI Cards */}
      <div className="grid gap-4 grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 mb-8">
        <StatCard
          title="Total Users"
          value={stats.totalUsers}
          description={`${stats.totalClients} clients, ${stats.totalTradies} tradies`}
          icon={Users}
        />
        <StatCard
          title="Active Jobs"
          value={stats.activeJobs}
          description={`${stats.totalJobs} total, ${stats.completedJobs} completed`}
          icon={Briefcase}
        />
        <StatCard
          title="Escrow Held"
          value={formatCurrency(stats.totalEscrowHeld)}
          description="Currently held in escrow"
          icon={Landmark}
        />
        <StatCard
          title="Total Revenue"
          value={formatCurrency(stats.totalRevenue)}
          description="Platform earnings"
          icon={DollarSign}
        />
      </div>

      {/* Action Items */}
      <div className="grid gap-4 grid-cols-1 sm:grid-cols-3 mb-8">
        <Link href="/admin/disputes?status=Open">
          <Card className="cursor-pointer hover:shadow-md transition-shadow">
            <CardContent className="flex items-center gap-4 p-6">
              <div className="flex h-12 w-12 items-center justify-center rounded-full bg-red-100 shrink-0">
                <AlertTriangle className="h-6 w-6 text-red-600" />
              </div>
              <div className="min-w-0">
                <p className="text-2xl font-bold">{stats.pendingDisputes}</p>
                <p className="text-sm text-gray-500 truncate">Pending Disputes</p>
              </div>
            </CardContent>
          </Card>
        </Link>
        <Link href="/admin/withdrawals?status=AwaitingApproval">
          <Card className="cursor-pointer hover:shadow-md transition-shadow">
            <CardContent className="flex items-center gap-4 p-6">
              <div className="flex h-12 w-12 items-center justify-center rounded-full bg-yellow-100 shrink-0">
                <ArrowDownToLine className="h-6 w-6 text-yellow-600" />
              </div>
              <div className="min-w-0">
                <p className="text-2xl font-bold">{stats.pendingWithdrawals}</p>
                <p className="text-sm text-gray-500 truncate">Pending Withdrawals</p>
              </div>
            </CardContent>
          </Card>
        </Link>
        <Link href="/admin/tradies?verificationStatus=Pending">
          <Card className="cursor-pointer hover:shadow-md transition-shadow">
            <CardContent className="flex items-center gap-4 p-6">
              <div className="flex h-12 w-12 items-center justify-center rounded-full bg-blue-100 shrink-0">
                <ShieldCheck className="h-6 w-6 text-blue-600" />
              </div>
              <div className="min-w-0">
                <p className="text-2xl font-bold">{stats.pendingVerifications}</p>
                <p className="text-sm text-gray-500 truncate">Pending Verifications</p>
              </div>
            </CardContent>
          </Card>
        </Link>
      </div>

      {/* Recent Activity */}
      <Card>
        <CardHeader>
          <CardTitle>Recent Activity</CardTitle>
        </CardHeader>
        <CardContent>
          {activity.length === 0 ? (
            <p className="text-gray-500 text-sm">No recent activity.</p>
          ) : (
            <div className="space-y-3">
              {activity.map((item, idx) => (
                <div key={idx} className="flex items-center gap-3 text-sm">
                  <Badge variant="outline" className={`${activityTypeColors[item.type] || 'bg-gray-100 text-gray-800'} border-0 shrink-0`}>
                    {item.type.replace(/([A-Z])/g, ' $1').trim()}
                  </Badge>
                  <span className="text-gray-700 truncate flex-1">{item.description}</span>
                  <span className="text-gray-400 text-xs shrink-0 whitespace-nowrap">
                    {new Date(item.occurredAt).toLocaleDateString()}
                  </span>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
