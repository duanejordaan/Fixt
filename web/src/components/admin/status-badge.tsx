'use client';

import { Badge } from '@/components/ui/badge';

const statusColors: Record<string, string> = {
  // Verification
  NotSubmitted: 'bg-gray-100 text-gray-800',
  Pending: 'bg-yellow-100 text-yellow-800',
  Verified: 'bg-green-100 text-green-800',
  Rejected: 'bg-red-100 text-red-800',
  Suspended: 'bg-orange-100 text-orange-800',

  // Job
  Draft: 'bg-gray-100 text-gray-800',
  Open: 'bg-blue-100 text-blue-800',
  Accepted: 'bg-indigo-100 text-indigo-800',
  InProgress: 'bg-purple-100 text-purple-800',
  Completed: 'bg-green-100 text-green-800',
  Cancelled: 'bg-red-100 text-red-800',
  Disputed: 'bg-orange-100 text-orange-800',

  // Withdrawal
  AwaitingApproval: 'bg-yellow-100 text-yellow-800',
  Processing: 'bg-blue-100 text-blue-800',
  Failed: 'bg-red-100 text-red-800',

  // Dispute
  UnderReview: 'bg-blue-100 text-blue-800',
  AwaitingResponse: 'bg-yellow-100 text-yellow-800',
  Resolved: 'bg-green-100 text-green-800',
  Escalated: 'bg-red-100 text-red-800',
  Closed: 'bg-gray-100 text-gray-800',

  // Fraud severity
  Critical: 'bg-red-100 text-red-800',
  High: 'bg-orange-100 text-orange-800',
  Medium: 'bg-yellow-100 text-yellow-800',
  Low: 'bg-blue-100 text-blue-800',

  // Boolean-ish
  Active: 'bg-green-100 text-green-800',
  Inactive: 'bg-red-100 text-red-800',
  Frozen: 'bg-blue-100 text-blue-800',
  Visible: 'bg-green-100 text-green-800',
  Hidden: 'bg-gray-100 text-gray-800',
};

interface StatusBadgeProps {
  status: string;
  className?: string;
}

export function StatusBadge({ status, className = '' }: StatusBadgeProps) {
  const color = statusColors[status] || 'bg-gray-100 text-gray-800';
  // Insert spaces before uppercase letters for display
  const label = status.replace(/([A-Z])/g, ' $1').trim();
  return (
    <Badge variant="outline" className={`${color} border-0 ${className}`}>
      {label}
    </Badge>
  );
}
