import { AlertTriangle, Ghost, ThumbsDown, ShieldOff } from "lucide-react";
import type { LucideIcon } from "lucide-react";

const painPoints: {
  icon: LucideIcon;
  title: string;
  description: string;
  stat: string;
  statLabel: string;
}[] = [
  {
    icon: AlertTriangle,
    title: "Blind deposits",
    description:
      "You hand over cash for materials with zero proof of purchase. Contractor vanishes. No work done, no money back.",
    stat: "1 in 3",
    statLabel: "homeowners affected",
  },
  {
    icon: Ghost,
    title: "Contractors disappearing",
    description:
      "Mid-job ghosting. Weeks of delays. No accountability, no recourse.",
    stat: "6 weeks",
    statLabel: "average delay",
  },
  {
    icon: ThumbsDown,
    title: "Poor workmanship",
    description:
      "Shoddy work you didn't agree to. Re-doing jobs costs you double.",
    stat: "2x",
    statLabel: "the cost to redo",
  },
  {
    icon: ShieldOff,
    title: "No accountability",
    description:
      "No reviews, no verification, no way to hold anyone responsible.",
    stat: "0%",
    statLabel: "recourse for most",
  },
];

export function PainPointsC() {
  return (
    <section className="bg-gradient-to-b from-slate-50 to-white py-20 sm:py-28">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="text-center">
          <h2 className="text-3xl font-bold text-slate-900 sm:text-4xl lg:text-[2.75rem] lg:leading-tight">
            Why South Africans don&apos;t
            <span className="text-red-500"> trust </span>
            contractors
          </h2>
          <p className="mx-auto mt-4 max-w-2xl text-base text-slate-500 sm:text-lg">
            These problems cost homeowners and businesses millions every year.
            Completo is designed to fix this.
          </p>
        </div>

        <div className="mt-14 grid gap-5 sm:grid-cols-2">
          {painPoints.map(
            ({ icon: Icon, title, description, stat, statLabel }, idx) => (
              <div
                key={title}
                className={`group relative overflow-hidden rounded-2xl border border-slate-200/80 bg-white p-7 transition-all hover:border-slate-300 hover:shadow-lg sm:p-8 ${
                  idx === 0
                    ? "sm:col-span-2 sm:flex sm:items-center sm:gap-10"
                    : ""
                }`}
              >
                {/* Decorative corner */}
                <div className="pointer-events-none absolute -right-8 -top-8 h-24 w-24 rounded-full bg-red-500/[0.04] transition-transform group-hover:scale-150" />

                {idx === 0 ? (
                  <>
                    {/* Featured card — horizontal layout on sm+ */}
                    <div className="shrink-0">
                      <div className="flex h-14 w-14 items-center justify-center rounded-2xl bg-red-50 ring-1 ring-red-100">
                        <Icon className="h-7 w-7 text-red-500" />
                      </div>
                      <div className="mt-5 sm:mt-6">
                        <span className="text-4xl font-bold text-slate-900 sm:text-5xl">
                          {stat}
                        </span>
                        <p className="mt-0.5 text-xs font-medium uppercase tracking-wider text-slate-400">
                          {statLabel}
                        </p>
                      </div>
                    </div>
                    <div className="mt-5 min-w-0 sm:mt-0">
                      <h3 className="text-xl font-semibold text-slate-900 sm:text-2xl">
                        {title}
                      </h3>
                      <p className="mt-2 text-base leading-relaxed text-slate-500">
                        {description}
                      </p>
                    </div>
                  </>
                ) : (
                  <>
                    {/* Standard card */}
                    <div className="flex items-center justify-between">
                      <div className="flex h-12 w-12 items-center justify-center rounded-xl bg-red-50 ring-1 ring-red-100">
                        <Icon className="h-6 w-6 text-red-500" />
                      </div>
                      <div className="text-right">
                        <span className="text-2xl font-bold text-slate-900">
                          {stat}
                        </span>
                        <p className="text-[11px] font-medium uppercase tracking-wider text-slate-400">
                          {statLabel}
                        </p>
                      </div>
                    </div>
                    <h3 className="mt-5 text-lg font-semibold text-slate-900">
                      {title}
                    </h3>
                    <p className="mt-1.5 text-sm leading-relaxed text-slate-500">
                      {description}
                    </p>
                  </>
                )}
              </div>
            )
          )}
        </div>
      </div>
    </section>
  );
}
