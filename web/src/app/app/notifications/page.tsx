'use client';

import { useState, useEffect, useCallback } from 'react';
import Link from 'next/link';
import { toast } from 'sonner';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  Bell,
  BellOff,
  CheckCheck,
  Briefcase,
  FileText,
  Wallet,
  MessageSquare,
  Shield,
  Loader2,
  ArrowRight,
} from 'lucide-react';
import type { Notification } from '@/types';
import { NotificationType } from '@/types';

const notificationIcons: Record<string, { icon: React.ElementType; color: string; bg: string }> = {
  [NotificationType.JobPosted]: { icon: Briefcase, color: 'text-blue-600', bg: 'bg-blue-100' },
  [NotificationType.QuoteReceived]: { icon: FileText, color: 'text-purple-600', bg: 'bg-purple-100' },
  [NotificationType.QuoteAccepted]: { icon: FileText, color: 'text-green-600', bg: 'bg-green-100' },
  [NotificationType.QuoteRejected]: { icon: FileText, color: 'text-red-600', bg: 'bg-red-100' },
  [NotificationType.EscrowFunded]: { icon: Shield, color: 'text-indigo-600', bg: 'bg-indigo-100' },
  [NotificationType.EscrowReleased]: { icon: Shield, color: 'text-green-600', bg: 'bg-green-100' },
  [NotificationType.PaymentReceived]: { icon: Wallet, color: 'text-green-600', bg: 'bg-green-100' },
  [NotificationType.WithdrawalCompleted]: { icon: Wallet, color: 'text-blue-600', bg: 'bg-blue-100' },
  [NotificationType.NewMessage]: { icon: MessageSquare, color: 'text-blue-600', bg: 'bg-blue-100' },
  [NotificationType.JobCompleted]: { icon: Briefcase, color: 'text-green-600', bg: 'bg-green-100' },
};

function getNotificationLink(notification: Notification): string | null {
  if (!notification.referenceId) return null;

  switch (notification.type) {
    case NotificationType.JobPosted:
    case NotificationType.JobCompleted:
      return `/app/jobs/${notification.referenceId}`;
    case NotificationType.QuoteReceived:
    case NotificationType.QuoteAccepted:
    case NotificationType.QuoteRejected:
      return notification.referenceType === 'Job'
        ? `/app/jobs/${notification.referenceId}`
        : `/app/quotes`;
    case NotificationType.EscrowFunded:
    case NotificationType.EscrowReleased:
      return `/app/jobs/${notification.referenceId}`;
    case NotificationType.PaymentReceived:
    case NotificationType.WithdrawalCompleted:
      return '/app/wallet';
    case NotificationType.NewMessage:
      return '/app/messages';
    default:
      return null;
  }
}

