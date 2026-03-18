"use client";

import { useSearchParams } from "next/navigation";
import { useEffect, Suspense } from "react";
import Link from "next/link";
import { CheckCircle2 } from "lucide-react";
import { Header } from "@/components/header";
import { Footer } from "@/components/footer";
import { Button } from "@/components/ui/button";
import { trackEvent } from "@/lib/tracking";

const messages = {
  client: {
    heading: "Thanks — we've received your interest.",
    body: "We'll keep you updated as we open early access in your area. Keep an eye on your inbox.",
  },
  tradie: {
    heading: "Thanks — we've received your interest.",
    body: "We'll contact you as we onboard early contractors in your area. We're building something great for contractors like you.",
  },
};

function ThanksContent() {
  const searchParams = useSearchParams();
  const type = searchParams.get("type") === "tradie" ? "tradie" : "client";
  const { heading, body } = messages[type];

  useEffect(() => {
    trackEvent("lead_complete", { lead_type: type });
  }, [type]);

  return (
    <div className="mx-auto max-w-md text-center">
      <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-success-50">
        <CheckCircle2 className="h-8 w-8 text-success-600" />
      </div>

      <h1 className="mt-6 text-2xl font-bold text-slate-900 sm:text-3xl">
        {heading}
      </h1>

      <p className="mt-3 text-slate-600 leading-relaxed">{body}</p>

      <div className="mt-8">
        <Link href="/">
          <Button variant="secondary">Return Home</Button>
        </Link>
      </div>
    </div>
  );
}

export default function ThanksPage() {
  return (
    <>
      <Header />
      <main className="flex-1 flex items-center justify-center px-4 py-16 sm:py-24">
        <Suspense fallback={<div className="text-center py-8 text-slate-500">Loading...</div>}>
          <ThanksContent />
        </Suspense>
      </main>
      <Footer />
    </>
  );
}
