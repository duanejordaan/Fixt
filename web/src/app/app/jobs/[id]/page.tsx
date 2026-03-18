'use client';

import { useEffect, useState, useCallback } from 'react';
import { useParams, useRouter } from 'next/navigation';
import Link from 'next/link';
import { toast } from 'sonner';
import { useAuth, useUserRole } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/components/ui/dialog';
import {
  ArrowLeft,
  MapPin,
  Calendar,
  DollarSign,
  User,
  Star,
  Clock,
  Shield,
  CheckCircle,
  XCircle,
  Loader2,
  Send,
  Banknote,
  AlertCircle,
  MessageSquare,
  ThumbsUp,
  PlayCircle,
  FileCheck,
  RotateCcw,
  CircleDot,
  CircleCheck,
  Timer,
} from 'lucide-react';
import { StarRating } from '@/components/ui/star-rating';
import type {
  Job,
  QuoteSummary,
  Quote,
  EscrowAccount,
  EscrowTransaction,
  JobStatus,
  Review,
  MilestoneDetail,
  MilestoneProgress,
} from '@/types';
import { QuoteStatus, MilestoneStatus } from '@/types';

// ── Helpers ─────────────────────────────────────────────────────

const statusColors: Record<string, string> = {
  Draft: 'bg-gray-100 text-gray-700',
  Open: 'bg-blue-100 text-blue-700',
  QuotesReceived: 'bg-yellow-100 text-yellow-700',
  Accepted: 'bg-purple-100 text-purple-700',
  EscrowFunded: 'bg-indigo-100 text-indigo-700',
  InProgress: 'bg-orange-100 text-orange-700',
  PendingCompletion: 'bg-emerald-100 text-emerald-700',
  Completed: 'bg-green-100 text-green-700',
  Cancelled: 'bg-red-100 text-red-700',
  Disputed: 'bg-red-100 text-red-700',
};

const milestoneStatusConfig: Record<
  string,
  { color: string; bgColor: string; icon: React.ElementType; label: string }
> = {
  Pending: { color: 'text-gray-500', bgColor: 'bg-gray-100', icon: CircleDot, label: 'Pending' },
  InProgress: { color: 'text-blue-600', bgColor: 'bg-blue-100', icon: PlayCircle, label: 'In Progress' },
  SubmittedForReview: { color: 'text-amber-600', bgColor: 'bg-amber-100', icon: FileCheck, label: 'Awaiting Review' },
  Approved: { color: 'text-green-600', bgColor: 'bg-green-100', icon: CheckCircle, label: 'Approved' },
  Rejected: { color: 'text-red-600', bgColor: 'bg-red-100', icon: XCircle, label: 'Rejected' },
  Released: { color: 'text-emerald-600', bgColor: 'bg-emerald-100', icon: CircleCheck, label: 'Released' },
  Disputed: { color: 'text-red-600', bgColor: 'bg-red-100', icon: AlertCircle, label: 'Disputed' },
};

const formatDate = (dateString: string) =>
  new Date(dateString).toLocaleDateString('en-ZA', {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
  });

const formatCurrency = (amount: number) => `R ${amount.toLocaleString()}`;

function generateIdempotencyKey() {
  return `${Date.now()}-${Math.random().toString(36).slice(2, 11)}`;
}

// ── Main Page ───────────────────────────────────────────────────

