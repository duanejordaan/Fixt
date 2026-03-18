'use client';

import { useState, useCallback } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { AddressAutocomplete, type AddressComponents } from '@/components/ui/address-autocomplete';
import { useAuth, useUserRole } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import {
  Loader2,
  ArrowLeft,
  Briefcase,
  MapPin,
  DollarSign,
  FileText,
  CheckCircle,
} from 'lucide-react';

// South African provinces
const SA_PROVINCES = [
  'Eastern Cape',
  'Free State',
  'Gauteng',
  'KwaZulu-Natal',
  'Limpopo',
  'Mpumalanga',
  'North West',
  'Northern Cape',
  'Western Cape',
] as const;

// Job categories for construction & trades
const JOB_CATEGORIES = [
  'Plumbing',
  'Electrical',
  'Renovation',
  'Painting',
  'Roofing',
  'Flooring',
  'Carpentry',
  'Tiling',
  'Waterproofing',
  'HVAC',
  'Landscaping',
  'Fencing',
  'Security Systems',
  'Solar Installation',
  'Pool Maintenance',
  'General Maintenance',
  'Building',
  'Demolition',
  'Other',
] as const;

const createJobSchema = z.object({
  title: z
    .string()
    .min(5, 'Title must be at least 5 characters')
    .max(100, 'Title must be less than 100 characters'),
  description: z
    .string()
    .min(20, 'Please provide a detailed description (at least 20 characters)')
    .max(2000, 'Description must be less than 2000 characters'),
  category: z.string().min(1, 'Please select a category'),
  address: z
    .string()
    .min(5, 'Please enter a valid address')
    .max(200, 'Address must be less than 200 characters'),
  city: z
    .string()
    .min(2, 'Please enter a valid city')
    .max(100, 'City must be less than 100 characters'),
  province: z.string().min(1, 'Please select a province'),
  postalCode: z
    .string()
    .regex(/^\d{4}$/, 'Please enter a valid 4-digit postal code'),
  latitude: z.number().optional(),
  longitude: z.number().optional(),
  googlePlaceId: z.string().optional(),
  budget: z.string().optional(),
});

type CreateJobForm = z.infer<typeof createJobSchema>;

