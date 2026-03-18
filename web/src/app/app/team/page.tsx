'use client';

import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/components/ui/dialog';
import {
  Users,
  UserPlus,
  Mail,
  Phone,
  Briefcase,
  Clock,
  CheckCircle,
  AlertCircle,
  Search,
  MoreVertical,
  Loader2,
} from 'lucide-react';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu';
import { toast } from 'sonner';

// Placeholder type for subcontractor display — will be replaced when API endpoints are added
interface SubcontractorDisplayItem {
  id: string;
  name: string;
  email: string;
  phone?: string;
  skills: string[];
  hourlyRate?: number;
  status: 'Active' | 'Invited' | 'Inactive';
  jobsCompleted: number;
  totalPaid: number;
}

export default function TeamPage() {
  const [searchQuery, setSearchQuery] = useState('');
  const [isInviteOpen, setIsInviteOpen] = useState(false);
  const [inviteEmail, setInviteEmail] = useState('');
  const [inviteName, setInviteName] = useState('');
  const [invitePhone, setInvitePhone] = useState('');
  const [inviting, setInviting] = useState(false);

  // For now, subcontractor data will be empty — no backend endpoints exist yet
  const [subcontractors] = useState<SubcontractorDisplayItem[]>([]);

  const filteredSubcontractors = subcontractors.filter(
    (sub) =>
      !searchQuery ||
      sub.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      sub.email.toLowerCase().includes(searchQuery.toLowerCase()) ||
      sub.skills.some((s) => s.toLowerCase().includes(searchQuery.toLowerCase()))
  );

  const handleInvite = async () => {
    if (!inviteEmail.trim() || !inviteName.trim()) {
      toast.error('Name and email are required');
      return;
    }

    setInviting(true);
    try {
      // TODO: Wire to backend API when subcontractor endpoints are implemented
      // await api.inviteSubcontractor({ name: inviteName, email: inviteEmail, phone: invitePhone });
      toast.info('Subcontractor invitations will be available in a future update');
      setIsInviteOpen(false);
      setInviteEmail('');
      setInviteName('');
      setInvitePhone('');
    } finally {
      setInviting(false);
    }
  };

  const statusBadge: Record<string, string> = {
    Active: 'bg-green-100 text-green-700',
    Invited: 'bg-yellow-100 text-yellow-700',
    Inactive: 'bg-gray-100 text-gray-700',
  };

  const activeCount = subcontractors.filter((s) => s.status === 'Active').length;
  const invitedCount = subcontractors.filter((s) => s.status === 'Invited').length;

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">My Team</h2>
          <p className="text-gray-600">Manage your subcontractors and team members</p>
        </div>
        <Dialog open={isInviteOpen} onOpenChange={setIsInviteOpen}>
          <DialogTrigger asChild>
            <Button>
              <UserPlus className="mr-2 h-4 w-4" />
              Invite Subcontractor
            </Button>
          </DialogTrigger>
          <DialogContent>
            <DialogHeader>
              <DialogTitle>Invite a Subcontractor</DialogTitle>
              <DialogDescription>
                Send an invitation to a subcontractor to join your team. They&apos;ll create an
                account and be linked to your profile.
              </DialogDescription>
            </DialogHeader>
            <div className="space-y-4 py-4">
              <div className="space-y-2">
                <Label htmlFor="invite-name">Full Name</Label>
                <Input
                  id="invite-name"
                  placeholder="e.g. Thabo Molefe"
                  value={inviteName}
                  onChange={(e) => setInviteName(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="invite-email">Email Address</Label>
                <Input
                  id="invite-email"
                  type="email"
                  placeholder="e.g. thabo@example.com"
                  value={inviteEmail}
                  onChange={(e) => setInviteEmail(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="invite-phone">Phone Number (optional)</Label>
                <Input
                  id="invite-phone"
                  placeholder="e.g. 0821234567"
                  value={invitePhone}
                  onChange={(e) => setInvitePhone(e.target.value)}
                />
              </div>

              <div className="rounded-lg border border-blue-200 bg-blue-50 p-3">
                <div className="flex gap-2">
                  <AlertCircle className="h-5 w-5 shrink-0 text-blue-600" />
                  <p className="text-sm text-blue-700">
                    An email invitation will be sent with instructions to create their Fixt account.
                    You&apos;ll be able to assign them to jobs and manage payments once they accept.
                  </p>
                </div>
              </div>

              <Button
                className="w-full"
                onClick={handleInvite}
                disabled={inviting || !inviteEmail.trim() || !inviteName.trim()}
              >
                {inviting ? (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                ) : (
                  <Mail className="mr-2 h-4 w-4" />
                )}
                Send Invitation
              </Button>
            </div>
          </DialogContent>
        </Dialog>
      </div>

      {/* Summary Cards */}
      <div className="grid gap-4 sm:grid-cols-3">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-blue-100">
                <Users className="h-6 w-6 text-blue-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Total Members</p>
                <p className="text-2xl font-bold text-gray-900">{subcontractors.length}</p>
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
                <p className="text-sm text-gray-500">Active</p>
                <p className="text-2xl font-bold text-gray-900">{activeCount}</p>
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
                <p className="text-sm text-gray-500">Pending Invitations</p>
                <p className="text-2xl font-bold text-gray-900">{invitedCount}</p>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Search */}
      {subcontractors.length > 0 && (
        <Card>
          <CardContent className="p-4">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                placeholder="Search by name, email, or skill..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-10"
              />
            </div>
          </CardContent>
        </Card>
      )}

      {/* Team Members List */}
      {filteredSubcontractors.length === 0 ? (
        <Card>
          <CardContent className="flex flex-col items-center justify-center py-16">
            <div className="flex h-20 w-20 items-center justify-center rounded-full bg-gray-100">
              <Users className="h-10 w-10 text-gray-400" />
            </div>
            <h3 className="mt-6 text-lg font-semibold text-gray-900">
              {subcontractors.length > 0 ? 'No matching team members' : 'Build Your Team'}
            </h3>
            <p className="mt-2 max-w-md text-center text-gray-500">
              {subcontractors.length > 0
                ? 'Try adjusting your search terms'
                : 'Invite subcontractors to your team to assign them to jobs, track their work, and manage payments — all in one place.'}
            </p>
            {subcontractors.length === 0 && (
              <div className="mt-6 flex flex-col gap-3 sm:flex-row">
                <Button onClick={() => setIsInviteOpen(true)}>
                  <UserPlus className="mr-2 h-4 w-4" />
                  Invite Your First Subcontractor
                </Button>
              </div>
            )}

            {/* Feature Preview */}
            {subcontractors.length === 0 && (
              <div className="mt-10 grid w-full max-w-2xl gap-4 sm:grid-cols-3">
                <div className="rounded-lg border bg-white p-4 text-center">
                  <div className="mx-auto flex h-10 w-10 items-center justify-center rounded-full bg-blue-100">
                    <UserPlus className="h-5 w-5 text-blue-600" />
                  </div>
                  <p className="mt-2 text-sm font-medium text-gray-900">Invite & Manage</p>
                  <p className="mt-1 text-xs text-gray-500">
                    Invite subs via email and manage your entire team
                  </p>
                </div>
                <div className="rounded-lg border bg-white p-4 text-center">
                  <div className="mx-auto flex h-10 w-10 items-center justify-center rounded-full bg-green-100">
                    <Briefcase className="h-5 w-5 text-green-600" />
                  </div>
                  <p className="mt-2 text-sm font-medium text-gray-900">Assign to Jobs</p>
                  <p className="mt-1 text-xs text-gray-500">
                    Assign subs to milestones and track progress
                  </p>
                </div>
                <div className="rounded-lg border bg-white p-4 text-center">
                  <div className="mx-auto flex h-10 w-10 items-center justify-center rounded-full bg-purple-100">
                    <Briefcase className="h-5 w-5 text-purple-600" />
                  </div>
                  <p className="mt-2 text-sm font-medium text-gray-900">Pay Securely</p>
                  <p className="mt-1 text-xs text-gray-500">
                    Pay subs directly from your wallet with full audit trail
                  </p>
                </div>
              </div>
            )}
          </CardContent>
        </Card>
      ) : (
        <div className="grid gap-4">
          {filteredSubcontractors.map((sub) => (
            <Card key={sub.id} className="transition-shadow hover:shadow-md">
              <CardContent className="p-6">
                <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                  <div className="flex items-center gap-4">
                    <Avatar className="h-12 w-12">
                      <AvatarFallback className="bg-blue-100 text-blue-600">
                        {sub.name
                          .split(' ')
                          .slice(0, 2)
                          .map((n) => n.charAt(0))
                          .join('')
                          .toUpperCase()}
                      </AvatarFallback>
                    </Avatar>
                    <div className="min-w-0">
                      <div className="flex flex-wrap items-center gap-2">
                        <p className="font-semibold text-gray-900">{sub.name}</p>
                        <Badge className={statusBadge[sub.status] || 'bg-gray-100 text-gray-700'}>
                          {sub.status}
                        </Badge>
                      </div>
                      <div className="mt-1 flex flex-wrap items-center gap-3 text-sm text-gray-500">
                        <span className="flex items-center gap-1">
                          <Mail className="h-3.5 w-3.5" />
                          {sub.email}
                        </span>
                        {sub.phone && (
                          <span className="flex items-center gap-1">
                            <Phone className="h-3.5 w-3.5" />
                            {sub.phone}
                          </span>
                        )}
                      </div>
                      {sub.skills.length > 0 && (
                        <div className="mt-2 flex flex-wrap gap-1">
                          {sub.skills.map((skill) => (
                            <Badge key={skill} variant="secondary" className="text-xs">
                              {skill}
                            </Badge>
                          ))}
                        </div>
                      )}
                    </div>
                  </div>

                  <div className="flex items-center gap-4">
                    <div className="text-right">
                      <p className="text-sm text-gray-500">{sub.jobsCompleted} jobs</p>
                      <p className="font-semibold text-gray-900">
                        R {sub.totalPaid.toLocaleString()} paid
                      </p>
                    </div>
                    <DropdownMenu>
                      <DropdownMenuTrigger asChild>
                        <Button variant="ghost" size="icon">
                          <MoreVertical className="h-4 w-4" />
                        </Button>
                      </DropdownMenuTrigger>
                      <DropdownMenuContent align="end">
                        <DropdownMenuItem>View Profile</DropdownMenuItem>
                        <DropdownMenuItem>Assign to Job</DropdownMenuItem>
                        <DropdownMenuItem>Payment History</DropdownMenuItem>
                        <DropdownMenuItem className="text-red-600">Remove</DropdownMenuItem>
                      </DropdownMenuContent>
                    </DropdownMenu>
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
