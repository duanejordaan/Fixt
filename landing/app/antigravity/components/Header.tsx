"use client";

import Link from "next/link";
import Image from "next/image";
import { useState, useEffect } from "react";
import { Menu, X } from "lucide-react";
import { ThemeToggle } from "./ThemeToggle";

export function Header() {
  const [mobileOpen, setMobileOpen] = useState(false);
  const [scrolled, setScrolled] = useState(false);

  useEffect(() => {
    const handleScroll = () => {
      setScrolled(window.scrollY > 20);
    };
    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  return (
    <header
      className={`fixed top-0 w-full z-50 transition-all duration-300 border-b border-black/5 dark:border-white/5 ${
        scrolled
          ? "bg-white/70 dark:bg-black/40 backdrop-blur-xl py-3 shadow-[0_4px_30px_rgba(0,0,0,0.05)] dark:shadow-[0_4px_30px_rgba(0,0,0,0.1)]"
          : "bg-transparent py-5"
      }`}
    >
      <div className="mx-auto flex max-w-7xl items-center justify-between px-6 sm:px-8">
        <Link href="/antigravity" className="flex-shrink-0">
          <Image
            src="/logo.png"
            alt="Completo"
            width={428}
            height={68}
            className={`w-auto transition-all duration-300 ${
              scrolled
                ? "h-7 sm:h-8 dark:brightness-0 dark:invert"
                : "h-8 sm:h-10 brightness-0 invert"
            }`}
            priority
          />
        </Link>

        <nav className="hidden items-center gap-8 md:flex">
          {["Features", "How it Works", "Contractors", "Pricing"].map((item) => (
            <Link
              key={item}
              href={`#${item.toLowerCase().replace(/ /g, "-")}`}
              className="text-sm tracking-wide text-zinc-600 hover:text-zinc-900 dark:text-zinc-400 dark:hover:text-white transition-colors relative after:absolute after:bottom-[-4px] after:left-0 after:h-[2px] after:w-0 after:bg-zinc-900 dark:after:bg-white after:transition-all hover:after:w-full"
            >
              {item}
            </Link>
          ))}
          <div className="flex items-center gap-4 border-l border-zinc-200 dark:border-zinc-800 pl-4">
            <ThemeToggle />
            <Link href="#post-job">
              <div className="relative inline-flex h-10 overflow-hidden rounded-full p-[1px] focus:outline-none focus:ring-2 focus:ring-zinc-400 focus:ring-offset-2 focus:ring-offset-white dark:focus:ring-offset-black">
                <span className="absolute inset-[-1000%] animate-[spin_2s_linear_infinite] bg-[conic-gradient(from_90deg_at_50%_50%,#393BB2_0%,#E2CBFF_50%,#393BB2_100%)] dark:bg-[conic-gradient(from_90deg_at_50%_50%,#E2CBFF_0%,#393BB2_50%,#E2CBFF_100%)]" />
                <span className="inline-flex h-full w-full cursor-pointer items-center justify-center rounded-full bg-white dark:bg-black px-6 py-1 text-sm font-medium text-slate-900 dark:text-white backdrop-blur-3xl transition-all hover:bg-zinc-50 dark:hover:bg-black/80">
                  Post a Job
                </span>
              </div>
            </Link>
          </div>
        </nav>

        <div className="md:hidden flex items-center gap-4">
          <ThemeToggle />
          <button
            className="p-2 text-zinc-600 hover:text-zinc-900 dark:text-zinc-400 dark:hover:text-white transition-colors"
            onClick={() => setMobileOpen(!mobileOpen)}
            aria-label="Toggle menu"
          >
            {mobileOpen ? <X className="h-6 w-6" /> : <Menu className="h-6 w-6" />}
          </button>
        </div>
      </div>

      {mobileOpen && (
        <div className="md:hidden absolute top-full left-0 w-full bg-white/95 dark:bg-black/95 backdrop-blur-xl border-b border-black/5 dark:border-white/5 px-6 py-6 flex flex-col gap-6">
          {["Features", "How it Works", "Contractors", "Pricing"].map((item) => (
            <Link
              key={item}
              href={`#${item.toLowerCase().replace(/ /g, "-")}`}
              className="text-lg font-medium text-zinc-700 hover:text-zinc-900 dark:text-zinc-300 dark:hover:text-white transition-colors"
              onClick={() => setMobileOpen(false)}
            >
              {item}
            </Link>
          ))}
          <Link href="#post-job" onClick={() => setMobileOpen(false)}>
            <button className="w-full rounded-xl bg-slate-900 dark:bg-white text-white dark:text-black py-3 font-medium hover:bg-slate-800 dark:hover:bg-zinc-100 transition-colors">
              Post a Job
            </button>
          </Link>
        </div>
      )}
    </header>
  );
}