export default function NewJobPage() {
  const router = useRouter();
  const { isClient } = useUserRole();
  const [isLoading, setIsLoading] = useState(false);
  const [currentStep, setCurrentStep] = useState(1);

  const {
    register,
    handleSubmit,
    watch,
    setValue,
    formState: { errors },
  } = useForm<CreateJobForm>({
    resolver: zodResolver(createJobSchema),
    defaultValues: {
      title: '',
      description: '',
      category: '',
      address: '',
      city: '',
      province: '',
      postalCode: '',
      latitude: undefined,
      longitude: undefined,
      googlePlaceId: undefined,
    },
  });

  const watchedCategory = watch('category');
  const watchedAddress = watch('address');

  const handleAddressChange = useCallback(
    (value: string) => {
      setValue('address', value, { shouldValidate: false });
      // Clear geo data when user types manually (not from autocomplete)
      setValue('latitude', undefined);
      setValue('longitude', undefined);
      setValue('googlePlaceId', undefined);
    },
    [setValue]
  );

  const handlePlaceSelect = useCallback(
    (components: AddressComponents) => {
      setValue('address', components.address, { shouldValidate: true });
      setValue('city', components.city, { shouldValidate: true });
      setValue('postalCode', components.postalCode, { shouldValidate: true });
      setValue('latitude', components.latitude);
      setValue('longitude', components.longitude);
      setValue('googlePlaceId', components.googlePlaceId);

      // Map the Google province name to our SA_PROVINCES list
      const matchedProvince = SA_PROVINCES.find(
        (p) =>
          p.toLowerCase() === components.province.toLowerCase() ||
          components.province.toLowerCase().includes(p.toLowerCase())
      );
      if (matchedProvince) {
        setValue('province', matchedProvince, { shouldValidate: true });
      }
    },
    [setValue]
  );

  const onSubmit = async (data: CreateJobForm) => {
    setIsLoading(true);
    try {
      const budgetValue = data.budget && data.budget.trim() !== '' ? Number(data.budget) : undefined;
      const jobData = {
        title: data.title,
        description: data.description,
        category: data.category,
        address: data.address,
        city: data.city,
        province: data.province,
        postalCode: data.postalCode,
        latitude: data.latitude,
        longitude: data.longitude,
        googlePlaceId: data.googlePlaceId,
        budgetMin: budgetValue,
        budgetMax: budgetValue,
      };

      const job = await api.createJob(jobData);
      toast.success('Job posted successfully! Tradies will start sending quotes soon.');
      router.push(`/app/jobs/${job.id}`);
    } catch (error: unknown) {
      let message = 'Failed to create job';
      if (error instanceof Error) {
        message = error.message;
      }
      toast.error(message);
    } finally {
      setIsLoading(false);
    }
  };

  // Redirect non-clients
  if (!isClient) {
    return (
      <div className="flex flex-col items-center justify-center py-12">
        <Card className="w-full max-w-md">
          <CardContent className="flex flex-col items-center py-12">
            <Briefcase className="h-16 w-16 text-gray-300" />
            <h3 className="mt-4 text-lg font-medium text-gray-900">Client Access Only</h3>
            <p className="mt-2 text-center text-gray-500">
              Only clients can post jobs. If you&apos;re a tradie, check out available jobs instead.
            </p>
            <Link href="/app/jobs" className="mt-4">
              <Button>Browse Available Jobs</Button>
            </Link>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <Link href="/app/jobs">
          <Button variant="ghost" size="icon">
            <ArrowLeft className="h-5 w-5" />
          </Button>
        </Link>
        <div className="min-w-0 flex-1">
          <h2 className="truncate text-2xl font-bold text-gray-900">Post a New Job</h2>
          <p className="text-gray-600">
            Describe your project and get quotes from verified tradies
          </p>
        </div>
      </div>

      {/* Progress Steps */}
      <div className="flex items-center justify-center gap-2">
        {[1, 2, 3].map((step) => (
          <div key={step} className="flex items-center">
            <div
              className={`flex h-8 w-8 items-center justify-center rounded-full text-sm font-medium transition-colors ${
                currentStep >= step
                  ? 'bg-blue-600 text-white'
                  : 'bg-gray-200 text-gray-500'
              }`}
            >
              {currentStep > step ? <CheckCircle className="h-5 w-5" /> : step}
            </div>
            {step < 3 && (
              <div
                className={`h-1 w-12 sm:w-16 ${
                  currentStep > step ? 'bg-blue-600' : 'bg-gray-200'
                }`}
              />
            )}
          </div>
        ))}
      </div>
      <div className="flex justify-center gap-8 text-xs text-gray-500 sm:gap-12 sm:text-sm">
        <span>Job Details</span>
        <span>Location</span>
        <span>Budget</span>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        {/* Step 1: Job Details */}
        <div className={currentStep === 1 ? '' : 'hidden'}>
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <FileText className="h-5 w-5 text-blue-600" />
                Job Details
              </CardTitle>
              <CardDescription>
                Tell tradies what work you need done
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {/* Category */}
              <div className="space-y-2">
                <Label htmlFor="category">Category *</Label>
                <select
                  id="category"
                  {...register('category')}
                  disabled={isLoading}
                  className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
                >
                  <option value="">Select a category</option>
                  {JOB_CATEGORIES.map((cat) => (
                    <option key={cat} value={cat}>
                      {cat}
                    </option>
                  ))}
                </select>
                {errors.category && (
                  <p className="text-sm text-red-500">{errors.category.message}</p>
                )}
              </div>

              {/* Title */}
              <div className="space-y-2">
                <Label htmlFor="title">Job Title *</Label>
                <Input
                  id="title"
                  placeholder={
                    watchedCategory
                      ? `e.g., ${watchedCategory} work needed`
                      : 'e.g., Kitchen Renovation, Leaky Pipe Repair'
                  }
                  {...register('title')}
                  disabled={isLoading}
                />
                {errors.title && (
                  <p className="text-sm text-red-500">{errors.title.message}</p>
                )}
              </div>

              {/* Description */}
              <div className="space-y-2">
                <Label htmlFor="description">Description *</Label>
                <textarea
                  id="description"
                  rows={5}
                  placeholder="Describe the work you need done in detail. Include:&#10;• What needs to be done&#10;• Size/scope of the project&#10;• Any specific requirements&#10;• Preferred timeline"
                  {...register('description')}
                  disabled={isLoading}
                  className="flex min-h-[120px] w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
                />
                {errors.description && (
                  <p className="text-sm text-red-500">{errors.description.message}</p>
                )}
              </div>

              <div className="flex justify-end pt-4">
                <Button
                  type="button"
                  onClick={() => setCurrentStep(2)}
                  disabled={isLoading}
                >
                  Next: Location
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Step 2: Location */}
        <div className={currentStep === 2 ? '' : 'hidden'}>
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <MapPin className="h-5 w-5 text-blue-600" />
                Job Location
              </CardTitle>
              <CardDescription>
                Where does the work need to be done? Start typing and select an address from the suggestions.
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {/* Address Autocomplete */}
              <div className="space-y-2">
                <Label htmlFor="address">Street Address *</Label>
                <AddressAutocomplete
                  value={watchedAddress}
                  onChange={handleAddressChange}
                  onPlaceSelect={handlePlaceSelect}
                  placeholder="Start typing an address..."
                  disabled={isLoading}
                  error={errors.address?.message}
                />
                {errors.address && (
                  <p className="text-sm text-red-500">{errors.address.message}</p>
                )}
                <p className="text-xs text-gray-500">
                  Select from suggestions to auto-fill city, province, and postal code.
                </p>
              </div>

              {/* City and Province */}
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="city">City *</Label>
                  <Input
                    id="city"
                    placeholder="e.g., Johannesburg, Cape Town"
                    {...register('city')}
                    disabled={isLoading}
                  />
                  {errors.city && (
                    <p className="text-sm text-red-500">{errors.city.message}</p>
                  )}
                </div>
                <div className="space-y-2">
                  <Label htmlFor="province">Province *</Label>
                  <select
                    id="province"
                    {...register('province')}
                    disabled={isLoading}
                    className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
                  >
                    <option value="">Select province</option>
                    {SA_PROVINCES.map((prov) => (
                      <option key={prov} value={prov}>
                        {prov}
                      </option>
                    ))}
                  </select>
                  {errors.province && (
                    <p className="text-sm text-red-500">{errors.province.message}</p>
                  )}
                </div>
              </div>

              {/* Postal Code */}
              <div className="space-y-2">
                <Label htmlFor="postalCode">Postal Code *</Label>
                <Input
                  id="postalCode"
                  placeholder="e.g., 2000"
                  maxLength={4}
                  {...register('postalCode')}
                  disabled={isLoading}
                  className="w-32"
                />
                {errors.postalCode && (
                  <p className="text-sm text-red-500">{errors.postalCode.message}</p>
                )}
              </div>

              <div className="flex justify-between gap-4 pt-4">
                <Button
                  type="button"
                  variant="outline"
                  onClick={() => setCurrentStep(1)}
                  disabled={isLoading}
                >
                  Back
                </Button>
                <Button
                  type="button"
                  onClick={() => setCurrentStep(3)}
                  disabled={isLoading}
                >
                  Next: Budget
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Step 3: Budget & Submit */}
        <div className={currentStep === 3 ? '' : 'hidden'}>
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <DollarSign className="h-5 w-5 text-blue-600" />
                Budget (Optional)
              </CardTitle>
              <CardDescription>
                Setting a budget helps tradies provide accurate quotes
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {/* Budget */}
              <div className="space-y-2">
                <Label htmlFor="budget">Your Budget (ZAR)</Label>
                <div className="relative">
                  <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500">
                    R
                  </span>
                  <Input
                    id="budget"
                    type="number"
                    placeholder="e.g., 15000"
                    {...register('budget')}
                    disabled={isLoading}
                    className="pl-8"
                    min={0}
                    max={10000000}
                  />
                </div>
                {errors.budget && (
                  <p className="text-sm text-red-500">{errors.budget.message}</p>
                )}
                <p className="text-xs text-gray-500">
                  Leave empty if you&apos;re unsure. Tradies will provide their own estimates.
                </p>
              </div>

              {/* Info Box */}
              <div className="rounded-lg bg-blue-50 p-4">
                <h4 className="font-medium text-blue-900">What happens next?</h4>
                <ul className="mt-2 space-y-1 text-sm text-blue-800">
                  <li>• Your job will be visible to verified tradies in your area</li>
                  <li>• Tradies will send you quotes with their pricing</li>
                  <li>• You choose the best quote and fund escrow securely</li>
                  <li>• Payment is only released when you&apos;re satisfied</li>
                </ul>
              </div>

              <div className="flex flex-col gap-3 pt-4 sm:flex-row sm:justify-between">
                <Button
                  type="button"
                  variant="outline"
                  onClick={() => setCurrentStep(2)}
                  disabled={isLoading}
                >
                  Back
                </Button>
                <Button type="submit" disabled={isLoading} className="sm:min-w-[160px]">
                  {isLoading ? (
                    <>
                      <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                      Posting Job...
                    </>
                  ) : (
                    <>
                      <Briefcase className="mr-2 h-4 w-4" />
                      Post Job
                    </>
                  )}
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>
      </form>

      {/* Tips Card */}
      <Card className="border-amber-200 bg-amber-50">
        <CardContent className="p-4">
          <h4 className="font-medium text-amber-900">Tips for getting great quotes:</h4>
          <ul className="mt-2 space-y-1 text-sm text-amber-800">
            <li>• Be specific about what work needs to be done</li>
            <li>• Include measurements or sizes where relevant</li>
            <li>• Mention any access restrictions or special requirements</li>
            <li>• Add photos to your job after posting for better responses</li>
          </ul>
        </CardContent>
      </Card>
    </div>
  );
}
