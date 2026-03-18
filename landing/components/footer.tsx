import Link from "next/link";

export function Footer() {
  return (
    <footer className="border-t border-slate-200 bg-slate-50">
      <div className="mx-auto max-w-6xl px-4 py-8 sm:px-6">
        <div className="flex flex-col items-center gap-4 sm:flex-row sm:justify-between">
          <div className="flex flex-col items-center gap-1 sm:items-start">
            <span className="text-lg font-bold text-primary-800 tracking-tight">
              Completo
            </span>
            <p className="text-sm text-slate-500">
              Trusted contractors. Protected payments.
            </p>
          </div>

          <div className="flex items-center gap-6 text-sm text-slate-500">
            <Link
              href="/join-as-tradie"
              className="hover:text-primary-700 transition-colors"
            >
              Join as a Contractor
            </Link>
            <Link
              href="/post-job"
              className="hover:text-primary-700 transition-colors"
            >
              Post a Job
            </Link>
          </div>
        </div>

        <div className="mt-6 border-t border-slate-200 pt-4 text-center text-xs text-slate-400">
          &copy; {new Date().getFullYear()} Completo. All rights reserved.
        </div>
      </div>
    </footer>
  );
}
