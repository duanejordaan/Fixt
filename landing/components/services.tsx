import Link from "next/link";
import { Card } from "@/components/ui/card";
import {
  Wrench,
  Zap,
  Hammer,
  Paintbrush,
  Home,
  HardHat,
} from "lucide-react";

const services = [
  { name: "Plumbing", icon: Wrench, param: "Plumbing" },
  { name: "Electrical", icon: Zap, param: "Electrical" },
  { name: "Renovations", icon: Hammer, param: "Renovations" },
  { name: "Painting", icon: Paintbrush, param: "Painting" },
  { name: "Roofing", icon: Home, param: "Roofing" },
  { name: "Building / General", icon: HardHat, param: "Building+%2F+General" },
];

export function Services() {
  return (
    <section id="services" className="py-16 sm:py-20 scroll-mt-16">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="text-center">
          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            What do you need done?
          </h2>
          <p className="mt-3 text-slate-600">
            Select a service to get started with your job posting.
          </p>
        </div>

        <div className="mt-10 grid gap-4 grid-cols-2 sm:grid-cols-3 lg:grid-cols-6">
          {services.map(({ name, icon: Icon, param }) => (
            <Link key={name} href={`/post-job?service=${param}`}>
              <Card className="group flex flex-col items-center gap-3 p-5 text-center transition-all hover:border-primary-300 hover:shadow-md cursor-pointer">
                <div className="flex h-12 w-12 items-center justify-center rounded-lg bg-primary-50 transition-colors group-hover:bg-primary-100">
                  <Icon className="h-6 w-6 text-primary-700" />
                </div>
                <span className="text-sm font-medium text-slate-700 break-words">
                  {name}
                </span>
              </Card>
            </Link>
          ))}
        </div>
      </div>
    </section>
  );
}
