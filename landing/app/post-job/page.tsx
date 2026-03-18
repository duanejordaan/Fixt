"use client";

import { useSearchParams, useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Suspense } from "react";
import { Header } from "@/components/header";
import { Footer } from "@/components/footer";
import { Button } from "@/components/ui/button";
import { Input, Select, Checkbox, Label, FieldError } from "@/components/ui/input";
import { clientLeadSchema, type ClientLeadInput } from "@/lib/validation";
import { CITIES, SERVICES } from "@/lib/constants";
import { trackEvent } from "@/lib/tracking";

function PostJobForm() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const preselectedService = searchParams.get("service") ?? "";

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<ClientLeadInput>({
    resolver: zodResolver(clientLeadSchema),
    defaultValues: {
      service: SERVICES.includes(preselectedService as (typeof SERVICES)[number])
        ? (preselectedService as (typeof SERVICES)[number])
        : undefined,
      wantsPaymentProtection: true,
      wantsEarlyAccess: true,
    },
  });

  async function onSubmit(data: ClientLeadInput) {
    try {
      const res = await fetch("/api/lead/client", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data),
      });

      if (!res.ok) throw new Error("Submission failed");

      trackEvent("Lead", { lead_type: "client" });
      router.push("/thanks?type=client");
    } catch {
      alert("Something went wrong. Please try again.");
    }
  }

  return (
    <form
      onSubmit={handleSubmit(onSubmit)}
      className="mx-auto w-full max-w-lg space-y-5"
      noValidate
    >
      <div>
        <Label htmlFor="fullName">Full Name</Label>
        <Input
          id="fullName"
          placeholder="e.g. John Mokoena"
          {...register("fullName")}
        />
        <FieldError message={errors.fullName?.message} />
      </div>

      <div>
        <Label htmlFor="email">Email</Label>
        <Input
          id="email"
          type="email"
          placeholder="you@example.com"
          {...register("email")}
        />
        <FieldError message={errors.email?.message} />
      </div>

      <div>
        <Label htmlFor="city">City / Area</Label>
        <Select id="city" {...register("city")}>
          <option value="">Select your city</option>
          {CITIES.map((city) => (
            <option key={city} value={city}>
              {city}
            </option>
          ))}
        </Select>
        <FieldError message={errors.city?.message} />
      </div>

      <div>
        <Label htmlFor="service">Service Needed</Label>
        <Select id="service" {...register("service")}>
          <option value="">Select a service</option>
          {SERVICES.map((service) => (
            <option key={service} value={service}>
              {service}
            </option>
          ))}
        </Select>
        <FieldError message={errors.service?.message} />
      </div>

      <div className="space-y-3 pt-2">
        <Checkbox
          id="wantsPaymentProtection"
          label="I want payment protection until work is completed"
          {...register("wantsPaymentProtection")}
        />
        <Checkbox
          id="wantsEarlyAccess"
          label="Contact me for early access"
          {...register("wantsEarlyAccess")}
        />
      </div>

      <Button type="submit" size="lg" loading={isSubmitting} className="w-full">
        {isSubmitting ? "Submitting..." : "Submit My Interest"}
      </Button>
    </form>
  );
}

export default function PostJobPage() {
  return (
    <>
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-6xl px-4 py-12 sm:px-6 sm:py-16">
          <div className="text-center mb-8">
            <h1 className="text-2xl font-bold text-slate-900 sm:text-3xl">
              Post a Job
            </h1>
            <p className="mt-2 text-slate-600">
              Tell us what you need — it takes less than 60 seconds.
            </p>
          </div>

          <Suspense fallback={<div className="text-center py-8 text-slate-500">Loading form...</div>}>
            <PostJobForm />
          </Suspense>
        </div>
      </main>
      <Footer />
    </>
  );
}
