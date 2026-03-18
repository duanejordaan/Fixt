"use client";

import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Header } from "@/components/header";
import { Footer } from "@/components/footer";
import { Button } from "@/components/ui/button";
import { Input, Select, Checkbox, Label, FieldError } from "@/components/ui/input";
import { tradieLeadSchema, type TradieLeadInput } from "@/lib/validation";
import { CITIES, TRADES } from "@/lib/constants";
import { trackEvent } from "@/lib/tracking";

export default function JoinAsTradiePage() {
  const router = useRouter();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<TradieLeadInput>({
    resolver: zodResolver(tradieLeadSchema),
    defaultValues: {
      wantsMoreLeads: true,
      wantsSecurePayments: true,
      wantsEarlyAccess: true,
    },
  });

  async function onSubmit(data: TradieLeadInput) {
    try {
      const res = await fetch("/api/lead/tradie", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data),
      });

      if (!res.ok) throw new Error("Submission failed");

      trackEvent("Lead", { lead_type: "tradie" });
      router.push("/thanks?type=tradie");
    } catch {
      alert("Something went wrong. Please try again.");
    }
  }

  return (
    <>
      <Header />
      <main className="flex-1">
        <div className="mx-auto max-w-6xl px-4 py-12 sm:px-6 sm:py-16">
          <div className="text-center mb-8">
            <h1 className="text-2xl font-bold text-slate-900 sm:text-3xl">
              Join as a Contractor
            </h1>
            <p className="mt-2 text-slate-600">
              Get qualified leads and guaranteed payments. Takes 60 seconds.
            </p>
          </div>

          <form
            onSubmit={handleSubmit(onSubmit)}
            className="mx-auto w-full max-w-lg space-y-5"
            noValidate
          >
            <div>
              <Label htmlFor="fullName">Full Name</Label>
              <Input
                id="fullName"
                placeholder="e.g. Sipho Nkosi"
                {...register("fullName")}
              />
              <FieldError message={errors.fullName?.message} />
            </div>

            <div>
              <Label htmlFor="companyName">
                Company Name <span className="text-slate-400 font-normal">(optional)</span>
              </Label>
              <Input
                id="companyName"
                placeholder="e.g. Nkosi Building Services"
                {...register("companyName")}
              />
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
              <Label htmlFor="trade">Trade Category</Label>
              <Select id="trade" {...register("trade")}>
                <option value="">Select your trade</option>
                {TRADES.map((trade) => (
                  <option key={trade} value={trade}>
                    {trade}
                  </option>
                ))}
              </Select>
              <FieldError message={errors.trade?.message} />
            </div>

            <div className="space-y-3 pt-2">
              <Checkbox
                id="wantsMoreLeads"
                label="I want more qualified job leads"
                {...register("wantsMoreLeads")}
              />
              <Checkbox
                id="wantsSecurePayments"
                label="I would use a platform with secure client payments"
                {...register("wantsSecurePayments")}
              />
              <Checkbox
                id="wantsEarlyAccess"
                label="Contact me for early access"
                {...register("wantsEarlyAccess")}
              />
            </div>

            <Button type="submit" size="lg" loading={isSubmitting} className="w-full">
              {isSubmitting ? "Submitting..." : "Register My Interest"}
            </Button>
          </form>
        </div>
      </main>
      <Footer />
    </>
  );
}
