'use client';

import { useState, useEffect, useCallback } from 'react';
import { toast } from 'sonner';
import { useAuth, useUserRole } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import { Separator } from '@/components/ui/separator';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import {
  User,
  Building2,
  MapPin,
  Shield,
  Star,
  Briefcase,
  Loader2,
  Save,
  Mail,
  Phone,
  CheckCircle,
  AlertCircle,
} from 'lucide-react';
import type { ClientProfile, TradieProfile } from '@/types';
import { VerificationStatus } from '@/types';

const verificationBadge: Record<string, { label: string; className: string }> = {
  [VerificationStatus.Pending]: { label: 'Pending Verification', className: 'bg-yellow-100 text-yellow-700' },
  [VerificationStatus.Verified]: { label: 'Verified', className: 'bg-green-100 text-green-700' },
  [VerificationStatus.Rejected]: { label: 'Rejected', className: 'bg-red-100 text-red-700' },
};

export default function SettingsPage() {
  const { user } = useAuth();
  const { isClient, isTradie } = useUserRole();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  // Client profile form state
  const [clientProfile, setClientProfile] = useState<Partial<ClientProfile>>({
    companyName: '',
    address: '',
    city: '',
    province: '',
    postalCode: '',
  });

  // Tradie profile form state
  const [tradieProfile, setTradieProfile] = useState<Partial<TradieProfile>>({
    businessName: '',
    tradeLicenseNumber: '',
    skills: [],
    hourlyRate: undefined,
    bio: '',
    address: '',
    city: '',
    province: '',
    postalCode: '',
  });
  const [skillsInput, setSkillsInput] = useState('');
  const [profileVerification, setProfileVerification] = useState<VerificationStatus>(
    VerificationStatus.Pending
  );
  const [tradieStats, setTradieStats] = useState({
    rating: 0,
    totalReviews: 0,
    totalJobsCompleted: 0,
  });

  const loadProfile = useCallback(async () => {
    setLoading(true);
    try {
      if (isClient) {
        const profile = await api.getClientProfile();
        setClientProfile({
          companyName: profile.companyName || '',
          address: profile.address || '',
          city: profile.city || '',
          province: profile.province || '',
          postalCode: profile.postalCode || '',
        });
        setProfileVerification(profile.verificationStatus);
      } else if (isTradie) {
        const profile = await api.getTradieProfile();
        setTradieProfile({
          businessName: profile.businessName || '',
          tradeLicenseNumber: profile.tradeLicenseNumber || '',
          skills: profile.skills || [],
          hourlyRate: profile.hourlyRate,
          bio: profile.bio || '',
          address: profile.address || '',
          city: profile.city || '',
          province: profile.province || '',
          postalCode: profile.postalCode || '',
        });
        setSkillsInput((profile.skills || []).join(', '));
        setProfileVerification(profile.verificationStatus);
        setTradieStats({
          rating: profile.rating,
          totalReviews: profile.totalReviews,
          totalJobsCompleted: profile.totalJobsCompleted,
        });
      }
    } catch {
      // Profile may not exist yet — that's OK, start with empty fields
    } finally {
      setLoading(false);
    }
  }, [isClient, isTradie]);

  useEffect(() => {
    loadProfile();
  }, [loadProfile]);

  const handleSaveClientProfile = async () => {
    setSaving(true);
    try {
      await api.updateClientProfile(clientProfile);
      toast.success('Profile updated successfully');
    } catch {
      toast.error('Failed to update profile');
    } finally {
      setSaving(false);
    }
  };

  const handleSaveTradieProfile = async () => {
    setSaving(true);
    try {
      const skills = skillsInput
        .split(',')
        .map((s) => s.trim())
        .filter(Boolean);
      await api.updateTradieProfile({
        ...tradieProfile,
        skills,
      });
      toast.success('Profile updated successfully');
    } catch {
      toast.error('Failed to update profile');
    } finally {
      setSaving(false);
    }
  };

  const getInitials = (firstName?: string, lastName?: string) =>
    `${firstName?.charAt(0) || ''}${lastName?.charAt(0) || ''}`.toUpperCase();

  if (loading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h2 className="text-2xl font-bold text-gray-900">Settings</h2>
        <p className="text-gray-600">Manage your account and profile information</p>
      </div>

      <Tabs defaultValue="profile">
        <TabsList>
          <TabsTrigger value="profile">Profile</TabsTrigger>
          <TabsTrigger value="account">Account</TabsTrigger>
        </TabsList>

        {/* Profile Tab */}
        <TabsContent value="profile" className="mt-6 space-y-6">
          {/* Profile Header Card */}
          <Card>
            <CardContent className="p-6">
              <div className="flex flex-col items-center gap-6 sm:flex-row">
                <Avatar className="h-20 w-20">
                  <AvatarFallback className="bg-blue-100 text-2xl text-blue-600">
                    {getInitials(user?.firstName, user?.lastName)}
                  </AvatarFallback>
                </Avatar>
                <div className="min-w-0 flex-1 text-center sm:text-left">
                  <h3 className="text-xl font-semibold text-gray-900">
                    {user?.firstName} {user?.lastName}
                  </h3>
                  <p className="text-gray-500">{user?.email}</p>
                  <div className="mt-2 flex flex-wrap items-center justify-center gap-2 sm:justify-start">
                    <Badge variant="secondary" className="capitalize">
                      {user?.role}
                    </Badge>
                    {profileVerification && (
                      <Badge
                        className={
                          verificationBadge[profileVerification]?.className || 'bg-gray-100 text-gray-700'
                        }
                      >
                        {profileVerification === VerificationStatus.Verified && (
                          <CheckCircle className="mr-1 h-3 w-3" />
                        )}
                        {profileVerification === VerificationStatus.Pending && (
                          <AlertCircle className="mr-1 h-3 w-3" />
                        )}
                        {verificationBadge[profileVerification]?.label || profileVerification}
                      </Badge>
                    )}
                  </div>
                </div>

                {/* Tradie Stats */}
                {isTradie && (
                  <div className="flex shrink-0 gap-6 text-center">
                    <div>
                      <div className="flex items-center justify-center gap-1">
                        <Star className="h-4 w-4 text-yellow-500" />
                        <span className="text-xl font-bold text-gray-900">
                          {tradieStats.rating > 0 ? tradieStats.rating.toFixed(1) : '-'}
                        </span>
                      </div>
                      <p className="text-xs text-gray-500">{tradieStats.totalReviews} reviews</p>
                    </div>
                    <div>
                      <p className="text-xl font-bold text-gray-900">{tradieStats.totalJobsCompleted}</p>
                      <p className="text-xs text-gray-500">Jobs done</p>
                    </div>
                  </div>
                )}
              </div>
            </CardContent>
          </Card>

          {/* Client Profile Form */}
          {isClient && (
            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2">
                  <Building2 className="h-5 w-5" />
                  Client Profile
                </CardTitle>
                <CardDescription>
                  Your company and address details help tradies understand your projects
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="space-y-2">
                  <Label htmlFor="companyName">Company Name (optional)</Label>
                  <Input
                    id="companyName"
                    placeholder="Your company name"
                    value={clientProfile.companyName || ''}
                    onChange={(e) =>
                      setClientProfile((prev) => ({ ...prev, companyName: e.target.value }))
                    }
                  />
                </div>

                <Separator />

                <div className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  <MapPin className="h-4 w-4" />
                  Address
                </div>

                <div className="space-y-2">
                  <Label htmlFor="client-address">Street Address</Label>
                  <Input
                    id="client-address"
                    placeholder="123 Main Street"
                    value={clientProfile.address || ''}
                    onChange={(e) =>
                      setClientProfile((prev) => ({ ...prev, address: e.target.value }))
                    }
                  />
                </div>

                <div className="grid gap-4 sm:grid-cols-3">
                  <div className="space-y-2">
                    <Label htmlFor="client-city">City</Label>
                    <Input
                      id="client-city"
                      placeholder="Cape Town"
                      value={clientProfile.city || ''}
                      onChange={(e) =>
                        setClientProfile((prev) => ({ ...prev, city: e.target.value }))
                      }
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="client-province">Province</Label>
                    <Input
                      id="client-province"
                      placeholder="Western Cape"
                      value={clientProfile.province || ''}
                      onChange={(e) =>
                        setClientProfile((prev) => ({ ...prev, province: e.target.value }))
                      }
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="client-postal">Postal Code</Label>
                    <Input
                      id="client-postal"
                      placeholder="8001"
                      value={clientProfile.postalCode || ''}
                      onChange={(e) =>
                        setClientProfile((prev) => ({ ...prev, postalCode: e.target.value }))
                      }
                    />
                  </div>
                </div>

                <div className="flex justify-end pt-4">
                  <Button onClick={handleSaveClientProfile} disabled={saving}>
                    {saving ? (
                      <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                    ) : (
                      <Save className="mr-2 h-4 w-4" />
                    )}
                    Save Changes
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}

          {/* Tradie Profile Form */}
          {isTradie && (
            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2">
                  <Briefcase className="h-5 w-5" />
                  Business Profile
                </CardTitle>
                <CardDescription>
                  A complete profile helps you attract more clients and win quotes
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="grid gap-4 sm:grid-cols-2">
                  <div className="space-y-2">
                    <Label htmlFor="businessName">Business Name</Label>
                    <Input
                      id="businessName"
                      placeholder="Your business name"
                      value={tradieProfile.businessName || ''}
                      onChange={(e) =>
                        setTradieProfile((prev) => ({ ...prev, businessName: e.target.value }))
                      }
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="tradeLicense">Trade License Number</Label>
                    <Input
                      id="tradeLicense"
                      placeholder="e.g. LIC-12345"
                      value={tradieProfile.tradeLicenseNumber || ''}
                      onChange={(e) =>
                        setTradieProfile((prev) => ({
                          ...prev,
                          tradeLicenseNumber: e.target.value,
                        }))
                      }
                    />
                  </div>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="bio">Bio</Label>
                  <textarea
                    id="bio"
                    rows={3}
                    placeholder="Tell clients about your experience, specialties, and what makes you great at what you do..."
                    value={tradieProfile.bio || ''}
                    onChange={(e) =>
                      setTradieProfile((prev) => ({ ...prev, bio: e.target.value }))
                    }
                    className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                  />
                </div>

                <div className="grid gap-4 sm:grid-cols-2">
                  <div className="space-y-2">
                    <Label htmlFor="skills">Skills (comma-separated)</Label>
                    <Input
                      id="skills"
                      placeholder="e.g. Plumbing, Electrical, Tiling"
                      value={skillsInput}
                      onChange={(e) => setSkillsInput(e.target.value)}
                    />
                    {skillsInput && (
                      <div className="flex flex-wrap gap-1">
                        {skillsInput
                          .split(',')
                          .map((s) => s.trim())
                          .filter(Boolean)
                          .map((skill) => (
                            <Badge key={skill} variant="secondary" className="text-xs">
                              {skill}
                            </Badge>
                          ))}
                      </div>
                    )}
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="hourlyRate">Hourly Rate (R)</Label>
                    <div className="relative">
                      <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500">
                        R
                      </span>
                      <Input
                        id="hourlyRate"
                        type="number"
                        placeholder="0"
                        min={0}
                        value={tradieProfile.hourlyRate ?? ''}
                        onChange={(e) =>
                          setTradieProfile((prev) => ({
                            ...prev,
                            hourlyRate: e.target.value ? Number(e.target.value) : undefined,
                          }))
                        }
                        className="pl-8"
                      />
                    </div>
                  </div>
                </div>

                <Separator />

                <div className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  <MapPin className="h-4 w-4" />
                  Business Address
                </div>

                <div className="space-y-2">
                  <Label htmlFor="tradie-address">Street Address</Label>
                  <Input
                    id="tradie-address"
                    placeholder="123 Main Street"
                    value={tradieProfile.address || ''}
                    onChange={(e) =>
                      setTradieProfile((prev) => ({ ...prev, address: e.target.value }))
                    }
                  />
                </div>

                <div className="grid gap-4 sm:grid-cols-3">
                  <div className="space-y-2">
                    <Label htmlFor="tradie-city">City</Label>
                    <Input
                      id="tradie-city"
                      placeholder="Cape Town"
                      value={tradieProfile.city || ''}
                      onChange={(e) =>
                        setTradieProfile((prev) => ({ ...prev, city: e.target.value }))
                      }
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="tradie-province">Province</Label>
                    <Input
                      id="tradie-province"
                      placeholder="Western Cape"
                      value={tradieProfile.province || ''}
                      onChange={(e) =>
                        setTradieProfile((prev) => ({ ...prev, province: e.target.value }))
                      }
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="tradie-postal">Postal Code</Label>
                    <Input
                      id="tradie-postal"
                      placeholder="8001"
                      value={tradieProfile.postalCode || ''}
                      onChange={(e) =>
                        setTradieProfile((prev) => ({ ...prev, postalCode: e.target.value }))
                      }
                    />
                  </div>
                </div>

                <div className="flex justify-end pt-4">
                  <Button onClick={handleSaveTradieProfile} disabled={saving}>
                    {saving ? (
                      <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                    ) : (
                      <Save className="mr-2 h-4 w-4" />
                    )}
                    Save Changes
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}
        </TabsContent>

        {/* Account Tab */}
        <TabsContent value="account" className="mt-6 space-y-6">
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <User className="h-5 w-5" />
                Account Information
              </CardTitle>
              <CardDescription>Your basic account details</CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label className="text-gray-500">First Name</Label>
                  <p className="text-sm font-medium text-gray-900">{user?.firstName}</p>
                </div>
                <div className="space-y-2">
                  <Label className="text-gray-500">Last Name</Label>
                  <p className="text-sm font-medium text-gray-900">{user?.lastName}</p>
                </div>
              </div>

              <Separator />

              <div className="space-y-4">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className="flex h-10 w-10 items-center justify-center rounded-full bg-blue-100">
                      <Mail className="h-5 w-5 text-blue-600" />
                    </div>
                    <div>
                      <p className="text-sm font-medium text-gray-900">{user?.email}</p>
                      <p className="text-xs text-gray-500">Email address</p>
                    </div>
                  </div>
                  <Badge
                    className={
                      user?.isEmailVerified
                        ? 'bg-green-100 text-green-700'
                        : 'bg-yellow-100 text-yellow-700'
                    }
                  >
                    {user?.isEmailVerified ? (
                      <>
                        <CheckCircle className="mr-1 h-3 w-3" />
                        Verified
                      </>
                    ) : (
                      <>
                        <AlertCircle className="mr-1 h-3 w-3" />
                        Not Verified
                      </>
                    )}
                  </Badge>
                </div>

                {user?.phoneNumber && (
                  <div className="flex items-center justify-between">
                    <div className="flex items-center gap-3">
                      <div className="flex h-10 w-10 items-center justify-center rounded-full bg-blue-100">
                        <Phone className="h-5 w-5 text-blue-600" />
                      </div>
                      <div>
                        <p className="text-sm font-medium text-gray-900">{user.phoneNumber}</p>
                        <p className="text-xs text-gray-500">Phone number</p>
                      </div>
                    </div>
                    <Badge
                      className={
                        user.isPhoneVerified
                          ? 'bg-green-100 text-green-700'
                          : 'bg-yellow-100 text-yellow-700'
                      }
                    >
                      {user.isPhoneVerified ? (
                        <>
                          <CheckCircle className="mr-1 h-3 w-3" />
                          Verified
                        </>
                      ) : (
                        <>
                          <AlertCircle className="mr-1 h-3 w-3" />
                          Not Verified
                        </>
                      )}
                    </Badge>
                  </div>
                )}
              </div>

              <Separator />

              <div className="space-y-2">
                <Label className="text-gray-500">Account Role</Label>
                <div className="flex items-center gap-2">
                  <Badge variant="secondary" className="capitalize">
                    {user?.role}
                  </Badge>
                </div>
              </div>

              <div className="space-y-2">
                <Label className="text-gray-500">Member Since</Label>
                <p className="text-sm font-medium text-gray-900">
                  {user?.createdAt
                    ? new Date(user.createdAt).toLocaleDateString('en-ZA', {
                        day: 'numeric',
                        month: 'long',
                        year: 'numeric',
                      })
                    : '-'}
                </p>
              </div>
            </CardContent>
          </Card>

          {/* Security Card */}
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <Shield className="h-5 w-5" />
                Security
              </CardTitle>
              <CardDescription>
                Manage your account security settings
              </CardDescription>
            </CardHeader>
            <CardContent>
              <div className="rounded-lg border border-yellow-200 bg-yellow-50 p-4">
                <div className="flex gap-3">
                  <AlertCircle className="h-5 w-5 shrink-0 text-yellow-600" />
                  <div>
                    <p className="text-sm font-medium text-yellow-800">
                      Password management coming soon
                    </p>
                    <p className="mt-1 text-sm text-yellow-600">
                      Password change and two-factor authentication will be available in a future update.
                    </p>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
