import Link from "next/link";
import { ArrowRight } from "lucide-react";

export function FinalCta() {
  return (
    <section className="py-32 relative w-full px-6 sm:px-8 overflow-hidden bg-white dark:bg-transparent transition-colors duration-300">
      {/* Background glow */}
      <div className="absolute inset-x-0 -bottom-1/2 h-full bg-indigo-500/10 dark:bg-indigo-600/20 blur-[150px] pointer-events-none" />
      
      <div className="max-w-4xl mx-auto relative z-10">
        <div className="rounded-[3rem] border border-black/5 dark:border-white/10 bg-white dark:bg-white/[0.02] shadow-[0_10px_40px_rgba(0,0,0,0.05)] dark:shadow-none backdrop-blur-3xl p-10 md:p-20 text-center relative overflow-hidden transition-colors">
          {/* Inner subtle glow */}
          <div className="absolute top-0 right-0 w-64 h-64 bg-sky-400/5 dark:bg-sky-500/10 blur-[80px] rounded-full pointer-events-none" />
          
          <h2 className="text-4xl md:text-5xl font-bold tracking-tight mb-6 text-slate-900 dark:text-white max-w-2xl mx-auto">
            Ready to hire a trusted professional?
          </h2>
          <p className="text-slate-600 dark:text-zinc-400 text-lg mb-10 max-w-xl mx-auto font-light">
            Join thousands of homeowners across South Africa who have discovered the safest way to renovate, repair, and build.
          </p>
          
          <Link href="#post-job" className="group inline-block">
            <div className="relative inline-flex h-14 items-center justify-center overflow-hidden rounded-full p-[2px] focus:outline-none w-full sm:w-auto">
              <span className="absolute inset-[-1000%] animate-[spin_3s_linear_infinite] bg-[conic-gradient(from_90deg_at_50%_50%,#393BB2_0%,#E2CBFF_50%,#393BB2_100%)] dark:bg-[conic-gradient(from_90deg_at_50%_50%,#E2CBFF_0%,#393BB2_50%,#E2CBFF_100%)]" />
              <span className="inline-flex h-full w-full cursor-pointer items-center justify-center gap-2 rounded-full bg-white dark:bg-black px-10 py-1 text-base font-medium text-slate-900 dark:text-white backdrop-blur-3xl transition-all hover:bg-zinc-50 dark:group-hover:bg-black/70 group-hover:text-slate-900 dark:group-hover:text-white">
                Post a job — it's free
                <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
              </span>
            </div>
          </Link>
        </div>
      </div>
    </section>
  );
}
