import { MapPin } from "lucide-react";

export function MarketSection() {
  return (
    <section className="bg-slate-50 py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="mx-auto max-w-2xl text-center">
          <div className="inline-flex items-center gap-2 rounded-full bg-primary-100 px-4 py-1.5 text-sm font-medium text-primary-800 mb-6">
            <MapPin className="h-4 w-4" />
            South Africa
          </div>

          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Built for South African homeowners, landlords, and businesses.
          </h2>

          <p className="mt-4 text-slate-600 leading-relaxed">
            Starting in Johannesburg, Pretoria, and Cape Town.
            We&apos;re building Completo to solve the trust problem in South Africa&apos;s
            contractor industry — from the ground up.
          </p>

          <p className="mt-4 text-sm font-medium text-primary-700">
            Join early access to be first in line when we launch in your area.
          </p>
        </div>
      </div>
    </section>
  );
}
