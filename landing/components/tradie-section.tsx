import Link from "next/link";
import { Briefcase, Banknote, Clock, HardHat } from "lucide-react";
import { Button } from "@/components/ui/button";

const perks = [
  {
    icon: Briefcase,
    title: "Qualified job leads",
    description:
      "Get matched with homeowners who are ready to hire — no cold calling.",
  },
  {
    icon: Banknote,
    title: "Guaranteed payments",
    description:
      "Every rand is held in escrow before work begins. No more chasing invoices.",
  },
  {
    icon: Clock,
    title: "Less admin, more work",
    description:
      "We handle quoting, scheduling, and payments so you can focus on the job.",
  },
];

export function TradieSection() {
  return (
    <section className="bg-white py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="mx-auto max-w-2xl text-center">
          <div className="inline-flex items-center gap-2 rounded-full bg-primary-100 px-4 py-1.5 text-sm font-medium text-primary-800 mb-6">
            <HardHat className="h-4 w-4" />
            For Contractors
          </div>

          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Grow your business with qualified leads and guaranteed payments.
          </h2>
          <p className="mt-4 text-slate-600 leading-relaxed">
            Join Completo to get connected with serious homeowners — no more
            chasing payments or wasting time on dead leads.
          </p>
        </div>

        <div className="mt-12 grid gap-6 sm:grid-cols-3">
          {perks.map(({ icon: Icon, title, description }) => (
            <div
              key={title}
              className="flex flex-col items-center rounded-xl border border-slate-200 bg-slate-50 p-6 text-center"
            >
              <div className="flex h-12 w-12 items-center justify-center rounded-full bg-primary-100">
                <Icon className="h-6 w-6 text-primary-600" />
              </div>
              <h3 className="mt-4 font-semibold text-slate-900">{title}</h3>
              <p className="mt-2 flex-1 text-sm leading-relaxed text-slate-600">
                {description}
              </p>
            </div>
          ))}
        </div>

        <div className="mt-10 text-center">
          <Link href="/join-as-tradie">
            <Button size="lg" variant="primary">
              Join as a Contractor
            </Button>
          </Link>
        </div>
      </div>
    </section>
  );
}
