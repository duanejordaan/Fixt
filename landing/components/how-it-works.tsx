import { ClipboardList, UserCheck, CreditCard } from "lucide-react";

const steps = [
  {
    number: "1",
    icon: ClipboardList,
    title: "Tell us what you need",
    description:
      "Describe your job in 60 seconds. Plumbing, electrical, renovations — we cover it all.",
  },
  {
    number: "2",
    icon: UserCheck,
    title: "Get matched with verified contractors",
    description:
      "We connect you with vetted contractors in your area. Compare quotes and reviews.",
  },
  {
    number: "3",
    icon: CreditCard,
    title: "Pay in stages, stay in control",
    description:
      "Your payment is held in escrow and released milestone by milestone — materials, labour, completion. You approve every step.",
  },
];

export function HowItWorks() {
  return (
    <section id="how-it-works" className="py-16 sm:py-20 scroll-mt-16">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="text-center">
          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            How it works
          </h2>
          <p className="mt-3 text-slate-600">
            Three simple steps to a trusted contractor.
          </p>
        </div>

        <div className="mt-12 grid gap-8 sm:grid-cols-3">
          {steps.map(({ number, icon: Icon, title, description }) => (
            <div key={number} className="relative flex flex-col items-center text-center">
              <div className="flex h-14 w-14 items-center justify-center rounded-full bg-primary-800 text-white text-xl font-bold shadow-md">
                {number}
              </div>
              <div className="mt-2 flex h-10 w-10 items-center justify-center">
                <Icon className="h-5 w-5 text-primary-600" />
              </div>
              <h3 className="mt-2 text-lg font-semibold text-slate-900">
                {title}
              </h3>
              <p className="mt-2 text-sm leading-relaxed text-slate-600 max-w-xs break-words">
                {description}
              </p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
