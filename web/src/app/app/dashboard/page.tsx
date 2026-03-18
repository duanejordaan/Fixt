'use client';

import { useEffect, useState } from 'react';
import { useAuth, useUserRole } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import Link from 'next/link';
import {
  Briefcase,
  FileText,
  Wallet,
  TrendingUp,
  Clock,
  CheckCircle,
  Plus,
  ArrowRight,
  Bell,
  Loader2,
} from 'lucide-react';
import type { JobSummary, Notification, WalletSummary } from '@/types';
import { JobStatus } from '@/types';

export default function DashboardPage() {
  const { user } = useAuth();
  const { isClient, isTradie } = useUserRole();

  const [jobs, setJobs] = useState<JobSummary[]>([]);
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [walletSummary, setWalletSummary] = useState<WalletSummary | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const loadDashboard = async () => {
      setLoading(true);
      try {
        const promises: Promise<void>[] = [];

        // Load jobs
        if (isClient) {
          promises.push(
            api.getMyJobs().then((data) => setJobs(data)).catch(() => {})
          );
        } else if (isTradie) {
          promises.push(
            api.searchJobs({ page: 1, pageSize: 10 }).then((data) => setJobs(data.items)).catch(() => {})
          );
        }

        // Load notifications
        promises.push(
          api
            .getNotifications({ page: 1, pageSize: 5 })
            .then((data) => setNotifications(data.items))
            .catch(() => {})
        );

        // Load wallet summary for tradies
        if (isTradie) {
          promises.push(
            api.getWalletSummary().then((data) => setWalletSummary(data)).catch(() => {})
          );
        }

        await Promise.all(promises);
      } finally {
        setLoading(false);
      }
    };

    loadDashboard();
  }, [isClient, isTradie]);

  // Compute stats from real data
  const activeJobs = jobs.filter((j) =>
    [JobStatus.Open, JobStatus.QuotesReceived, JobStatus.Accepted, JobStatus.EscrowFunded, JobStatus.InProgress].includes(
      j.status as JobStatus
    )
  ).length;
  const pendingQuotes = jobs.reduce((sum, j) => sum + (j.quoteCount || 0), 0);
  const completedJobs = jobs.filter((j) => j.status === JobStatus.Completed).length;

  if (loading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Welcome Section */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">
            Welcome back, {user?.firstName}!
          </h2>
          <p className="text-gray-600">
            {isTradie
              ? "Here's what's happening with your jobs today."
              : "Here's an overview of your projects."}
          </p>
        </div>
        <Link href={isTradie ? '/app/jobs' : '/app/jobs/new'}>
          <Button>
            <Plus className="mr-2 h-4 w-4" />
            {isTradie ? 'Find Jobs' : 'Post a Job'}
          </Button>
        </Link>
      </div>

      {/* Stats Grid */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-blue-100">
                <Briefcase className="h-6 w-6 text-blue-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Active Jobs</p>
                <p className="text-2xl font-bold text-gray-900">{activeJobs}</p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-yellow-100">
                <Clock className="h-6 w-6 text-yellow-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">
                  {isClient ? 'Quotes Received' : 'Available Jobs'}
                </p>
                <p className="text-2xl font-bold text-gray-900">
                  {isClient ? pendingQuotes : jobs.length}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-green-100">
                <CheckCircle className="h-6 w-6 text-green-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Completed Jobs</p>
                <p className="text-2xl font-bold text-gray-900">{completedJobs}</p>
              </div>
            </div>
          </CardContent>
        </Card>

        {isTradie && walletSummary ? (
          <Card className="bg-gradient-to-br from-blue-600 to-blue-500 text-white">
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-white/20">
                  <Wallet className="h-6 w-6 text-white" />
                </div>
                <div className="min-w-0">
                  <p className="text-sm text-blue-100">Wallet Balance</p>
                  <p className="text-2xl font-bold">
                    R {walletSummary.availableBalance.toLocaleString()}
                  </p>
                </div>
              </div>
            </CardContent>
          </Card>
        ) : (
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-purple-100">
                  <TrendingUp className="h-6 w-6 text-purple-600" />
                </div>
                <div className="min-w-0">
                  <p className="text-sm text-gray-500">Total Jobs</p>
                  <p className="text-2xl font-bold text-gray-900">{jobs.length}</p>
                </div>
              </div>
            </CardContent>
          </Card>
        )}
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        {/* Quick Actions */}
        <Card>
          <CardHeader>
            <CardTitle>Quick Actions</CardTitle>
            <CardDescription>Common tasks you can do right now</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 sm:grid-cols-2">
            {isClient ? (
              <>
                <Link href="/app/jobs/new">
                  <Button variant="outline" className="h-auto w-full justify-start p-4">
                    <div className="flex items-center gap-3">
                      <Plus className="h-5 w-5 text-blue-600" />
                      <div className="text-left">
                        <p className="font-medium">Post a Job</p>
                        <p className="text-xs text-gray-500">Get quotes from tradies</p>
                      </div>
                    </div>
                  </Button>
                </Link>
                <Link href="/app/jobs">
                  <Button variant="outline" className="h-auto w-full justify-start p-4">
                    <div className="flex items-center gap-3">
                      <FileText className="h-5 w-5 text-blue-600" />
                      <div className="text-left">
                        <p className="font-medium">View Quotes</p>
                        <p className="text-xs text-gray-500">Review pending quotes</p>
                      </div>
                    </div>
                  </Button>
                </Link>
              </>
            ) : (
              <>
                <Link href="/app/jobs">
                  <Button variant="outline" className="h-auto w-full justify-start p-4">
                    <div className="flex items-center gap-3">
                      <Briefcase className="h-5 w-5 text-blue-600" />
                      <div className="text-left">
                        <p className="font-medium">Browse Jobs</p>
                        <p className="text-xs text-gray-500">Find new opportunities</p>
                      </div>
                    </div>
                  </Button>
                </Link>
                <Link href="/app/wallet">
                  <Button variant="outline" className="h-auto w-full justify-start p-4">
                    <div className="flex items-center gap-3">
                      <Wallet className="h-5 w-5 text-blue-600" />
                      <div className="text-left">
                        <p className="font-medium">Withdraw Funds</p>
                        <p className="text-xs text-gray-500">Transfer to your bank</p>
                      </div>
                    </div>
                  </Button>
                </Link>
              </>
            )}
          </CardContent>
        </Card>

        {/* Recent Activity (from notifications) */}
        <Card>
          <CardHeader className="flex flex-row items-center justify-between">
            <div>
              <CardTitle>Recent Activity</CardTitle>
              <CardDescription>Your latest updates</CardDescription>
            </div>
            <Link href="/app/notifications">
              <Button variant="ghost" size="sm">
                View all
                <ArrowRight className="ml-1 h-4 w-4" />
              </Button>
            </Link>
          </CardHeader>
          <CardContent>
            {notifications.length === 0 ? (
              <div className="flex flex-col items-center py-6 text-center">
                <Bell className="h-10 w-10 text-gray-300" />
                <p className="mt-2 text-sm text-gray-500">No recent activity</p>
              </div>
            ) : (
              <div className="space-y-4">
                {notifications.map((notification) => (
                  <div key={notification.id} className="flex items-start gap-3">
                    <div className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-blue-100">
                      <Bell className="h-4 w-4 text-blue-600" />
                    </div>
                    <div className="min-w-0 flex-1">
                      <p className="text-sm font-medium text-gray-900">{notification.title}</p>
                      <p className="truncate text-sm text-gray-500">{notification.message}</p>
                      <p className="text-xs text-gray-400">
                        {new Date(notification.createdAt).toLocaleDateString('en-ZA', {
                          day: 'numeric',
                          month: 'short',
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </p>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Tradie-specific: Pending Balance */}
      {isTradie && walletSummary && walletSummary.pendingBalance > 0 && (
        <Card className="border-yellow-200 bg-yellow-50">
          <CardContent className="flex flex-col items-center justify-between gap-4 p-6 sm:flex-row">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-full bg-yellow-100">
                <Clock className="h-6 w-6 text-yellow-600" />
              </div>
              <div>
                <p className="font-medium text-yellow-800">Pending Earnings</p>
                <p className="text-sm text-yellow-600">
                  R {walletSummary.pendingBalance.toLocaleString()} waiting to be released
                </p>
              </div>
            </div>
            <Link href="/app/jobs">
              <Button variant="outline" className="border-yellow-600 text-yellow-700 hover:bg-yellow-100">
                View Jobs
              </Button>
            </Link>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