export default function JobDetailPage() {
  const params = useParams();
  const router = useRouter();
  const { user } = useAuth();
  const { isClient, isTradie } = useUserRole();
  const jobId = params.id as string;

  const [job, setJob] = useState<Job | null>(null);
  const [quotes, setQuotes] = useState<QuoteSummary[]>([]);
  const [escrow, setEscrow] = useState<EscrowAccount | null>(null);
  const [escrowTransactions, setEscrowTransactions] = useState<EscrowTransaction[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState<string | null>(null);

  // Quote form state (tradie)
  const [showQuoteDialog, setShowQuoteDialog] = useState(false);
  const [quoteAmount, setQuoteAmount] = useState('');
  const [quoteDescription, setQuoteDescription] = useState('');
  const [quoteEstDuration, setQuoteEstDuration] = useState('');

  // Escrow release dialog
  const [showReleaseDialog, setShowReleaseDialog] = useState(false);

  // Milestone state
  const [milestones, setMilestones] = useState<MilestoneDetail[]>([]);
  const [milestoneProgress, setMilestoneProgress] = useState<MilestoneProgress | null>(null);
  const [showSubmitMilestoneDialog, setShowSubmitMilestoneDialog] = useState<string | null>(null);
  const [submitNotes, setSubmitNotes] = useState('');
  const [showRejectMilestoneDialog, setShowRejectMilestoneDialog] = useState<string | null>(null);
  const [rejectReason, setRejectReason] = useState('');

  // Review state
  const [review, setReview] = useState<Review | null>(null);
  const [showReviewDialog, setShowReviewDialog] = useState(false);
  const [reviewRating, setReviewRating] = useState(0);
  const [reviewQuality, setReviewQuality] = useState(0);
  const [reviewCommunication, setReviewCommunication] = useState(0);
  const [reviewTimeliness, setReviewTimeliness] = useState(0);
  const [reviewValue, setReviewValue] = useState(0);
  const [reviewComment, setReviewComment] = useState('');
  const [reviewWouldRecommend, setReviewWouldRecommend] = useState<boolean | null>(null);

  // Tradie response state
  const [showRespondForm, setShowRespondForm] = useState(false);
  const [tradieResponseText, setTradieResponseText] = useState('');

  const loadJob = useCallback(async () => {
    try {
      const jobData = await api.getJob(jobId);
      setJob(jobData);
      return jobData;
    } catch {
      toast.error('Failed to load job details');
      return null;
    }
  }, [jobId]);

  const loadQuotes = useCallback(async () => {
    try {
      const quotesData = await api.getQuotesForJob(jobId);
      setQuotes(quotesData);
    } catch {
      // Quotes may not be available for all users
    }
  }, [jobId]);

  const loadEscrow = useCallback(async () => {
    try {
      const escrowData = await api.getEscrow(jobId);
      setEscrow(escrowData);
      const txns = await api.getEscrowTransactions(jobId);
      setEscrowTransactions(txns);
    } catch {
      // Escrow may not exist yet
    }
  }, [jobId]);

  const loadMilestones = useCallback(async () => {
    try {
      const [ms, progress] = await Promise.all([
        api.getMilestones(jobId),
        api.getMilestoneProgress(jobId),
      ]);
      setMilestones(ms);
      setMilestoneProgress(progress);
    } catch {
      // Milestones may not exist yet
    }
  }, [jobId]);

  const loadReview = useCallback(async () => {
    try {
      const reviewData = await api.getReviewForJob(jobId);
      setReview(reviewData);
    } catch {
      // Review may not exist yet
    }
  }, [jobId]);

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      const jobData = await loadJob();
      if (jobData) {
        await Promise.all([loadQuotes(), loadEscrow(), loadMilestones(), loadReview()]);
      }
      setLoading(false);
    };
    load();
  }, [loadJob, loadQuotes, loadEscrow, loadMilestones, loadReview]);

  // ── Actions ─────────────────────────────────────────────────

  const handlePublish = async () => {
    setActionLoading('publish');
    try {
      const updated = await api.publishJob(jobId);
      setJob(updated);
      toast.success('Job published! Tradies will start seeing it.');
    } catch {
      toast.error('Failed to publish job');
    } finally {
      setActionLoading(null);
    }
  };

  const handleCancel = async () => {
    setActionLoading('cancel');
    try {
      const updated = await api.cancelJob(jobId);
      setJob(updated);
      toast.success('Job cancelled');
    } catch {
      toast.error('Failed to cancel job');
    } finally {
      setActionLoading(null);
    }
  };

  const handleAcceptQuote = async (quoteId: string) => {
    setActionLoading(`accept-${quoteId}`);
    try {
      await api.acceptQuote(quoteId);
      toast.success('Quote accepted! Escrow account has been created.');
      // Reload everything
      await Promise.all([loadJob(), loadQuotes(), loadEscrow()]);
    } catch {
      toast.error('Failed to accept quote');
    } finally {
      setActionLoading(null);
    }
  };

  const handleRejectQuote = async (quoteId: string) => {
    setActionLoading(`reject-${quoteId}`);
    try {
      await api.rejectQuote(quoteId);
      toast.success('Quote rejected');
      await loadQuotes();
    } catch {
      toast.error('Failed to reject quote');
    } finally {
      setActionLoading(null);
    }
  };

  const handleSubmitQuote = async () => {
    if (!quoteAmount || !quoteDescription) return;
    setActionLoading('submit-quote');
    try {
      await api.createQuote(jobId, {
        amount: Number(quoteAmount),
        description: quoteDescription,
        estimatedDuration: quoteEstDuration || undefined,
      });
      toast.success('Quote submitted successfully!');
      setShowQuoteDialog(false);
      setQuoteAmount('');
      setQuoteDescription('');
      setQuoteEstDuration('');
      await loadQuotes();
    } catch {
      toast.error('Failed to submit quote');
    } finally {
      setActionLoading(null);
    }
  };

  const handleFundEscrow = async () => {
    setActionLoading('fund');
    try {
      const result = await api.fundEscrow(jobId, {
        idempotencyKey: generateIdempotencyKey(),
      });
      if (result.redirectUrl) {
        // In production this would redirect to payment provider
        toast.success('Redirecting to payment provider...');
        window.open(result.redirectUrl, '_blank');
      } else {
        toast.success('Escrow funding initiated');
      }
      await loadEscrow();
    } catch {
      toast.error('Failed to fund escrow');
    } finally {
      setActionLoading(null);
    }
  };

  const handleReleaseEscrow = async () => {
    setActionLoading('release');
    try {
      const result = await api.releaseEscrow(jobId, {
        idempotencyKey: generateIdempotencyKey(),
      });
      toast.success(`R ${result.amountReleased.toLocaleString()} released to tradie wallet`);
      setShowReleaseDialog(false);
      await Promise.all([loadJob(), loadEscrow()]);
    } catch {
      toast.error('Failed to release escrow');
    } finally {
      setActionLoading(null);
    }
  };

  // ── Milestone Actions ──────────────────────────────────────

  const handleStartMilestone = async (milestoneId: string) => {
    setActionLoading(`start-ms-${milestoneId}`);
    try {
      await api.startMilestone(milestoneId);
      toast.success('Milestone started!');
      await loadMilestones();
    } catch {
      toast.error('Failed to start milestone');
    } finally {
      setActionLoading(null);
    }
  };

  const handleSubmitMilestone = async (milestoneId: string) => {
    if (!submitNotes.trim()) return;
    setActionLoading(`submit-ms-${milestoneId}`);
    try {
      await api.submitMilestone(milestoneId, {
        completionNotes: submitNotes.trim(),
      });
      toast.success('Milestone submitted for review!');
      setShowSubmitMilestoneDialog(null);
      setSubmitNotes('');
      await loadMilestones();
    } catch {
      toast.error('Failed to submit milestone');
    } finally {
      setActionLoading(null);
    }
  };

  const handleApproveMilestone = async (milestoneId: string) => {
    setActionLoading(`approve-ms-${milestoneId}`);
    try {
      await api.approveMilestone(milestoneId, {
        idempotencyKey: generateIdempotencyKey(),
      });
      toast.success('Milestone approved! Funds released to tradie wallet.');
      await Promise.all([loadMilestones(), loadEscrow(), loadJob()]);
    } catch {
      toast.error('Failed to approve milestone');
    } finally {
      setActionLoading(null);
    }
  };

  const handleRejectMilestone = async (milestoneId: string) => {
    if (!rejectReason.trim()) return;
    setActionLoading(`reject-ms-${milestoneId}`);
    try {
      await api.rejectMilestone(milestoneId, {
        reason: rejectReason.trim(),
      });
      toast.success('Milestone rejected. Tradie can rework and re-submit.');
      setShowRejectMilestoneDialog(null);
      setRejectReason('');
      await loadMilestones();
    } catch {
      toast.error('Failed to reject milestone');
    } finally {
      setActionLoading(null);
    }
  };

  const handleSubmitReview = async () => {
    if (reviewRating === 0) return;
    setActionLoading('submit-review');
    try {
      const newReview = await api.createReview(jobId, {
        rating: reviewRating,
        qualityRating: reviewQuality || undefined,
        communicationRating: reviewCommunication || undefined,
        timelinessRating: reviewTimeliness || undefined,
        valueRating: reviewValue || undefined,
        comment: reviewComment || undefined,
        wouldRecommend: reviewWouldRecommend ?? undefined,
      });
      setReview(newReview);
      setShowReviewDialog(false);
      toast.success('Review submitted successfully!');
    } catch {
      toast.error('Failed to submit review');
    } finally {
      setActionLoading(null);
    }
  };

  const handleRespondToReview = async () => {
    if (!tradieResponseText.trim() || !review) return;
    setActionLoading('respond-review');
    try {
      const updated = await api.respondToReview(review.id, {
        response: tradieResponseText.trim(),
      });
      setReview(updated);
      setShowRespondForm(false);
      setTradieResponseText('');
      toast.success('Response submitted successfully!');
    } catch {
      toast.error('Failed to submit response');
    } finally {
      setActionLoading(null);
    }
  };

  // ── Loading / Not Found ─────────────────────────────────────

  if (loading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
      </div>
    );
  }

  if (!job) {
    return (
      <div className="flex flex-col items-center justify-center py-16">
        <h2 className="text-xl font-semibold text-gray-900">Job not found</h2>
        <p className="mt-2 text-gray-500">This job may have been removed or does not exist.</p>
        <Link href="/app/jobs" className="mt-4">
          <Button>Back to Jobs</Button>
        </Link>
      </div>
    );
  }

  const isOwner = isClient; // Simplified — backend validates actual ownership
  const canPublish = isOwner && job.status === 'Draft';
  const canCancel = isOwner && (job.status === 'Draft' || job.status === 'Open');
  const canAcceptQuotes = isOwner && (job.status === 'Open' || job.status === 'QuotesReceived');
  const canFundEscrow = isOwner && job.status === 'Accepted' && escrow && !escrow.isFullyFunded;
  // Only show bulk release if there are NO milestones (legacy fallback)
  const hasMilestones = milestones.length > 0;
  const canReleaseEscrow =
    isOwner &&
    !hasMilestones &&
    escrow &&
    escrow.isFullyFunded &&
    escrow.heldAmount > 0 &&
    !escrow.isClosed;
  const canSubmitQuote =
    isTradie && (job.status === 'Open' || job.status === 'QuotesReceived');
  const showMilestones =
    hasMilestones &&
    (job.status === 'InProgress' ||
      job.status === 'PendingCompletion' ||
      job.status === 'Completed');
  const canReview = isOwner && (job.status === 'Completed' || job.status === 'PendingCompletion') && !review;
  const canRespondToReview = isTradie && review && !review.tradieResponse;

  return (
    <div className="mx-auto max-w-4xl space-y-6">
      {/* Header */}
      <div className="flex items-start gap-4">
        <Link href="/app/jobs">
          <Button variant="ghost" size="icon" className="mt-1 shrink-0">
            <ArrowLeft className="h-5 w-5" />
          </Button>
        </Link>
        <div className="min-w-0 flex-1">
          <div className="flex flex-wrap items-center gap-2">
            <Badge variant="secondary">{job.category}</Badge>
            <Badge className={statusColors[job.status] || 'bg-gray-100 text-gray-700'}>
              {job.status}
            </Badge>
          </div>
          <h1 className="mt-2 text-2xl font-bold text-gray-900">{job.title}</h1>
          <div className="mt-2 flex flex-wrap items-center gap-4 text-sm text-gray-500">
            <span className="flex items-center gap-1">
              <MapPin className="h-4 w-4" />
              {job.city}, {job.province}
            </span>
            <span className="flex items-center gap-1">
              <Calendar className="h-4 w-4" />
              Posted {formatDate(job.createdAt)}
            </span>
            {(job.budgetMin || job.budgetMax) && (
              <span className="flex items-center gap-1">
                <DollarSign className="h-4 w-4" />
                Budget:{' '}
                {job.budgetMin && job.budgetMax && job.budgetMin !== job.budgetMax
                  ? `${formatCurrency(job.budgetMin)} - ${formatCurrency(job.budgetMax)}`
                  : formatCurrency(job.budgetMin || job.budgetMax || 0)}
              </span>
            )}
          </div>
        </div>
      </div>

      {/* Action Buttons */}
      <div className="flex flex-wrap gap-3">
        {canPublish && (
          <Button onClick={handlePublish} disabled={actionLoading === 'publish'}>
            {actionLoading === 'publish' && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Publish Job
          </Button>
        )}
        {canSubmitQuote && (
          <Dialog open={showQuoteDialog} onOpenChange={setShowQuoteDialog}>
            <DialogTrigger asChild>
              <Button>
                <Send className="mr-2 h-4 w-4" />
                Submit Quote
              </Button>
            </DialogTrigger>
            <DialogContent className="max-w-lg">
              <DialogHeader>
                <DialogTitle>Submit a Quote</DialogTitle>
                <DialogDescription>
                  Provide your pricing and details for &quot;{job.title}&quot;
                </DialogDescription>
              </DialogHeader>
              <div className="space-y-4 py-2">
                <div className="space-y-2">
                  <Label htmlFor="q-amount">Quote Amount (ZAR) *</Label>
                  <div className="relative">
                    <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500">R</span>
                    <Input
                      id="q-amount"
                      type="number"
                      min={1}
                      placeholder="e.g. 15000"
                      value={quoteAmount}
                      onChange={(e) => setQuoteAmount(e.target.value)}
                      className="pl-8"
                    />
                  </div>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="q-desc">Description *</Label>
                  <textarea
                    id="q-desc"
                    rows={4}
                    placeholder="Describe your approach, materials, and what's included..."
                    value={quoteDescription}
                    onChange={(e) => setQuoteDescription(e.target.value)}
                    className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="q-duration">Estimated Duration</Label>
                  <Input
                    id="q-duration"
                    placeholder="e.g. 2-3 weeks"
                    value={quoteEstDuration}
                    onChange={(e) => setQuoteEstDuration(e.target.value)}
                  />
                </div>
                <Button
                  className="w-full"
                  onClick={handleSubmitQuote}
                  disabled={
                    !quoteAmount || !quoteDescription || actionLoading === 'submit-quote'
                  }
                >
                  {actionLoading === 'submit-quote' ? (
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  ) : (
                    <Send className="mr-2 h-4 w-4" />
                  )}
                  Submit Quote
                </Button>
              </div>
            </DialogContent>
          </Dialog>
        )}
        {canFundEscrow && (
          <Button onClick={handleFundEscrow} disabled={actionLoading === 'fund'}>
            {actionLoading === 'fund' ? (
              <Loader2 className="mr-2 h-4 w-4 animate-spin" />
            ) : (
              <Shield className="mr-2 h-4 w-4" />
            )}
            Fund Escrow
          </Button>
        )}
        {canReleaseEscrow && (
          <Dialog open={showReleaseDialog} onOpenChange={setShowReleaseDialog}>
            <DialogTrigger asChild>
              <Button className="bg-green-600 hover:bg-green-700">
                <Banknote className="mr-2 h-4 w-4" />
                Release Payment
              </Button>
            </DialogTrigger>
            <DialogContent>
              <DialogHeader>
                <DialogTitle>Release Escrow Payment</DialogTitle>
                <DialogDescription>
                  This will release all held funds to the tradie&apos;s wallet.
                </DialogDescription>
              </DialogHeader>
              <div className="space-y-4 py-2">
                <div className="rounded-lg bg-green-50 p-4">
                  <p className="text-sm text-green-600">Amount to release</p>
                  <p className="text-2xl font-bold text-green-900">
                    {formatCurrency(escrow?.heldAmount || 0)}
                  </p>
                </div>
                <div className="rounded-lg border border-yellow-200 bg-yellow-50 p-3">
                  <div className="flex gap-2">
                    <AlertCircle className="h-5 w-5 shrink-0 text-yellow-600" />
                    <p className="text-sm text-yellow-800">
                      Only release payment when you are satisfied with the work. This action
                      cannot be undone.
                    </p>
                  </div>
                </div>
                <Button
                  className="w-full bg-green-600 hover:bg-green-700"
                  onClick={handleReleaseEscrow}
                  disabled={actionLoading === 'release'}
                >
                  {actionLoading === 'release' && (
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  )}
                  Confirm Release
                </Button>
              </div>
            </DialogContent>
          </Dialog>
        )}
        {canCancel && (
          <Button
            variant="outline"
            className="text-red-600 hover:bg-red-50"
            onClick={handleCancel}
            disabled={actionLoading === 'cancel'}
          >
            {actionLoading === 'cancel' && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Cancel Job
          </Button>
        )}
      </div>

      {/* Job Description */}
      <Card>
        <CardHeader>
          <CardTitle>Job Description</CardTitle>
        </CardHeader>
        <CardContent>
          <p className="whitespace-pre-wrap text-gray-700">{job.description}</p>
          <div className="mt-4 grid gap-3 text-sm sm:grid-cols-2">
            <div>
              <span className="text-gray-500">Full Address:</span>
              <p className="font-medium text-gray-900">
                {job.address}, {job.city}, {job.province} {job.postalCode}
              </p>
            </div>
            <div>
              <span className="text-gray-500">Posted by:</span>
              <p className="font-medium text-gray-900">{job.clientName}</p>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Escrow Section */}
      {escrow && (
        <Card
          className={
            escrow.isFullyFunded
              ? 'border-green-200 bg-green-50'
              : 'border-blue-200 bg-blue-50'
          }
        >
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Shield className="h-5 w-5" />
              Escrow Account
            </CardTitle>
            <CardDescription>
              {escrow.isFullyFunded
                ? 'Escrow is fully funded. Funds are held securely.'
                : 'Escrow created. Awaiting funding from client.'}
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              <div>
                <p className="text-sm text-gray-500">Total Amount</p>
                <p className="text-lg font-bold">{formatCurrency(escrow.totalAmount)}</p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Funded</p>
                <p className="text-lg font-bold text-blue-700">
                  {formatCurrency(escrow.fundedAmount)}
                </p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Held</p>
                <p className="text-lg font-bold text-yellow-700">
                  {formatCurrency(escrow.heldAmount)}
                </p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Released</p>
                <p className="text-lg font-bold text-green-700">
                  {formatCurrency(escrow.releasedAmount)}
                </p>
              </div>
            </div>

            {/* Escrow Transaction History */}
            {escrowTransactions.length > 0 && (
              <div className="mt-6">
                <h4 className="mb-3 text-sm font-medium text-gray-700">Transaction History</h4>
                <div className="space-y-2">
                  {escrowTransactions.map((tx) => (
                    <div
                      key={tx.id}
                      className="flex items-center justify-between rounded-lg bg-white p-3"
                    >
                      <div className="min-w-0 flex-1">
                        <p className="text-sm font-medium text-gray-900">{tx.description}</p>
                        <p className="text-xs text-gray-500">{formatDate(tx.createdAt)}</p>
                      </div>
                      <span
                        className={`font-semibold ${
                          tx.type === 'EscrowFunding'
                            ? 'text-green-600'
                            : tx.type === 'EscrowRefund'
                            ? 'text-red-600'
                            : 'text-blue-600'
                        }`}
                      >
                        {tx.type === 'EscrowRefund' ? '-' : '+'}
                        {formatCurrency(Math.abs(tx.amount))}
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            )}
          </CardContent>
        </Card>
      )}

      {/* Milestones Section */}
      {showMilestones && milestoneProgress && (
        <Card className="border-indigo-200">
          <CardHeader>
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <CardTitle className="flex items-center gap-2">
                  <Timer className="h-5 w-5 text-indigo-600" />
                  Milestones
                </CardTitle>
                <CardDescription>
                  {milestoneProgress.allCompleted
                    ? 'All milestones completed! Job is ready for final review.'
                    : `${milestoneProgress.releasedCount + milestoneProgress.approvedCount} of ${milestoneProgress.totalMilestones} milestones completed`}
                </CardDescription>
              </div>
              {/* Progress summary chips */}
              <div className="flex flex-wrap gap-2">
                <Badge className="bg-emerald-100 text-emerald-700">
                  {formatCurrency(milestoneProgress.releasedAmount)} released
                </Badge>
                <Badge className="bg-gray-100 text-gray-700">
                  {formatCurrency(milestoneProgress.pendingAmount)} remaining
                </Badge>
              </div>
            </div>
            {/* Progress bar */}
            <div className="mt-3">
              <div className="h-2.5 w-full overflow-hidden rounded-full bg-gray-200">
                <div
                  className="h-full rounded-full bg-gradient-to-r from-indigo-500 to-emerald-500 transition-all duration-500"
                  style={{
                    width: `${
                      milestoneProgress.totalAmount > 0
                        ? (milestoneProgress.releasedAmount / milestoneProgress.totalAmount) * 100
                        : 0
                    }%`,
                  }}
                />
              </div>
            </div>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {milestones.map((ms, idx) => {
                const config = milestoneStatusConfig[ms.status] || milestoneStatusConfig.Pending;
                const StatusIcon = config.icon;
                const isFirstPending =
                  ms.status === MilestoneStatus.Pending &&
                  milestones
                    .filter((m) => m.order < ms.order)
                    .every(
                      (m) =>
                        m.status === MilestoneStatus.Approved ||
                        m.status === MilestoneStatus.Released
                    );
                const canStart = isTradie && ms.status === MilestoneStatus.Pending && (ms.order === 1 || isFirstPending);
                const canSubmit =
                  isTradie &&
                  (ms.status === MilestoneStatus.InProgress ||
                    ms.status === MilestoneStatus.Rejected);
                const canApprove =
                  isOwner && ms.status === MilestoneStatus.SubmittedForReview;
                const canReject =
                  isOwner && ms.status === MilestoneStatus.SubmittedForReview;

                return (
                  <div
                    key={ms.id}
                    className="relative rounded-lg border bg-white p-4 transition-shadow hover:shadow-sm"
                  >
                    {/* Timeline connector */}
                    {idx < milestones.length - 1 && (
                      <div className="absolute left-7 top-14 h-[calc(100%-2rem)] w-0.5 bg-gray-200" />
                    )}

                    <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                      {/* Left: Icon + Info */}
                      <div className="flex min-w-0 flex-1 items-start gap-3">
                        <div
                          className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-full ${config.bgColor}`}
                        >
                          <StatusIcon className={`h-5 w-5 ${config.color}`} />
                        </div>
                        <div className="min-w-0 flex-1">
                          <div className="flex flex-wrap items-center gap-2">
                            <span className="text-xs font-medium text-gray-400">
                              #{ms.order}
                            </span>
                            <h4 className="font-semibold text-gray-900">
                              {ms.title}
                            </h4>
                            <Badge className={`${config.bgColor} ${config.color}`}>
                              {config.label}
                            </Badge>
                          </div>
                          {ms.description && (
                            <p className="mt-1 text-sm text-gray-600">
                              {ms.description}
                            </p>
                          )}
                          {/* Dates row */}
                          <div className="mt-2 flex flex-wrap gap-3 text-xs text-gray-500">
                            {ms.dueDate && (
                              <span className="flex items-center gap-1">
                                <Calendar className="h-3 w-3" />
                                Due {formatDate(ms.dueDate)}
                              </span>
                            )}
                            {ms.startedAt && (
                              <span>Started {formatDate(ms.startedAt)}</span>
                            )}
                            {ms.submittedAt && (
                              <span>Submitted {formatDate(ms.submittedAt)}</span>
                            )}
                            {ms.releasedAt && (
                              <span className="text-emerald-600">
                                Released {formatDate(ms.releasedAt)}
                              </span>
                            )}
                          </div>
                          {/* Auto-approval countdown */}
                          {ms.status === MilestoneStatus.SubmittedForReview &&
                            ms.autoApprovalDeadline && (
                              <div className="mt-2 flex items-center gap-1.5 rounded-md bg-amber-50 px-2 py-1 text-xs text-amber-700">
                                <Timer className="h-3 w-3" />
                                Auto-approves on{' '}
                                {formatDate(ms.autoApprovalDeadline)}
                              </div>
                            )}
                          {/* Completion notes */}
                          {ms.completionNotes &&
                            (ms.status === MilestoneStatus.SubmittedForReview ||
                              ms.status === MilestoneStatus.Approved ||
                              ms.status === MilestoneStatus.Released) && (
                              <div className="mt-2 rounded-md bg-blue-50 p-2 text-sm text-blue-800">
                                <span className="font-medium">Tradie Notes:</span>{' '}
                                {ms.completionNotes}
                              </div>
                            )}
                          {/* Rejection reason */}
                          {ms.rejectionReason &&
                            ms.status === MilestoneStatus.Rejected && (
                              <div className="mt-2 rounded-md bg-red-50 p-2 text-sm text-red-800">
                                <span className="font-medium">
                                  Rejection Reason:
                                </span>{' '}
                                {ms.rejectionReason}
                              </div>
                            )}
                          {ms.isAutoApproved && (
                            <div className="mt-2 text-xs text-gray-500 italic">
                              Auto-approved after 7-day deadline
                            </div>
                          )}
                        </div>
                      </div>

                      {/* Right: Amount + Actions */}
                      <div className="flex flex-col items-end gap-2 sm:ml-4">
                        <p className="text-lg font-bold text-gray-900">
                          {formatCurrency(ms.amount)}
                        </p>

                        {/* Tradie: Start milestone */}
                        {canStart && (
                          <Button
                            size="sm"
                            onClick={() => handleStartMilestone(ms.id)}
                            disabled={
                              actionLoading === `start-ms-${ms.id}`
                            }
                          >
                            {actionLoading === `start-ms-${ms.id}` ? (
                              <Loader2 className="mr-1 h-3 w-3 animate-spin" />
                            ) : (
                              <PlayCircle className="mr-1 h-3 w-3" />
                            )}
                            Start
                          </Button>
                        )}

                        {/* Tradie: Submit for review */}
                        {canSubmit && (
                          <Dialog
                            open={showSubmitMilestoneDialog === ms.id}
                            onOpenChange={(open) => {
                              setShowSubmitMilestoneDialog(
                                open ? ms.id : null
                              );
                              if (!open) setSubmitNotes('');
                            }}
                          >
                            <DialogTrigger asChild>
                              <Button size="sm" className="bg-amber-600 hover:bg-amber-700">
                                {ms.status === MilestoneStatus.Rejected ? (
                                  <RotateCcw className="mr-1 h-3 w-3" />
                                ) : (
                                  <FileCheck className="mr-1 h-3 w-3" />
                                )}
                                {ms.status === MilestoneStatus.Rejected
                                  ? 'Re-submit'
                                  : 'Submit for Review'}
                              </Button>
                            </DialogTrigger>
                            <DialogContent className="max-w-lg">
                              <DialogHeader>
                                <DialogTitle>
                                  Submit Milestone for Review
                                </DialogTitle>
                                <DialogDescription>
                                  Describe the work completed for &quot;
                                  {ms.title}&quot;. The client will have 7 days
                                  to review.
                                </DialogDescription>
                              </DialogHeader>
                              <div className="space-y-4 py-2">
                                <div className="space-y-2">
                                  <Label htmlFor={`notes-${ms.id}`}>
                                    Completion Notes *
                                  </Label>
                                  <textarea
                                    id={`notes-${ms.id}`}
                                    rows={4}
                                    maxLength={2000}
                                    placeholder="Describe the work completed, any relevant details..."
                                    value={submitNotes}
                                    onChange={(e) =>
                                      setSubmitNotes(e.target.value)
                                    }
                                    className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                                  />
                                  <p className="text-xs text-gray-400">
                                    {submitNotes.length}/2000 characters
                                  </p>
                                </div>
                                <div className="rounded-lg border border-blue-200 bg-blue-50 p-3">
                                  <p className="text-sm text-blue-800">
                                    The client has 7 days to review. If no
                                    action is taken, this milestone is
                                    automatically approved and{' '}
                                    <strong>{formatCurrency(ms.amount)}</strong>{' '}
                                    will be released to your wallet.
                                  </p>
                                </div>
                                <Button
                                  className="w-full"
                                  onClick={() => handleSubmitMilestone(ms.id)}
                                  disabled={
                                    !submitNotes.trim() ||
                                    actionLoading ===
                                      `submit-ms-${ms.id}`
                                  }
                                >
                                  {actionLoading ===
                                  `submit-ms-${ms.id}` ? (
                                    <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                                  ) : (
                                    <FileCheck className="mr-2 h-4 w-4" />
                                  )}
                                  Submit for Review
                                </Button>
                              </div>
                            </DialogContent>
                          </Dialog>
                        )}

                        {/* Client: Approve / Reject */}
                        {(canApprove || canReject) && (
                          <div className="flex gap-2">
                            {canApprove && (
                              <Button
                                size="sm"
                                className="bg-green-600 hover:bg-green-700"
                                onClick={() =>
                                  handleApproveMilestone(ms.id)
                                }
                                disabled={
                                  actionLoading ===
                                  `approve-ms-${ms.id}`
                                }
                              >
                                {actionLoading ===
                                `approve-ms-${ms.id}` ? (
                                  <Loader2 className="mr-1 h-3 w-3 animate-spin" />
                                ) : (
                                  <CheckCircle className="mr-1 h-3 w-3" />
                                )}
                                Approve
                              </Button>
                            )}
                            {canReject && (
                              <Dialog
                                open={
                                  showRejectMilestoneDialog === ms.id
                                }
                                onOpenChange={(open) => {
                                  setShowRejectMilestoneDialog(
                                    open ? ms.id : null
                                  );
                                  if (!open) setRejectReason('');
                                }}
                              >
                                <DialogTrigger asChild>
                                  <Button
                                    size="sm"
                                    variant="outline"
                                    className="text-red-600"
                                  >
                                    <XCircle className="mr-1 h-3 w-3" />
                                    Reject
                                  </Button>
                                </DialogTrigger>
                                <DialogContent className="max-w-lg">
                                  <DialogHeader>
                                    <DialogTitle>
                                      Reject Milestone
                                    </DialogTitle>
                                    <DialogDescription>
                                      Explain why &quot;{ms.title}&quot; needs
                                      rework. The tradie can fix and
                                      re-submit.
                                    </DialogDescription>
                                  </DialogHeader>
                                  <div className="space-y-4 py-2">
                                    <div className="space-y-2">
                                      <Label
                                        htmlFor={`reject-${ms.id}`}
                                      >
                                        Reason *
                                      </Label>
                                      <textarea
                                        id={`reject-${ms.id}`}
                                        rows={3}
                                        maxLength={500}
                                        placeholder="Describe what needs to be fixed..."
                                        value={rejectReason}
                                        onChange={(e) =>
                                          setRejectReason(e.target.value)
                                        }
                                        className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                                      />
                                    </div>
                                    <Button
                                      className="w-full bg-red-600 hover:bg-red-700"
                                      onClick={() =>
                                        handleRejectMilestone(ms.id)
                                      }
                                      disabled={
                                        !rejectReason.trim() ||
                                        actionLoading ===
                                          `reject-ms-${ms.id}`
                                      }
                                    >
                                      {actionLoading ===
                                      `reject-ms-${ms.id}` ? (
                                        <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                                      ) : (
                                        <XCircle className="mr-2 h-4 w-4" />
                                      )}
                                      Reject Milestone
                                    </Button>
                                  </div>
                                </DialogContent>
                              </Dialog>
                            )}
                          </div>
                        )}
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          </CardContent>
        </Card>
      )}

      {/* Quotes Section */}
      <Card>
        <CardHeader>
          <CardTitle>
            Quotes ({quotes.length})
          </CardTitle>
          <CardDescription>
            {isClient
              ? 'Quotes received from tradies for this job'
              : 'Quotes submitted for this job'}
          </CardDescription>
        </CardHeader>
        <CardContent>
          {quotes.length === 0 ? (
            <div className="flex flex-col items-center py-8 text-center">
              <DollarSign className="h-12 w-12 text-gray-300" />
              <p className="mt-2 text-gray-500">
                {isClient
                  ? 'No quotes received yet. Tradies will start quoting once your job is published.'
                  : 'No quotes yet.'}
              </p>
            </div>
          ) : (
            <div className="space-y-4">
              {quotes.map((quote) => (
                <div
                  key={quote.id}
                  className="rounded-lg border p-4 transition-shadow hover:shadow-sm"
                >
                  <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                    <div className="min-w-0 flex-1 space-y-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <div className="flex items-center gap-2">
                          <User className="h-4 w-4 text-gray-400" />
                          <span className="font-semibold text-gray-900">
                            {quote.tradieBusinessName}
                          </span>
                        </div>
                        {quote.averageRating > 0 && (
                          <div className="flex items-center gap-1">
                            <Star className="h-4 w-4 fill-yellow-400 text-yellow-400" />
                            <span className="text-sm text-gray-600">
                              {quote.averageRating.toFixed(1)}
                            </span>
                          </div>
                        )}
                        <Badge
                          className={
                            quote.status === QuoteStatus.Pending
                              ? 'bg-yellow-100 text-yellow-700'
                              : quote.status === QuoteStatus.Accepted
                              ? 'bg-green-100 text-green-700'
                              : quote.status === QuoteStatus.Rejected
                              ? 'bg-red-100 text-red-700'
                              : 'bg-gray-100 text-gray-700'
                          }
                        >
                          {quote.status}
                        </Badge>
                      </div>
                      {quote.estimatedDuration && (
                        <div className="flex items-center gap-1 text-sm text-gray-500">
                          <Clock className="h-4 w-4" />
                          <span>Est. {quote.estimatedDuration}</span>
                        </div>
                      )}
                      <p className="text-xs text-gray-500">
                        Submitted {formatDate(quote.createdAt)}
                      </p>
                    </div>

                    <div className="flex flex-col items-end gap-2">
                      <p className="text-2xl font-bold text-gray-900">
                        {formatCurrency(quote.amount)}
                      </p>
                      {canAcceptQuotes && quote.status === 'Pending' && (
                        <div className="flex gap-2">
                          <Button
                            size="sm"
                            onClick={() => handleAcceptQuote(quote.id)}
                            disabled={actionLoading === `accept-${quote.id}`}
                          >
                            {actionLoading === `accept-${quote.id}` ? (
                              <Loader2 className="mr-1 h-3 w-3 animate-spin" />
                            ) : (
                              <CheckCircle className="mr-1 h-3 w-3" />
                            )}
                            Accept
                          </Button>
                          <Button
                            size="sm"
                            variant="outline"
                            className="text-red-600"
                            onClick={() => handleRejectQuote(quote.id)}
                            disabled={actionLoading === `reject-${quote.id}`}
                          >
                            {actionLoading === `reject-${quote.id}` ? (
                              <Loader2 className="mr-1 h-3 w-3 animate-spin" />
                            ) : (
                              <XCircle className="mr-1 h-3 w-3" />
                            )}
                            Reject
                          </Button>
                        </div>
                      )}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>

      {/* Review Section — for completed or pending-completion jobs */}
      {(job.status === 'Completed' || job.status === 'PendingCompletion') && (
        <Card className="border-yellow-200 bg-yellow-50/30">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Star className="h-5 w-5 text-yellow-500" />
              Review
            </CardTitle>
            <CardDescription>
              {review
                ? `Reviewed on ${formatDate(review.createdAt)}`
                : isOwner
                ? 'Share your experience with this tradie'
                : 'No review has been submitted yet'}
            </CardDescription>
          </CardHeader>
          <CardContent>
            {review ? (
              /* ── Display existing review ── */
              <div className="space-y-4">
                {/* Overall rating */}
                <div className="flex flex-wrap items-center gap-3">
                  <StarRating value={review.rating} readonly size={24} />
                  <span className="text-lg font-bold text-gray-900">
                    {review.rating}.0
                  </span>
                  {review.wouldRecommend && (
                    <Badge className="bg-green-100 text-green-700">
                      <ThumbsUp className="mr-1 h-3 w-3" />
                      Would Recommend
                    </Badge>
                  )}
                </div>

                {/* Sub-ratings */}
                {(review.qualityRating || review.communicationRating || review.timelinessRating || review.valueRating) && (
                  <div className="grid gap-3 sm:grid-cols-2">
                    {review.qualityRating && (
                      <div className="flex items-center justify-between rounded-md bg-white p-2 text-sm">
                        <span className="text-gray-600">Quality</span>
                        <div className="flex items-center gap-1.5">
                          <StarRating value={review.qualityRating} readonly size={14} />
                          <span className="font-medium text-gray-900">{review.qualityRating}</span>
                        </div>
                      </div>
                    )}
                    {review.communicationRating && (
                      <div className="flex items-center justify-between rounded-md bg-white p-2 text-sm">
                        <span className="text-gray-600">Communication</span>
                        <div className="flex items-center gap-1.5">
                          <StarRating value={review.communicationRating} readonly size={14} />
                          <span className="font-medium text-gray-900">{review.communicationRating}</span>
                        </div>
                      </div>
                    )}
                    {review.timelinessRating && (
                      <div className="flex items-center justify-between rounded-md bg-white p-2 text-sm">
                        <span className="text-gray-600">Timeliness</span>
                        <div className="flex items-center gap-1.5">
                          <StarRating value={review.timelinessRating} readonly size={14} />
                          <span className="font-medium text-gray-900">{review.timelinessRating}</span>
                        </div>
                      </div>
                    )}
                    {review.valueRating && (
                      <div className="flex items-center justify-between rounded-md bg-white p-2 text-sm">
                        <span className="text-gray-600">Value for Money</span>
                        <div className="flex items-center gap-1.5">
                          <StarRating value={review.valueRating} readonly size={14} />
                          <span className="font-medium text-gray-900">{review.valueRating}</span>
                        </div>
                      </div>
                    )}
                  </div>
                )}

                {/* Comment */}
                {review.comment && (
                  <div className="rounded-lg bg-white p-4">
                    <p className="text-sm leading-relaxed text-gray-700">
                      &quot;{review.comment}&quot;
                    </p>
                    <p className="mt-2 text-xs text-gray-500">
                      &mdash; {review.clientName}
                    </p>
                  </div>
                )}

                {/* Tradie response */}
                {review.tradieResponse && (
                  <div className="ml-4 rounded-lg border-l-4 border-blue-300 bg-blue-50 p-4">
                    <p className="mb-1 text-xs font-semibold text-blue-700">
                      Response from {review.tradieBusinessName}
                    </p>
                    <p className="text-sm leading-relaxed text-gray-700">
                      {review.tradieResponse}
                    </p>
                    {review.tradieRespondedAt && (
                      <p className="mt-2 text-xs text-gray-500">
                        Responded on {formatDate(review.tradieRespondedAt)}
                      </p>
                    )}
                  </div>
                )}

                {/* Tradie respond button */}
                {canRespondToReview && !showRespondForm && (
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setShowRespondForm(true)}
                  >
                    <MessageSquare className="mr-2 h-4 w-4" />
                    Respond to Review
                  </Button>
                )}

                {/* Tradie respond form */}
                {canRespondToReview && showRespondForm && (
                  <div className="space-y-3 rounded-lg border bg-white p-4">
                    <Label htmlFor="tradie-response">Your Response</Label>
                    <textarea
                      id="tradie-response"
                      rows={3}
                      maxLength={2000}
                      placeholder="Thank the client or address their feedback..."
                      value={tradieResponseText}
                      onChange={(e) => setTradieResponseText(e.target.value)}
                      className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                    />
                    <div className="flex gap-2">
                      <Button
                        size="sm"
                        onClick={handleRespondToReview}
                        disabled={!tradieResponseText.trim() || actionLoading === 'respond-review'}
                      >
                        {actionLoading === 'respond-review' && (
                          <Loader2 className="mr-2 h-3 w-3 animate-spin" />
                        )}
                        Submit Response
                      </Button>
                      <Button
                        size="sm"
                        variant="outline"
                        onClick={() => {
                          setShowRespondForm(false);
                          setTradieResponseText('');
                        }}
                      >
                        Cancel
                      </Button>
                    </div>
                  </div>
                )}
              </div>
            ) : canReview ? (
              /* ── Leave a review prompt ── */
              <div className="flex flex-col items-center py-4 text-center">
                <Star className="h-12 w-12 text-yellow-300" />
                <p className="mt-2 text-gray-600">
                  How was your experience? Leave a review for this tradie.
                </p>
                <Dialog open={showReviewDialog} onOpenChange={setShowReviewDialog}>
                  <DialogTrigger asChild>
                    <Button className="mt-4">
                      <Star className="mr-2 h-4 w-4" />
                      Leave a Review
                    </Button>
                  </DialogTrigger>
                  <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-lg">
                    <DialogHeader>
                      <DialogTitle>Review this Job</DialogTitle>
                      <DialogDescription>
                        Rate your experience with the tradie for &quot;{job.title}&quot;
                      </DialogDescription>
                    </DialogHeader>
                    <div className="space-y-5 py-2">
                      {/* Overall rating */}
                      <div className="space-y-2">
                        <Label>Overall Rating *</Label>
                        <div className="flex items-center gap-3">
                          <StarRating
                            value={reviewRating}
                            onChange={setReviewRating}
                            size={32}
                            label="Overall rating"
                          />
                          {reviewRating > 0 && (
                            <span className="text-lg font-bold text-gray-900">
                              {reviewRating}/5
                            </span>
                          )}
                        </div>
                      </div>

                      {/* Sub-ratings (optional) */}
                      <div className="space-y-3">
                        <Label className="text-xs uppercase tracking-wider text-gray-500">
                          Detailed Ratings (optional)
                        </Label>
                        <div className="grid gap-3 sm:grid-cols-2">
                          <div className="space-y-1">
                            <span className="text-sm text-gray-600">Quality of Work</span>
                            <StarRating
                              value={reviewQuality}
                              onChange={setReviewQuality}
                              size={20}
                              label="Quality rating"
                            />
                          </div>
                          <div className="space-y-1">
                            <span className="text-sm text-gray-600">Communication</span>
                            <StarRating
                              value={reviewCommunication}
                              onChange={setReviewCommunication}
                              size={20}
                              label="Communication rating"
                            />
                          </div>
                          <div className="space-y-1">
                            <span className="text-sm text-gray-600">Timeliness</span>
                            <StarRating
                              value={reviewTimeliness}
                              onChange={setReviewTimeliness}
                              size={20}
                              label="Timeliness rating"
                            />
                          </div>
                          <div className="space-y-1">
                            <span className="text-sm text-gray-600">Value for Money</span>
                            <StarRating
                              value={reviewValue}
                              onChange={setReviewValue}
                              size={20}
                              label="Value rating"
                            />
                          </div>
                        </div>
                      </div>

                      {/* Comment */}
                      <div className="space-y-2">
                        <Label htmlFor="review-comment">Comment (optional)</Label>
                        <textarea
                          id="review-comment"
                          rows={4}
                          maxLength={2000}
                          placeholder="Share details about your experience..."
                          value={reviewComment}
                          onChange={(e) => setReviewComment(e.target.value)}
                          className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                        />
                        <p className="text-xs text-gray-400">
                          {reviewComment.length}/2000 characters
                        </p>
                      </div>

                      {/* Would recommend */}
                      <div className="space-y-2">
                        <Label>Would you recommend this tradie?</Label>
                        <div className="flex gap-3">
                          <Button
                            type="button"
                            size="sm"
                            variant={reviewWouldRecommend === true ? 'default' : 'outline'}
                            onClick={() => setReviewWouldRecommend(true)}
                          >
                            <ThumbsUp className="mr-1.5 h-4 w-4" />
                            Yes
                          </Button>
                          <Button
                            type="button"
                            size="sm"
                            variant={reviewWouldRecommend === false ? 'default' : 'outline'}
                            onClick={() => setReviewWouldRecommend(false)}
                          >
                            <XCircle className="mr-1.5 h-4 w-4" />
                            No
                          </Button>
                        </div>
                      </div>

                      {/* Submit */}
                      <Button
                        className="w-full"
                        onClick={handleSubmitReview}
                        disabled={reviewRating === 0 || actionLoading === 'submit-review'}
                      >
                        {actionLoading === 'submit-review' ? (
                          <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        ) : (
                          <Star className="mr-2 h-4 w-4" />
                        )}
                        Submit Review
                      </Button>
                    </div>
                  </DialogContent>
                </Dialog>
              </div>
            ) : (
              /* ── No review yet (non-owner or tradie view) ── */
              <div className="flex flex-col items-center py-4 text-center">
                <Star className="h-12 w-12 text-gray-300" />
                <p className="mt-2 text-gray-500">
                  No review has been submitted for this job yet.
                </p>
              </div>
            )}
          </CardContent>
        </Card>
      )}
    </div>
  );
}
