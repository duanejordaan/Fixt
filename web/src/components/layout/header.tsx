'use client';

import Link from 'next/link';
import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Sheet, SheetContent, SheetTrigger } from '@/components/ui/sheet';
import { Menu, X } from 'lucide-react';
import { useAuth } from '@/contexts/auth-context';

interface HeaderProps {
  transparent?: boolean;
}

export function Header({ transparent = false }: HeaderProps) {
  const [isOpen, setIsOpen] = useState(false);
  const { isAuthenticated, user } = useAuth();

  const navLinks = [
    { href: '/', label: 'Home' },
    { href: '/#how-it-works', label: 'How It Works' },
    { href: '/#services', label: 'Services' },
    { href: '/#about', label: 'About Us' },
  ];

  const bgClass = transparent
    ? 'bg-transparent'
    : 'bg-white/95 backdrop-blur-sm shadow-sm';

  const textClass = transparent ? 'text-white' : 'text-gray-900';

  return (
    <header className={`fixed top-0 left-0 right-0 z-50 ${bgClass}`}>
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="flex h-16 items-center justify-between lg:h-20">
          {/* Logo */}
          <Link href="/" className="flex items-center gap-2">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-white">
              <span className="text-xl font-bold text-blue-600">F</span>
            </div>
            <span className={`text-xl font-bold ${transparent ? 'text-white' : 'text-gray-900'}`}>
              Fixt
            </span>
          </Link>

          {/* Desktop Navigation */}
          <nav className="hidden lg:flex lg:items-center lg:gap-8">
            {navLinks.map((link) => (
              <Link
                key={link.href}
                href={link.href}
                className={`text-sm font-medium transition-colors hover:text-blue-400 ${textClass}`}
              >
                {link.label}
              </Link>
            ))}
          </nav>

          {/* Desktop CTA */}
          <div className="hidden lg:flex lg:items-center lg:gap-4">
            {isAuthenticated ? (
              <Link href="/app/dashboard">
                <Button variant={transparent ? 'outline' : 'default'} className={transparent ? 'border-white text-white hover:bg-white hover:text-blue-600' : ''}>
                  Dashboard
                </Button>
              </Link>
            ) : (
              <>
                <Link href="/login">
                  <Button variant="ghost" className={transparent ? 'text-white hover:bg-white/10' : ''}>
                    Log In
                  </Button>
                </Link>
                <Link href="/register?role=Tradie">
                  <Button variant={transparent ? 'outline' : 'default'} className={transparent ? 'border-white text-white hover:bg-white hover:text-blue-600' : ''}>
                    Become a Tradie
                  </Button>
                </Link>
              </>
            )}
          </div>

          {/* Mobile Menu */}
          <Sheet open={isOpen} onOpenChange={setIsOpen}>
            <SheetTrigger asChild className="lg:hidden">
              <Button variant="ghost" size="icon" className={transparent ? 'text-white' : ''}>
                <Menu className="h-6 w-6" />
                <span className="sr-only">Open menu</span>
              </Button>
            </SheetTrigger>
            <SheetContent side="right" className="w-full max-w-xs">
              <div className="flex flex-col gap-6 pt-6">
                <nav className="flex flex-col gap-4">
                  {navLinks.map((link) => (
                    <Link
                      key={link.href}
                      href={link.href}
                      onClick={() => setIsOpen(false)}
                      className="text-lg font-medium text-gray-900 transition-colors hover:text-blue-600"
                    >
                      {link.label}
                    </Link>
                  ))}
                </nav>
                <div className="flex flex-col gap-3 border-t pt-6">
                  {isAuthenticated ? (
                    <Link href="/app/dashboard" onClick={() => setIsOpen(false)}>
                      <Button className="w-full">Dashboard</Button>
                    </Link>
                  ) : (
                    <>
                      <Link href="/login" onClick={() => setIsOpen(false)}>
                        <Button variant="outline" className="w-full">
                          Log In
                        </Button>
                      </Link>
                      <Link href="/register?role=Tradie" onClick={() => setIsOpen(false)}>
                        <Button className="w-full">Become a Tradie</Button>
                      </Link>
                    </>
                  )}
                </div>
              </div>
            </SheetContent>
          </Sheet>
        </div>
      </div>
    </header>
  );
}
