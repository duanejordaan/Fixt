import { Card } from "@/components/ui/card";
import { AlertTriangle, Ghost, ThumbsDown, ShieldOff } from "lucide-react";

const painPoints = [
  {
    icon: AlertTriangle,
    title: "Blind deposits",
    description:
      "You hand over cash for materials with zero proof of purchase. Contractor vanishes. No work done, no money back.",
  },
  {
    icon: Ghost,
    title: "Contractors disappearing",
    description:
      "Mid-job ghosting. Weeks of delays. No accountability, no recourse.",
  },
  {
    icon: ThumbsDown,
    title: "Poor workmanship",
    description:
      "Shoddy work you didn't agree to. Re-doing jobs costs you double.",
  },
  {
    icon: ShieldOff,
    title: "No accountability",
    description:
      "No reviews, no verification, no way to hold anyone responsible.",
  },
];

export function PainPoints() {
  return (
    <section className="bg-slate-50 py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="text-center">
          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Why South Africans don&apos;t trust contractors
          </h2>
          <p className="mt-3 text-slate-600 max-w-xl mx-auto">
            These problems cost homeowners and businesses millions every year.
            Completo is designed to fix this.
          </p>
        </div>

        <div className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {painPoints.map(({ icon: Icon, title, description }) => (
            <Card
              key={title}
              className="flex flex-col items-start gap-3 border-red-100 bg-white"
            >
              <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-red-50">
                <Icon className="h-5 w-5 text-red-500" />
              </div>
              <h3 className="font-semibold text-slate-900">{title}</h3>
              <p className="text-sm leading-relaxed text-slate-600 break-words">
                {description}
              </p>
            </Card>
          ))}
        </div>
      </div>
    </section>
  );
}
