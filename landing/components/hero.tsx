import Link from "next/link";
import { Button } from "@/components/ui/button";
import { ShieldCheck, Users, Banknote } from "lucide-react";

const trustBullets = [
  { icon: ShieldCheck, text: "Verified, vetted contractors" },
  { icon: Users, text: "Multiple quotes to compare" },
  { icon: Banknote, text: "Escrow protection at every stage" },
];

export function Hero() {
  return (
    <section className="relative overflow-hidden bg-gradient-to-br from-primary-900 via-primary-800 to-primary-950 text-white">
      <div className="absolute inset-0 bg-[radial-gradient(ellipse_at_top_right,_var(--color-primary-700)_0%,_transparent_60%)] opacity-50" />

      <div className="relative mx-auto max-w-6xl px-4 py-16 sm:px-6 sm:py-20 lg:py-28">
        <div className="max-w-2xl">
          <h1 className="text-3xl font-extrabold leading-tight tracking-tight sm:text-4xl lg:text-5xl">
            Hire verified contractors with{" "}
            <span className="text-accent-400">payment protection.</span>
          </h1>

          <p className="mt-4 text-base leading-relaxed text-primary-200 sm:text-lg sm:mt-6">
            Get quotes from trusted contractors in South Africa.
            Your money is held in escrow and released in stages — only when you approve.
          </p>

          <div className="mt-8 flex flex-col gap-3 sm:flex-row sm:items-center">
            <Link href="/post-job">
              <Button size="lg" className="w-full sm:w-auto">
                Post a Job
              </Button>
            </Link>
            <Link
              href="#how-it-works"
              className="text-center text-sm font-medium text-primary-300 underline-offset-2 hover:text-white hover:underline sm:text-left"
            >
              See how it works
            </Link>
          </div>

          <div className="mt-10 flex flex-col gap-3 sm:flex-row sm:gap-6">
            {trustBullets.map(({ icon: Icon, text }) => (
              <div
                key={text}
                className="flex items-center gap-2 text-sm text-primary-200"
              >
                <Icon className="h-4 w-4 shrink-0 text-success-500" />
                <span>{text}</span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}
