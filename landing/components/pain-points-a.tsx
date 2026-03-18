import { AlertTriangle, Ghost, ThumbsDown, ShieldOff } from "lucide-react";
import type { LucideIcon } from "lucide-react";

const painPoints: {
  num: string;
  icon: LucideIcon;
  title: string;
  description: string;
}[] = [
  {
    num: "01",
    icon: AlertTriangle,
    title: "Blind deposits",
    description:
      "You hand over cash for materials with zero proof of purchase. Contractor vanishes. No work done, no money back.",
  },
  {
    num: "02",
    icon: Ghost,
    title: "Contractors disappearing",
    description:
      "Mid-job ghosting. Weeks of delays. No accountability, no recourse.",
  },
  {
    num: "03",
    icon: ThumbsDown,
    title: "Poor workmanship",
    description:
      "Shoddy work you didn't agree to. Re-doing jobs costs you double.",
  },
  {
    num: "04",
    icon: ShieldOff,
    title: "No accountability",
    description:
      "No reviews, no verification, no way to hold anyone responsible.",
  },
];

export function PainPointsA() {
  return (
    <section className="bg-slate-900 py-20 sm:py-28">
      <div className="mx-auto max-w-5xl px-4 sm:px-6">
        <p className="text-sm font-semibold uppercase tracking-widest text-red-400">
          The problem
        </p>
        <h2 className="mt-3 text-3xl font-bold leading-tight text-white sm:text-4xl lg:text-5xl">
          Why South Africans don&apos;t
          <br />
          trust contractors
        </h2>
        <p className="mt-4 max-w-lg text-lg text-slate-400">
          These problems cost homeowners and businesses millions every year.
          Completo is designed to fix this.
        </p>

        <div className="mt-14 divide-y divide-slate-700/60">
          {painPoints.map(({ num, icon: Icon, title, description }) => (
            <div
              key={title}
              className="group grid grid-cols-[auto_1fr] items-start gap-x-6 gap-y-1 py-8 sm:grid-cols-[auto_auto_1fr] sm:items-center sm:gap-x-8"
            >
              <span className="text-3xl font-bold tabular-nums text-red-500/70 sm:text-4xl">
                {num}
              </span>

              <div className="hidden sm:flex h-11 w-11 shrink-0 items-center justify-center rounded-full border border-slate-700 bg-slate-800 transition-colors group-hover:border-red-500/40 group-hover:bg-red-500/10">
                <Icon className="h-5 w-5 text-slate-400 transition-colors group-hover:text-red-400" />
              </div>

              <div className="col-start-2 sm:col-start-3">
                <h3 className="text-lg font-semibold text-white sm:text-xl">
                  {title}
                </h3>
                <p className="mt-1 text-sm leading-relaxed text-slate-400 sm:text-base">
                  {description}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
