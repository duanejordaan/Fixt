import { AlertTriangle, Ghost, ThumbsDown, ShieldOff } from "lucide-react";
import type { LucideIcon } from "lucide-react";

const painPoints: {
  icon: LucideIcon;
  title: string;
  description: string;
  accent: string;
  iconColor: string;
}[] = [
  {
    icon: AlertTriangle,
    title: "Blind deposits",
    description:
      "You hand over cash for materials with zero proof of purchase. Contractor vanishes. No work done, no money back.",
    accent: "border-l-red-500",
    iconColor: "text-red-500",
  },
  {
    icon: Ghost,
    title: "Contractors disappearing",
    description:
      "Mid-job ghosting. Weeks of delays. No accountability, no recourse.",
    accent: "border-l-orange-500",
    iconColor: "text-orange-500",
  },
  {
    icon: ThumbsDown,
    title: "Poor workmanship",
    description:
      "Shoddy work you didn't agree to. Re-doing jobs costs you double.",
    accent: "border-l-amber-500",
    iconColor: "text-amber-500",
  },
  {
    icon: ShieldOff,
    title: "No accountability",
    description:
      "No reviews, no verification, no way to hold anyone responsible.",
    accent: "border-l-rose-600",
    iconColor: "text-rose-600",
  },
];

export function PainPointsB() {
  return (
    <section className="bg-white py-20 sm:py-28">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="grid gap-12 lg:grid-cols-[1fr_1.2fr] lg:gap-20 lg:items-start">
          {/* Left column — headline */}
          <div className="lg:sticky lg:top-28">
            <div className="inline-flex items-center gap-2 rounded-full border border-red-200 bg-red-50 px-3 py-1 text-xs font-medium text-red-600">
              <span className="h-1.5 w-1.5 rounded-full bg-red-500" />
              The trust crisis
            </div>
            <h2 className="mt-5 text-3xl font-bold leading-snug text-slate-900 sm:text-4xl">
              Why South Africans don&apos;t trust contractors
            </h2>
            <p className="mt-4 text-base leading-relaxed text-slate-500">
              These problems cost homeowners and businesses millions every year.
              Completo is designed to fix this.
            </p>
            <div className="mt-8 hidden lg:block">
              <div className="flex items-baseline gap-3">
                <span className="text-4xl font-bold text-slate-900">R2.4B+</span>
                <span className="text-sm text-slate-500">
                  lost annually to contractor fraud in SA
                </span>
              </div>
            </div>
          </div>

          {/* Right column — stacked pain points */}
          <div className="flex flex-col gap-4">
            {painPoints.map(
              ({ icon: Icon, title, description, accent, iconColor }) => (
                <div
                  key={title}
                  className={`group flex items-start gap-5 rounded-xl border border-slate-100 border-l-4 ${accent} bg-slate-50/50 p-6 transition-all hover:bg-white hover:shadow-md`}
                >
                  <div className="flex h-11 w-11 shrink-0 items-center justify-center rounded-lg bg-white shadow-sm ring-1 ring-slate-100">
                    <Icon className={`h-5 w-5 ${iconColor}`} />
                  </div>
                  <div className="min-w-0">
                    <h3 className="text-base font-semibold text-slate-900">
                      {title}
                    </h3>
                    <p className="mt-1.5 text-sm leading-relaxed text-slate-500">
                      {description}
                    </p>
                  </div>
                </div>
              )
            )}
          </div>
        </div>
      </div>
    </section>
  );
}
