import { Shield, Wrench, WalletCards, ShieldCheck } from "lucide-react";

export function Features() {
  const features = [
    {
      title: "Vetted Professionals",
      description: "Every tradie is background checked, ID verified, and comes with a proven track record. No chancers, only craftsmen.",
      icon: <Shield className="w-6 h-6 text-sky-400" />,
      color: "from-sky-500/20 to-transparent",
    },
    {
      title: "Escrow Protection",
      description: "Your money is held in escrow and released in stages — even material purchases need your approval. No blind deposits, ever.",
      icon: <WalletCards className="w-6 h-6 text-indigo-400" />,
      color: "from-indigo-500/20 to-transparent",
    },
    {
      title: "Quality Guarantee",
      description: "If the work doesn't meet standard, our resolution center steps in. We ensure every job ends with a smile.",
      icon: <ShieldCheck className="w-6 h-6 text-purple-400" />,
      color: "from-purple-500/20 to-transparent",
    },
    {
      title: "Hassle-free Quotes",
      description: "Post a job once and get multiple comparative quotes from top-rated pros in your area within hours.",
      icon: <Wrench className="w-6 h-6 text-emerald-400" />,
      color: "from-emerald-500/20 to-transparent",
    },
  ];

  return (
    <section id="features" className="py-24 relative w-full px-6 sm:px-8">
      {/* Background elements */}
      <div className="absolute top-0 right-[-10%] w-[500px] h-[500px] bg-sky-500/5 dark:bg-sky-600/5 blur-[120px] rounded-full pointer-events-none" />
      
      <div className="max-w-7xl mx-auto">
        <div className="flex flex-col items-center text-center mb-16">
          <h2 className="text-3xl md:text-5xl font-bold tracking-tight mb-4 text-slate-900 dark:text-white">
            Built for peace of mind.
          </h2>
          <p className="text-slate-600 dark:text-zinc-400 text-lg max-w-2xl font-light">
            We've engineered trust into every step of the process. Say goodbye to the anxiety of hiring contractors.
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
          {features.map((feature, idx) => (
            <div
              key={idx}
              className="group relative rounded-3xl border border-black/5 dark:border-white/5 bg-white/40 dark:bg-white/[0.02] shadow-[0_8px_30px_rgb(0,0,0,0.04)] dark:shadow-none overflow-hidden hover:bg-white/60 dark:hover:bg-white/[0.04] transition-all duration-300 transform hover:-translate-y-1"
            >
              <div
                className={`absolute inset-0 bg-gradient-to-br ${feature.color} opacity-0 group-hover:opacity-10 dark:group-hover:opacity-100 transition-opacity duration-500`}
              />
              <div className="relative p-8 h-full flex flex-col">
                <div className="w-12 h-12 rounded-2xl bg-black/5 dark:bg-white/5 border border-black/5 dark:border-white/10 flex items-center justify-center mb-6 shadow-inner">
                  {feature.icon}
                </div>
                <h3 className="text-xl font-semibold text-slate-900 dark:text-white mb-3">
                  {feature.title}
                </h3>
                <p className="text-slate-600 dark:text-zinc-400 leading-relaxed font-light text-sm">
                  {feature.description}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
