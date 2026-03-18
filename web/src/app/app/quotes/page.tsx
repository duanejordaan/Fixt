'use client';

import { useState, useEffect, useCallback } from 'react';
import Link from 'next/link';
import { toast } from 'sonner';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  Search,
  FileText,
  ArrowRight,
  Calendar,
  DollarSign,
  Clock,
  CheckCircle,
  XCircle,
  Loader2,
  RotateCcw,
} from 'lucide-react';
import type { Quote } from '@/types';
import { QuoteStatus } from '@/types';

const statusColors: Record<string, string> = {
  [QuoteStatus.Pending]: 'bg-yellow-100 text-yellow-700',
  [QuoteStatus.Accepted]: 'bg-green-100 text-green-700',
  [QuoteStatus.Rejected]: 'bg-red-100 text-red-700',
  [QuoteStatus.Withdrawn]: 'bg-gray-100 text-gray-700',
};

const statusIcons: Record<string, React.ElementType> = {
  [QuoteStatus.Pending]: Clock,
  [QuoteStatus.Accepted]: CheckCircle,
  [QuoteStatus.Rejected]: XCircle,
  [QuoteStatus.Withdrawn]: RotateCcw,
};

export default function QuotesPage() {
  const [searchQuery, setSearchQuery] = useState('');
  const [activeTab, setActiveTab] = useState('all');
  const [quotes, setQuotes] = useState<Quote[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [withdrawingId, setWithdrawingId] = useState<string | null>(null);

  const loadQuotes = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      // getMyQuotes returns QuoteSummary[], but we need more detail.
      // We'll fetch summaries first, then cast — the API may return full objects.
      const data = await api.getMyQuotes();
      // QuoteSummary[] is a subset of Quote — map into our display model
      setQuotes(
        data.map((q) => ({
          id: q.id,
          jobId: '',
          jobTitle: '',
          tradieProfileId: q.tradieProfileId,
          tradieBusinessName: q.tradieBusinessName,
          averageRating: q.averageRating,
          totalReviews: 0,
          amount: q.amount,
          description: '',
          estimatedDuration: q.estimatedDuration,
          status: q.status,
          createdAt: q.createdAt,
        }))
      );
    } catch {
      setError('Failed to load quotes. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadQuotes();
  }, [loadQuotes]);

  const handleWithdraw = async (quoteId: string) => {
    setWithdrawingId(quoteId);
    try {
      await api.withdrawQuote(quoteId);
      toast.success('Quote withdrawn successfully');
      await loadQuotes();
    } catch {
      toast.error('Failed to withdraw quote');
    } finally {
      setWithdrawingId(null);
    }
  };

  const filteredQuotes = quotes.filter((quote) => {
    const matchesSearch =
      !searchQuery ||
      quote.jobTitle.toLowerCase().includes(searchQuery.toLowerCase()) ||
      quote.tradieBusinessName.toLowerCase().includes(searchQuery.toLowerCase());

    if (activeTab === 'all') return matchesSearch;
    if (activeTab === 'pending')
      return matchesSearch && quote.status === QuoteStatus.Pending;
    if (activeTab === 'accepted')
      return matchesSearch && quote.status === QuoteStatus.Accepted;
    if (activeTab === 'rejected')
      return matchesSearch && quote.status === QuoteStatus.Rejected;
    return matchesSearch;
  });

  const formatDate = (dateString: string) =>
    new Date(dateString).toLocaleDateString('en-ZA', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    });

  const formatCurrency = (amount: number) => `R ${amount.toLocaleString()}`;

  const pendingCount = quotes.filter((q) => q.status === QuoteStatus.Pending).length;
  const acceptedCount = quotes.filter((q) => q.status === QuoteStatus.Accepted).length;

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">My Quotes</h2>
          <p className="text-gray-600">Track and manage all your submitted quotes</p>
        </div>
        <Link href="/app/jobs">
          <Button>
            <Search className="mr-2 h-4 w-4" />
            Find Jobs to Quote
          </Button>
        </Link>
      </div>

      {/* Summary Cards */}
      <div className="grid gap-4 sm:grid-cols-3">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-blue-100">
                <FileText className="h-6 w-6 text-blue-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Total Quotes</p>
                <p className="text-2xl font-bold text-gray-900">{quotes.length}</p>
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
                <p className="text-sm text-gray-500">Pending</p>
                <p className="text-2xl font-bold text-gray-900">{pendingCount}</p>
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
                <p className="text-sm text-gray-500">Accepted</p>
                <p className="text-2xl font-bold text-gray-900">{acceptedCount}</p>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Search */}
      <Card>
        <CardContent className="p-4">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
            <Input
              placeholder="Search quotes by job title..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="pl-10"
            />
          </div>
        </CardContent>
      </Card>

      {/* Tabs */}
      <Tabs value={activeTab} onValueChange={setActiveTab}>
        <TabsList>
          <TabsTrigger value="all">All Quotes</TabsTrigger>
          <TabsTrigger value="pending">Pending</TabsTrigger>
          <TabsTrigger value="accepted">Accepted</TabsTrigger>
          <TabsTrigger value="rejected">Rejected</TabsTrigger>
        </TabsList>

        <TabsContent value={activeTab} className="mt-6">
          {loading ? (
            <div className="flex items-center justify-center py-16">
              <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
            </div>
          ) : error ? (
            <Card>
              <CardContent className="flex flex-col items-center justify-center py-12">
                <p className="text-red-600">{error}</p>
                <Button onClick={loadQuotes} className="mt-4">
                  Try Again
                </Button>
              </CardContent>
            </Card>
          ) : filteredQuotes.length === 0 ? (
            <Card>
              <CardContent className="flex flex-col items-center justify-center py-12">
                <div className="flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
                  <FileText className="h-8 w-8 text-gray-400" />
                </div>
                <h3 className="mt-4 text-lg font-medium text-gray-900">No quotes found</h3>
                <p className="mt-1 text-center text-gray-500">
                  {searchQuery
                    ? 'Try adjusting your search terms'
                    : 'Browse available jobs and submit your first quote'}
                </p>
                <Link href="/app/jobs" className="mt-4">
                  <Button>
                    <Search className="mr-2 h-4 w-4" />
                    Browse Jobs
                  </Button>
                </Link>
              </CardContent>
            </Card>
          ) : (
            <div className="grid gap-4">
              {filteredQuotes.map((quote) => {
                const StatusIcon = statusIcons[quote.status] || Clock;
                return (
                  <Card key={quote.id} className="transition-shadow hover:shadow-md">
                    <CardContent className="p-6">
                      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
                        <div className="min-w-0 flex-1 space-y-3">
                          <div className="flex flex-wrap items-center gap-2">
                            <Badge className={statusColors[quote.status] || 'bg-gray-100 text-gray-700'}>
                              <StatusIcon className="mr-1 h-3 w-3" />
                              {quote.status}
                            </Badge>
                          </div>

                          {quote.jobTitle ? (
                            <div>
                              <p className="text-lg font-semibold text-gray-900">
                                {quote.jobTitle}
                              </p>
                            </div>
                          ) : (
                            <div>
                              <p className="text-lg font-semibold text-gray-900">
                                Quote #{quote.id.slice(0, 8)}
                              </p>
                            </div>
                          )}

                          <div className="flex flex-wrap items-center gap-4 text-sm text-gray-500">
                            <span className="flex items-center gap-1">
                              <DollarSign className="h-4 w-4" />
                              {formatCurrency(quote.amount)}
                            </span>
                            {quote.estimatedDuration && (
                              <span className="flex items-center gap-1">
                                <Clock className="h-4 w-4" />
                                {quote.estimatedDuration}
                              </span>
                            )}
                            <span className="flex items-center gap-1">
                              <Calendar className="h-4 w-4" />
                              Submitted {formatDate(quote.createdAt)}
                            </span>
                          </div>
                        </div>

                        <div className="flex shrink-0 flex-col items-end gap-2">
                          <div className="text-right">
                            <p className="text-2xl font-bold text-gray-900">
                              {formatCurrency(quote.amount)}
                            </p>
                          </div>
                          <div className="flex gap-2">
                            {quote.status === QuoteStatus.Pending && (
                              <Button
                                variant="outline"
                                size="sm"
                                className="text-red-600 hover:bg-red-50"
                                onClick={() => handleWithdraw(quote.id)}
                                disabled={withdrawingId === quote.id}
                              >
                                {withdrawingId === quote.id ? (
                                  <Loader2 className="mr-1 h-3 w-3 animate-spin" />
                                ) : (
                                  <RotateCcw className="mr-1 h-3 w-3" />
                                )}
                                Withdraw
                              </Button>
                            )}
                            {quote.jobId && (
                              <Link href={`/app/jobs/${quote.jobId}`}>
                                <Button variant="outline" size="sm">
                                  View Job
                                  <ArrowRight className="ml-1 h-3 w-3" />
                                </Button>
                              </Link>
                            )}
                          </div>
                        </div>
                      </div>
                    </CardContent>
                  </Card>
                );
              })}
            </div>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}
