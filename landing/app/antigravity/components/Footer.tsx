import Link from "next/link";
import Image from "next/image";

export function Footer() {
  return (
    <footer className="w-full border-t border-black/5 dark:border-white/5 bg-slate-50 dark:bg-black pt-16 pb-8 px-6 sm:px-8 transition-colors duration-300">
      <div className="max-w-7xl mx-auto grid grid-cols-1 md:grid-cols-4 gap-12 mb-16">
        <div className="md:col-span-1">
          <Link href="/antigravity" className="inline-block mb-6">
            <Image
              src="/logo.png"
              alt="Completo"
              width={375}
              height={60}
              className="h-6 w-auto sm:h-7 dark:brightness-0 dark:invert transition-all"
            />
          </Link>
          <p className="text-sm text-slate-500 dark:text-zinc-500 max-w-xs leading-relaxed">
            The premium platform for finding, vetting, and paying verified contractors in South Africa.
          </p>
        </div>
        
        <div>
          <h4 className="text-slate-900 dark:text-white font-medium mb-4">Platform</h4>
          <ul className="space-y-3">
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">How it Works</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Pricing</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Trust & Safety</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">For Contractors</Link></li>
          </ul>
        </div>

        <div>
          <h4 className="text-slate-900 dark:text-white font-medium mb-4">Locations</h4>
          <ul className="space-y-3">
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Johannesburg</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Cape Town</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Pretoria</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Durban</Link></li>
          </ul>
        </div>

        <div>
          <h4 className="text-slate-900 dark:text-white font-medium mb-4">Legal</h4>
          <ul className="space-y-3">
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Terms of Service</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Privacy Policy</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Cookie Policy</Link></li>
            <li><Link href="#" className="text-sm text-slate-500 hover:text-slate-900 dark:text-zinc-500 dark:hover:text-white transition-colors">Contact Us</Link></li>
          </ul>
        </div>
      </div>
      
      <div className="max-w-7xl mx-auto border-t border-black/5 dark:border-white/5 pt-8 flex flex-col md:flex-row items-center justify-between gap-4">
        <p className="text-sm text-slate-500 dark:text-zinc-600">
          © {new Date().getFullYear()} Completo. All rights reserved.
        </p>
        <div className="flex bg-black/5 dark:bg-white/5 rounded-full px-4 py-1 border border-black/5 dark:border-white/5 backdrop-blur-xl">
          <span className="text-xs text-slate-600 dark:text-zinc-400 font-medium">Developed by Antigravity Design</span>
        </div>
      </div>
    </footer>
  );
}