export default function NotificationsPage() {
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [activeTab, setActiveTab] = useState('all');
  const [loading, setLoading] = useState(true);
  const [markingAll, setMarkingAll] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [unreadCount, setUnreadCount] = useState(0);
  const [page, setPage] = useState(1);
  const [hasMore, setHasMore] = useState(false);
  const pageSize = 20;

  const loadNotifications = useCallback(
    async (pageNum: number, append = false) => {
      if (!append) setLoading(true);
      try {
        const isReadFilter = activeTab === 'unread' ? false : activeTab === 'read' ? true : undefined;
        const result = await api.getNotifications({
          isRead: isReadFilter,
          page: pageNum,
          pageSize,
        });
        if (append) {
          setNotifications((prev) => [...prev, ...result.items]);
        } else {
          setNotifications(result.items);
        }
        setTotalCount(result.totalCount);
        setHasMore(result.hasNextPage);
        setPage(pageNum);
      } catch {
        toast.error('Failed to load notifications');
      } finally {
        setLoading(false);
      }
    },
    [activeTab]
  );

  // Load unread count separately
  const loadUnreadCount = useCallback(async () => {
    try {
      const summary = await api.getUnreadNotificationCount();
      setUnreadCount(summary.unreadCount);
    } catch {
      // Silently fail
    }
  }, []);

  useEffect(() => {
    loadNotifications(1);
    loadUnreadCount();
  }, [loadNotifications, loadUnreadCount]);

  const handleMarkAsRead = async (id: string) => {
    try {
      await api.markNotificationAsRead(id);
      setNotifications((prev) =>
        prev.map((n) => (n.id === id ? { ...n, isRead: true, readAt: new Date().toISOString() } : n))
      );
      setUnreadCount((prev) => Math.max(0, prev - 1));
    } catch {
      toast.error('Failed to mark notification as read');
    }
  };

  const handleMarkAllAsRead = async () => {
    setMarkingAll(true);
    try {
      await api.markAllNotificationsAsRead();
      setNotifications((prev) =>
        prev.map((n) => ({ ...n, isRead: true, readAt: new Date().toISOString() }))
      );
      setUnreadCount(0);
      toast.success('All notifications marked as read');
    } catch {
      toast.error('Failed to mark all as read');
    } finally {
      setMarkingAll(false);
    }
  };

  const handleLoadMore = () => {
    loadNotifications(page + 1, true);
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMs / 3600000);
    const diffDays = Math.floor(diffMs / 86400000);

    if (diffMins < 1) return 'Just now';
    if (diffMins < 60) return `${diffMins}m ago`;
    if (diffHours < 24) return `${diffHours}h ago`;
    if (diffDays < 7) return `${diffDays}d ago`;

    return date.toLocaleDateString('en-ZA', {
      day: 'numeric',
      month: 'short',
      year: date.getFullYear() !== now.getFullYear() ? 'numeric' : undefined,
    });
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Notifications</h2>
          <p className="text-gray-600">
            {unreadCount > 0
              ? `You have ${unreadCount} unread notification${unreadCount !== 1 ? 's' : ''}`
              : "You're all caught up"}
          </p>
        </div>
        {unreadCount > 0 && (
          <Button
            variant="outline"
            onClick={handleMarkAllAsRead}
            disabled={markingAll}
          >
            {markingAll ? (
              <Loader2 className="mr-2 h-4 w-4 animate-spin" />
            ) : (
              <CheckCheck className="mr-2 h-4 w-4" />
            )}
            Mark All as Read
          </Button>
        )}
      </div>

      {/* Tabs */}
      <Tabs value={activeTab} onValueChange={(val) => { setActiveTab(val); setPage(1); }}>
        <TabsList>
          <TabsTrigger value="all">
            All
            {totalCount > 0 && (
              <Badge variant="secondary" className="ml-2">
                {totalCount}
              </Badge>
            )}
          </TabsTrigger>
          <TabsTrigger value="unread">
            Unread
            {unreadCount > 0 && (
              <Badge className="ml-2 bg-blue-600">
                {unreadCount}
              </Badge>
            )}
          </TabsTrigger>
          <TabsTrigger value="read">Read</TabsTrigger>
        </TabsList>

        <TabsContent value={activeTab} className="mt-6">
          {loading ? (
            <div className="flex items-center justify-center py-16">
              <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
            </div>
          ) : notifications.length === 0 ? (
            <Card>
              <CardContent className="flex flex-col items-center justify-center py-12">
                <div className="flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
                  <BellOff className="h-8 w-8 text-gray-400" />
                </div>
                <h3 className="mt-4 text-lg font-medium text-gray-900">No notifications</h3>
                <p className="mt-1 text-center text-gray-500">
                  {activeTab === 'unread'
                    ? "You've read all your notifications"
                    : "You don't have any notifications yet"}
                </p>
              </CardContent>
            </Card>
          ) : (
            <Card>
              <CardContent className="divide-y p-0">
                {notifications.map((notification) => {
                  const iconConfig = notificationIcons[notification.type] || {
                    icon: Bell,
                    color: 'text-gray-600',
                    bg: 'bg-gray-100',
                  };
                  const IconComponent = iconConfig.icon;
                  const link = getNotificationLink(notification);

                  return (
                    <div
                      key={notification.id}
                      className={`flex items-start gap-4 p-4 transition-colors ${
                        !notification.isRead
                          ? 'bg-blue-50/50 hover:bg-blue-50'
                          : 'hover:bg-gray-50'
                      }`}
                    >
                      <div
                        className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-full ${iconConfig.bg}`}
                      >
                        <IconComponent className={`h-5 w-5 ${iconConfig.color}`} />
                      </div>
                      <div className="min-w-0 flex-1">
                        <div className="flex flex-col gap-1 sm:flex-row sm:items-start sm:justify-between">
                          <div className="min-w-0 flex-1">
                            <p
                              className={`text-sm ${
                                !notification.isRead
                                  ? 'font-semibold text-gray-900'
                                  : 'font-medium text-gray-700'
                              }`}
                            >
                              {notification.title}
                            </p>
                            <p className="mt-0.5 text-sm text-gray-500">
                              {notification.message}
                            </p>
                          </div>
                          <span className="shrink-0 text-xs text-gray-400">
                            {formatDate(notification.createdAt)}
                          </span>
                        </div>
                        <div className="mt-2 flex flex-wrap items-center gap-2">
                          {!notification.isRead && (
                            <Button
                              variant="ghost"
                              size="sm"
                              className="h-7 text-xs text-blue-600 hover:text-blue-700"
                              onClick={() => handleMarkAsRead(notification.id)}
                            >
                              Mark as read
                            </Button>
                          )}
                          {link && (
                            <Link href={link}>
                              <Button variant="ghost" size="sm" className="h-7 text-xs">
                                View
                                <ArrowRight className="ml-1 h-3 w-3" />
                              </Button>
                            </Link>
                          )}
                        </div>
                      </div>
                      {!notification.isRead && (
                        <div className="mt-2 h-2.5 w-2.5 shrink-0 rounded-full bg-blue-600" />
                      )}
                    </div>
                  );
                })}
              </CardContent>

              {/* Load More */}
              {hasMore && (
                <div className="border-t p-4 text-center">
                  <Button variant="outline" onClick={handleLoadMore}>
                    Load More
                  </Button>
                </div>
              )}
            </Card>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}
