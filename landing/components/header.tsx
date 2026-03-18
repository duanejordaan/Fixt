"use client";

import Link from "next/link";
import Image from "next/image";
import { useState } from "react";
import { Menu, X } from "lucide-react";
import { Button } from "@/components/ui/button";

export function Header() {
  const [mobileOpen, setMobileOpen] = useState(false);

  return (
    <header className="sticky top-0 z-50 border-b border-slate-200 bg-white/95 backdrop-blur supports-[backdrop-filter]:bg-white/80">
      <div className="mx-auto flex max-w-6xl items-center justify-between px-4 py-3 sm:px-6">
        <Link href="/" className="flex-shrink-0">
          <Image
            src="/logo.png"
            alt="Completo"
            width={428}
            height={68}
            className="h-7 w-auto sm:h-9 transition-all"
            priority
          />
        </Link>

        <nav className="hidden items-center gap-6 md:flex">
          <Link
            href="#how-it-works"
            className="text-sm font-medium text-slate-600 hover:text-primary-800 transition-colors"
          >
            How It Works
          </Link>
          <Link
            href="#services"
            className="text-sm font-medium text-slate-600 hover:text-primary-800 transition-colors"
          >
            Services
          </Link>
          <Link href="/post-job">
            <Button size="sm">Post a Job</Button>
          </Link>
        </nav>

        <button
          className="md:hidden p-2 text-slate-600"
          onClick={() => setMobileOpen(!mobileOpen)}
          aria-label="Toggle menu"
        >
          {mobileOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
        </button>
      </div>

      {mobileOpen && (
        <div className="border-t border-slate-200 bg-white px-4 py-4 md:hidden">
          <nav className="flex flex-col gap-3">
            <Link
              href="#how-it-works"
              className="text-sm font-medium text-slate-600 hover:text-primary-800"
              onClick={() => setMobileOpen(false)}
            >
              How It Works
            </Link>
            <Link
              href="#services"
              className="text-sm font-medium text-slate-600 hover:text-primary-800"
              onClick={() => setMobileOpen(false)}
            >
              Services
            </Link>
            <Link href="/post-job" onClick={() => setMobileOpen(false)}>
              <Button size="sm" className="w-full">
                Post a Job
              </Button>
            </Link>
          </nav>
        </div>
      )}
    </header>
  );
}
