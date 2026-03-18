import { ClipboardList, Users, CheckCircle } from "lucide-react";

export function HowItWorks() {
  const steps = [
    {
      title: "Tell us what you need",
      description: "Post your project details in minutes. Add photos, timeline, and budget expectations.",
      icon: <ClipboardList className="w-5 h-5 text-zinc-900" />,
    },
    {
      title: "Receive comparative quotes",
      description: "Get targeted responses from available, verified contractors in your specific area.",
      icon: <Users className="w-5 h-5 text-zinc-900" />,
    },
    {
      title: "Review and hire safely",
      description: "Check past work, accept the best quote, and securely fund the escrow to start.",
      icon: <CheckCircle className="w-5 h-5 text-zinc-900" />,
    },
  ];

  return (
    <section id="how-it-works" className="py-24 relative w-full px-6 sm:px-8 border-t border-black/5 dark:border-white/5 bg-slate-50 dark:bg-black transition-colors duration-300">
      <div className="max-w-5xl mx-auto">
        <div className="text-center mb-20">
          <h2 className="text-3xl md:text-5xl font-bold tracking-tight mb-4 text-slate-900 dark:text-white">
            How Completo Works
          </h2>
          <p className="text-slate-600 dark:text-zinc-400 text-lg">
            Three simple steps to hiring confidently.
          </p>
        </div>

        <div className="relative">
          {/* Connecting line for desktop */}
          <div className="hidden md:block absolute top-[28px] left-[10%] right-[10%] h-[2px] bg-gradient-to-r from-transparent via-black/10 dark:via-white/10 to-transparent" />

          <div className="grid grid-cols-1 md:grid-cols-3 gap-12 md:gap-8">
            {steps.map((step, idx) => (
              <div key={idx} className="relative flex flex-col items-center text-center">
                <div className="w-14 h-14 rounded-full bg-white flex items-center justify-center mb-6 relative z-10 shadow-[0_4px_20px_rgba(0,0,0,0.08)] dark:shadow-[0_0_30px_rgba(255,255,255,0.2)] ring-8 ring-slate-50 dark:ring-black">
                  {step.icon}
                </div>
                <h3 className="text-xl font-semibold text-slate-900 dark:text-white mb-3">
                  {step.title}
                </h3>
                <p className="text-slate-600 dark:text-zinc-400 leading-relaxed font-light text-sm max-w-[280px]">
                  {step.description}
                </p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}
