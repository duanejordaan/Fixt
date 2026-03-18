'use client';

import { useState, useEffect, useCallback } from 'react';
import Link from 'next/link';
import { useUserRole } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  Plus,
  Search,
  MapPin,
  Calendar,
  DollarSign,
  ArrowRight,
  Filter,
  Loader2,
} from 'lucide-react';
import type { JobSummary } from '@/types';
import { JobStatus } from '@/types';

const statusColors: Record<string, string> = {
  [JobStatus.Draft]: 'bg-gray-100 text-gray-700',
  [JobStatus.Open]: 'bg-blue-100 text-blue-700',
  [JobStatus.QuotesReceived]: 'bg-yellow-100 text-yellow-700',
  [JobStatus.Accepted]: 'bg-purple-100 text-purple-700',
  [JobStatus.EscrowFunded]: 'bg-indigo-100 text-indigo-700',
  [JobStatus.InProgress]: 'bg-orange-100 text-orange-700',
  [JobStatus.PendingCompletion]: 'bg-emerald-100 text-emerald-700',
  [JobStatus.Completed]: 'bg-green-100 text-green-700',
  [JobStatus.Cancelled]: 'bg-red-100 text-red-700',
  [JobStatus.Disputed]: 'bg-red-100 text-red-700',
};

export default function JobsPage() {
  const { isClient, isTradie } = useUserRole();
  const [searchQuery, setSearchQuery] = useState('');
  const [activeTab, setActiveTab] = useState('all');
  const [jobs, setJobs] = useState<JobSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadJobs = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      if (isClient) {
        // Client: get their own jobs
        const data = await api.getMyJobs();
        setJobs(data);
      } else {
        // Tradie: search public jobs
        const data = await api.searchJobs({
          location: searchQuery || undefined,
          page: 1,
          pageSize: 50,
        });
        setJobs(data.items);
      }
    } catch {
      setError('Failed to load jobs. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [isClient, searchQuery]);

  useEffect(() => {
    loadJobs();
  }, [loadJobs]);

  // Client-side filtering for tabs and search (on top of server data)
  const filteredJobs = jobs.filter((job) => {
    const matchesSearch =
      !searchQuery ||
      job.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
      job.city.toLowerCase().includes(searchQuery.toLowerCase()) ||
      job.category.toLowerCase().includes(searchQuery.toLowerCase());

    if (activeTab === 'all') return matchesSearch;
    if (activeTab === 'active')
      return (
        matchesSearch &&
        [
          JobStatus.Draft,
          JobStatus.Open,
          JobStatus.QuotesReceived,
          JobStatus.Accepted,
          JobStatus.EscrowFunded,
          JobStatus.InProgress,
        ].includes(job.status as JobStatus)
      );
    if (activeTab === 'completed')
      return matchesSearch && job.status === JobStatus.Completed;
    return matchesSearch;
  });

  const formatDate = (dateString?: string) => {
    if (!dateString) return '';
    return new Date(dateString).toLocaleDateString('en-ZA', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    });
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">
            {isClient ? 'My Jobs' : 'Available Jobs'}
          </h2>
          <p className="text-gray-600">
            {isClient
              ? 'Manage your job postings and track progress'
              : 'Browse and quote on available jobs'}
          </p>
        </div>
        {isClient && (
          <Link href="/app/jobs/new">
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Post New Job
            </Button>
          </Link>
        )}
      </div>

      {/* Search and Filters */}
      <Card>
        <CardContent className="p-4">
          <div className="flex flex-col gap-4 sm:flex-row">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                placeholder="Search jobs by title, category, or location..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-10"
              />
            </div>
            <Button variant="outline" onClick={loadJobs}>
              <Filter className="mr-2 h-4 w-4" />
              Refresh
            </Button>
          </div>
        </CardContent>
      </Card>

      {/* Tabs */}
      <Tabs value={activeTab} onValueChange={setActiveTab}>
        <TabsList>
          <TabsTrigger value="all">All Jobs</TabsTrigger>
          <TabsTrigger value="active">Active</TabsTrigger>
          <TabsTrigger value="completed">Completed</TabsTrigger>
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
                <Button onClick={loadJobs} className="mt-4">
                  Try Again
                </Button>
              </CardContent>
            </Card>
          ) : filteredJobs.length === 0 ? (
            <Card>
              <CardContent className="flex flex-col items-center justify-center py-12">
                <div className="flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
                  <Search className="h-8 w-8 text-gray-400" />
                </div>
                <h3 className="mt-4 text-lg font-medium text-gray-900">No jobs found</h3>
                <p className="mt-1 text-gray-500">
                  {searchQuery
                    ? 'Try adjusting your search terms'
                    : isClient
                    ? 'Post your first job to get started'
                    : 'Check back later for new opportunities'}
                </p>
                {isClient && (
                  <Link href="/app/jobs/new" className="mt-4">
                    <Button>
                      <Plus className="mr-2 h-4 w-4" />
                      Post a Job
                    </Button>
                  </Link>
                )}
              </CardContent>
            </Card>
          ) : (
            <div className="grid gap-4">
              {filteredJobs.map((job) => (
                <Card key={job.id} className="transition-shadow hover:shadow-md">
                  <CardContent className="p-6">
                    <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
                      <div className="min-w-0 flex-1 space-y-3">
                        <div className="flex flex-wrap items-center gap-2">
                          <Badge variant="secondary">{job.category}</Badge>
                          <Badge className={statusColors[job.status] || 'bg-gray-100 text-gray-700'}>
                            {job.status}
                          </Badge>
                        </div>

                        <div>
                          <Link
                            href={`/app/jobs/${job.id}`}
                            className="text-lg font-semibold text-gray-900 hover:text-blue-600"
                          >
                            {job.title}
                          </Link>
                        </div>

                        <div className="flex flex-wrap items-center gap-4 text-sm text-gray-500">
                          <span className="flex items-center gap-1">
                            <MapPin className="h-4 w-4" />
                            {job.city}, {job.province}
                          </span>
                          {job.publishedAt && (
                            <span className="flex items-center gap-1">
                              <Calendar className="h-4 w-4" />
                              {formatDate(job.publishedAt)}
                            </span>
                          )}
                          {(job.budgetMin || job.budgetMax) && (
                            <span className="flex items-center gap-1">
                              <DollarSign className="h-4 w-4" />
                              Budget:{' '}
                              {job.budgetMin && job.budgetMax && job.budgetMin !== job.budgetMax
                                ? `R ${job.budgetMin.toLocaleString()} - R ${job.budgetMax.toLocaleString()}`
                                : `R ${(job.budgetMin || job.budgetMax || 0).toLocaleString()}`}
                            </span>
                          )}
                        </div>
                      </div>

                      <div className="flex shrink-0 flex-col items-end gap-3">
                        {isClient && job.quoteCount > 0 && (
                          <div className="text-right">
                            <p className="text-2xl font-bold text-gray-900">{job.quoteCount}</p>
                            <p className="text-sm text-gray-500">
                              {job.quoteCount === 1 ? 'quote' : 'quotes'} received
                            </p>
                          </div>
                        )}
                        <Link href={`/app/jobs/${job.id}`}>
                          <Button variant={isTradie ? 'default' : 'outline'}>
                            {isTradie ? 'View & Quote' : 'View Details'}
                            <ArrowRight className="ml-2 h-4 w-4" />
                          </Button>
                        </Link>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              ))}
            </div>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}
