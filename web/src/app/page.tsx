'use client';

import Link from 'next/link';
import { Button } from '@/components/ui/button';
import { Card, CardContent } from '@/components/ui/card';
import { Header, Footer } from '@/components/layout';
import {
  Shield,
  Wallet,
  Users,
  CheckCircle,
  Hammer,
  Paintbrush,
  Wrench,
  Zap,
  Home,
  Droplets,
  ArrowRight,
  Star,
} from 'lucide-react';

export default function LandingPage() {
  const stats = [
    { label: 'Jobs Completed', value: '50,000+', icon: Hammer },
    { label: 'Verified Tradies', value: '5,000+', icon: Users },
    { label: 'Secure Payments', value: 'R100M+', icon: Shield },
  ];

  const services = [
    { icon: Hammer, label: 'Construction', color: 'bg-blue-100 text-blue-600' },
    { icon: Paintbrush, label: 'Painting', color: 'bg-purple-100 text-purple-600' },
    { icon: Wrench, label: 'Plumbing', color: 'bg-green-100 text-green-600' },
    { icon: Zap, label: 'Electrical', color: 'bg-yellow-100 text-yellow-600' },
    { icon: Home, label: 'Roofing', color: 'bg-red-100 text-red-600' },
    { icon: Droplets, label: 'Waterproofing', color: 'bg-cyan-100 text-cyan-600' },
  ];

  const features = [
    {
      icon: Shield,
      title: 'Escrow Protection',
      description:
        'Your payment is held securely until work is completed to your satisfaction. No more deposit fraud.',
    },
    {
      icon: CheckCircle,
      title: 'Verified Tradies',
      description:
        'Every tradie is verified with license checks, references, and real reviews from completed jobs.',
    },
    {
      icon: Wallet,
      title: 'Milestone Payments',
      description:
        'Break large jobs into milestones. Release payments only when each phase is complete.',
    },
    {
      icon: Users,
      title: 'Managed Teams',
      description:
        'Tradies can bring their team. All workers are tracked and paid through the platform.',
    },
  ];

  const howItWorks = [
    {
      step: '01',
      title: 'Post Your Job',
      description: 'Describe what you need done, set your budget, and receive quotes from verified tradies.',
    },
    {
      step: '02',
      title: 'Choose & Pay',
      description: 'Compare quotes, check reviews, and accept the best offer. Payment goes into secure escrow.',
    },
    {
      step: '03',
      title: 'Work Gets Done',
      description: 'Track progress with photos and updates. Approve milestones as work completes.',
    },
    {
      step: '04',
      title: 'Release Payment',
      description: 'Happy with the work? Release payment to the tradie. Leave a review to help others.',
    },
  ];

  return (
    <div className="flex min-h-screen flex-col">
      <Header transparent />

      {/* Hero Section */}
      <section className="relative overflow-hidden bg-gradient-to-br from-blue-600 via-blue-500 to-blue-400 pt-20">
        <div className="absolute inset-0 bg-[url('/grid.svg')] opacity-10" />
        <div className="relative mx-auto max-w-7xl px-4 py-16 sm:px-6 sm:py-24 lg:px-8 lg:py-32">
          <div className="grid items-center gap-12 lg:grid-cols-2">
            {/* Hero Content */}
            <div className="text-center lg:text-left">
              <h1 className="text-4xl font-bold tracking-tight text-white sm:text-5xl lg:text-6xl">
                Your One-Stop Solution for{' '}
                <span className="text-blue-100">Construction & Repairs</span>
              </h1>
              <p className="mx-auto mt-6 max-w-xl text-lg leading-relaxed text-blue-100 lg:mx-0">
                Experience the convenience of finding verified service providers,
                scheduling repairs, and paying securely with escrow protection.
                Say goodbye to construction fraud.
              </p>
              <div className="mt-10 flex flex-col gap-4 sm:flex-row sm:justify-center lg:justify-start">
                <Link href="/register?role=Client">
                  <Button size="lg" className="w-full bg-white text-blue-600 hover:bg-blue-50 sm:w-auto">
                    Find a Tradie
                    <ArrowRight className="ml-2 h-4 w-4" />
                  </Button>
                </Link>
                <Link href="/register?role=Tradie">
                  <Button
                    size="lg"
                    variant="outline"
                    className="w-full border-white text-white hover:bg-white hover:text-blue-600 sm:w-auto"
                  >
                    Join as a Contractor
                  </Button>
                </Link>
              </div>
            </div>

            {/* Hero Visual - App Preview Cards */}
            <div className="relative hidden lg:block">
              <div className="relative mx-auto max-w-sm">
                {/* Main Card */}
                <Card className="relative z-10 overflow-hidden shadow-2xl">
                  <CardContent className="p-6">
                    <div className="flex items-center gap-4 border-b pb-4">
                      <div className="flex h-12 w-12 items-center justify-center rounded-full bg-blue-100">
                        <span className="text-lg font-bold text-blue-600">JM</span>
                      </div>
                      <div>
                        <p className="font-semibold text-gray-900">Hello, John</p>
                        <p className="text-sm text-gray-500">Your dashboard</p>
                      </div>
                    </div>
                    <div className="mt-4 rounded-lg bg-gradient-to-r from-blue-500 to-blue-600 p-4 text-white">
                      <p className="text-sm opacity-80">Available Balance</p>
                      <p className="text-2xl font-bold">R 45,250.00</p>
                    </div>
                    <div className="mt-4 grid grid-cols-2 gap-3">
                      <div className="rounded-lg bg-gray-50 p-3 text-center">
                        <p className="text-2xl font-bold text-gray-900">12</p>
                        <p className="text-xs text-gray-500">Active Jobs</p>
                      </div>
                      <div className="rounded-lg bg-gray-50 p-3 text-center">
                        <p className="text-2xl font-bold text-gray-900">4.9</p>
                        <p className="text-xs text-gray-500">Rating</p>
                      </div>
                    </div>
                  </CardContent>
                </Card>

                {/* Secondary Card */}
                <Card className="absolute -right-8 top-1/3 z-20 w-48 shadow-xl">
                  <CardContent className="p-4">
                    <div className="flex items-center gap-2">
                      <CheckCircle className="h-5 w-5 text-green-500" />
                      <span className="text-sm font-medium">Payment Released</span>
                    </div>
                    <p className="mt-1 text-lg font-bold text-gray-900">R 8,500.00</p>
                  </CardContent>
                </Card>
              </div>
            </div>
          </div>

          {/* Stats */}
          <div className="mt-16 grid grid-cols-1 gap-6 sm:grid-cols-3">
            {stats.map((stat) => (
              <div
                key={stat.label}
                className="flex items-center gap-4 rounded-xl bg-white/10 p-6 backdrop-blur-sm"
              >
                <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-white/20">
                  <stat.icon className="h-6 w-6 text-white" />
                </div>
                <div>
                  <p className="text-2xl font-bold text-white">{stat.value}</p>
                  <p className="text-sm text-blue-100">{stat.label}</p>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Wave divider */}
        <div className="absolute bottom-0 left-0 right-0">
          <svg viewBox="0 0 1440 120" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path
              d="M0 120L60 105C120 90 240 60 360 45C480 30 600 30 720 37.5C840 45 960 60 1080 67.5C1200 75 1320 75 1380 75L1440 75V120H1380C1320 120 1200 120 1080 120C960 120 840 120 720 120C600 120 480 120 360 120C240 120 120 120 60 120H0Z"
              fill="white"
            />
          </svg>
        </div>
      </section>

      {/* Services Section */}
      <section id="services" className="bg-white py-16 lg:py-24">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <p className="text-sm font-semibold uppercase tracking-wider text-blue-600">
              Our Services
            </p>
            <h2 className="mt-2 text-3xl font-bold text-gray-900 sm:text-4xl">
              Find Experts for Every Job
            </h2>
          </div>

          <div className="mt-12 grid grid-cols-2 gap-4 sm:grid-cols-3 lg:grid-cols-6">
            {services.map((service) => (
              <Card
                key={service.label}
                className="cursor-pointer transition-all hover:-translate-y-1 hover:shadow-lg"
              >
                <CardContent className="flex flex-col items-center p-6">
                  <div className={`flex h-14 w-14 items-center justify-center rounded-full ${service.color}`}>
                    <service.icon className="h-7 w-7" />
                  </div>
                  <p className="mt-4 text-sm font-medium text-gray-900">{service.label}</p>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="bg-gray-50 py-16 lg:py-24">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <p className="text-sm font-semibold uppercase tracking-wider text-blue-600">
              Why Choose Fixt
            </p>
            <h2 className="mt-2 text-3xl font-bold text-gray-900 sm:text-4xl">
              Built for Trust & Accountability
            </h2>
            <p className="mx-auto mt-4 max-w-2xl text-gray-600">
              South African construction suffers from fraud and poor workmanship.
              We&apos;ve built a platform that systematically removes these risks.
            </p>
          </div>

          <div className="mt-12 grid gap-8 sm:grid-cols-2 lg:grid-cols-4">
            {features.map((feature) => (
              <Card key={feature.title} className="border-0 shadow-lg">
                <CardContent className="p-6">
                  <div className="flex h-12 w-12 items-center justify-center rounded-lg bg-blue-100">
                    <feature.icon className="h-6 w-6 text-blue-600" />
                  </div>
                  <h3 className="mt-4 text-lg font-semibold text-gray-900">
                    {feature.title}
                  </h3>
                  <p className="mt-2 text-sm leading-relaxed text-gray-600">
                    {feature.description}
                  </p>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* How It Works Section */}
      <section id="how-it-works" className="bg-white py-16 lg:py-24">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <p className="text-sm font-semibold uppercase tracking-wider text-blue-600">
              Simple Process
            </p>
            <h2 className="mt-2 text-3xl font-bold text-gray-900 sm:text-4xl">
              How It Works
            </h2>
          </div>

          <div className="mt-12 grid gap-8 md:grid-cols-2 lg:grid-cols-4">
            {howItWorks.map((item, index) => (
              <div key={item.step} className="relative">
                {index < howItWorks.length - 1 && (
                  <div className="absolute right-0 top-8 hidden h-0.5 w-full bg-blue-100 lg:block" />
                )}
                <div className="relative rounded-lg bg-white p-6">
                  <div className="flex h-16 w-16 items-center justify-center rounded-full bg-blue-600 text-xl font-bold text-white">
                    {item.step}
                  </div>
                  <h3 className="mt-4 text-lg font-semibold text-gray-900">
                    {item.title}
                  </h3>
                  <p className="mt-2 text-sm text-gray-600">{item.description}</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Testimonial Section */}
      <section className="bg-blue-600 py-16 lg:py-24">
        <div className="mx-auto max-w-4xl px-4 text-center sm:px-6 lg:px-8">
          <div className="flex justify-center gap-1">
            {[...Array(5)].map((_, i) => (
              <Star key={i} className="h-6 w-6 fill-yellow-400 text-yellow-400" />
            ))}
          </div>
          <blockquote className="mt-6">
            <p className="text-xl font-medium text-white sm:text-2xl">
              &ldquo;Finally, a platform that protects both clients and tradies.
              I&apos;ve grown my business 3x since joining Fixt. The escrow system
              means I always get paid, and clients trust me more.&rdquo;
            </p>
          </blockquote>
          <div className="mt-6">
            <p className="font-semibold text-white">Thabo Molefe</p>
            <p className="text-blue-200">Master Plumber, Johannesburg</p>
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section id="about" className="bg-white py-16 lg:py-24">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="overflow-hidden rounded-2xl bg-gradient-to-r from-blue-600 to-blue-500 shadow-xl">
            <div className="px-6 py-12 sm:px-12 lg:flex lg:items-center lg:justify-between lg:py-16">
              <div>
                <h2 className="text-2xl font-bold text-white sm:text-3xl">
                  Ready to get started?
                </h2>
                <p className="mt-2 text-blue-100">
                  Join thousands of South Africans building with confidence.
                </p>
              </div>
              <div className="mt-8 flex flex-col gap-4 sm:flex-row lg:mt-0">
                <Link href="/register?role=Client">
                  <Button size="lg" className="w-full bg-white text-blue-600 hover:bg-blue-50 sm:w-auto">
                    Post a Job
                  </Button>
                </Link>
                <Link href="/register?role=Tradie">
                  <Button
                    size="lg"
                    variant="outline"
                    className="w-full border-white text-white hover:bg-white hover:text-blue-600 sm:w-auto"
                  >
                    Join as Tradie
                  </Button>
                </Link>
              </div>
            </div>
          </div>
        </div>
      </section>

      <Footer />
    </div>
  );
}
