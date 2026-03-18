import Link from "next/link";
import { ArrowRight, CheckCircle2, ShieldCheck, Sparkles } from "lucide-react";

export function Hero() {
  return (
    <section className="relative pt-40 pb-24 overflow-hidden lg:pt-56 lg:pb-32 px-6 sm:px-8">
      {/* Background gradients */}
      <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 w-[1200px] h-[800px] bg-indigo-500/5 dark:bg-indigo-600/10 blur-[150px] rounded-[50%] pointer-events-none" />
      <div className="absolute right-[10%] top-[20%] w-[400px] h-[300px] bg-sky-400/10 dark:bg-sky-500/15 blur-[120px] rounded-full pointer-events-none mix-blend-multiply dark:mix-blend-screen" />
      <div className="absolute left-[5%] bottom-[10%] w-[500px] h-[400px] bg-purple-500/10 dark:bg-purple-600/10 blur-[140px] rounded-full pointer-events-none mix-blend-multiply dark:mix-blend-screen" />

      <div className="max-w-7xl mx-auto relative z-10 flex flex-col items-center text-center">
        <div className="inline-flex items-center gap-2 px-4 py-2 rounded-full border border-black/5 dark:border-white/10 bg-white/50 dark:bg-white/5 backdrop-blur-md mb-8 text-sm text-indigo-700 dark:text-indigo-200 font-medium">
          <Sparkles className="w-4 h-4 text-indigo-500 dark:text-indigo-400" />
          <span className="tracking-wide">South Africa's Premium Contractor Network</span>
        </div>

        <h1 className="text-5xl md:text-7xl lg:text-8xl font-black tracking-tighter mb-8 leading-[1.1] bg-clip-text text-transparent bg-gradient-to-br from-slate-900 via-slate-700 to-slate-500 dark:from-white dark:via-zinc-200 dark:to-zinc-500">
          The future of <br className="hidden md:block" />
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-indigo-600 via-sky-500 to-indigo-800 dark:from-indigo-400 dark:via-sky-400 dark:to-indigo-600 drop-shadow-[0_0_20px_rgba(99,102,241,0.1)] dark:drop-shadow-[0_0_20px_rgba(99,102,241,0.2)]">
            hiring contractors.
          </span>
        </h1>

        <p className="mt-4 text-lg md:text-xl text-slate-600 dark:text-zinc-400 max-w-2xl font-light leading-relaxed">
          Skip the unreliable quotes and sketchy references. We verify every
          contractor, protect your payment in escrow, and guarantee the work.
          Zero stress, beautiful results.
        </p>

        <div className="mt-12 flex flex-col sm:flex-row items-center gap-6">
          <Link href="#post-job" className="group">
            <div className="relative inline-flex h-12 md:h-14 items-center justify-center overflow-hidden rounded-full p-[2px] focus:outline-none focus:ring-2 focus:ring-indigo-400 focus:ring-offset-2 focus:ring-offset-white dark:focus:ring-offset-black w-full min-w-[200px] sm:w-auto">
              <span className="absolute inset-[-1000%] animate-[spin_3s_linear_infinite] bg-[conic-gradient(from_90deg_at_50%_50%,#393BB2_0%,#E2CBFF_50%,#393BB2_100%)] dark:bg-[conic-gradient(from_90deg_at_50%_50%,#E2CBFF_0%,#393BB2_50%,#E2CBFF_100%)]" />
              <span className="inline-flex h-full w-full cursor-pointer items-center justify-center gap-2 rounded-full bg-white dark:bg-black px-8 py-1 text-[15px] font-medium text-slate-900 dark:text-white backdrop-blur-3xl transition-all hover:bg-zinc-50 dark:group-hover:bg-black/70 group-hover:text-slate-900 dark:group-hover:text-white">
                Post your project
                <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
              </span>
            </div>
          </Link>
          <div className="flex flex-col sm:flex-row gap-4 items-center sm:items-start text-sm text-slate-500 dark:text-zinc-500 transition-colors">
            <div className="flex items-center gap-2 hover:text-slate-700 dark:hover:text-zinc-300 transition-colors cursor-default">
              <ShieldCheck className="w-5 h-5 text-indigo-600 dark:text-indigo-400" />
              <span>Full Payment Protection</span>
            </div>
            <div className="hidden sm:block w-1 h-1 rounded-full bg-slate-300 dark:bg-zinc-700 mt-2.5" />
            <div className="flex items-center gap-2 hover:text-slate-700 dark:hover:text-zinc-300 transition-colors cursor-default">
              <CheckCircle2 className="w-5 h-5 text-sky-500 dark:text-sky-400" />
              <span>Verified Contractors Only</span>
            </div>
          </div>
        </div>

        {/* Floating cards for premium aesthetic */}
        <div className="relative w-full max-w-5xl mt-24 mb-10 [perspective:2000px]">
          <div className="relative mx-auto w-full md:w-3/4 aspect-[16/9] bg-gradient-to-tr from-black/5 to-black/10 dark:from-white/5 dark:to-white/10 rounded-3xl border border-black/10 dark:border-white/10 shadow-[0_20px_50px_rgba(0,0,0,0.1)] dark:shadow-[0_0_50px_rgba(0,0,0,0.5)] overflow-hidden flex items-center justify-center [transform:rotateX(15deg)_scale(1.05)] transition-all duration-700 hover:[transform:rotateX(0deg)_scale(1.02)] ring-1 ring-black/5 dark:ring-white/10">
            {/* Inner Dashboard mock or illustration */}
            <div className="absolute inset-x-0 top-0 h-1/2 bg-gradient-to-b from-indigo-500/10 to-transparent" />
            <h3 className="text-2xl font-medium text-slate-400 dark:text-zinc-500 tracking-widest uppercase">
              Application Preview
            </h3>
            {/* Some fake UI elements to make it look like an app window */}
            <div className="absolute top-4 left-6 flex gap-2">
              <div className="w-3 h-3 rounded-full bg-red-400/80" />
              <div className="w-3 h-3 rounded-full bg-amber-400/80" />
              <div className="w-3 h-3 rounded-full bg-emerald-400/80" />
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
