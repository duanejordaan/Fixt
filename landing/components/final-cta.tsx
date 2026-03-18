import Link from "next/link";
import { Button } from "@/components/ui/button";

export function FinalCta() {
  return (
    <section className="bg-gradient-to-r from-primary-800 to-primary-900 py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6 text-center">
        <h2 className="text-2xl font-bold text-white sm:text-3xl">
          Ready to find a trusted contractor?
        </h2>
        <p className="mt-3 text-primary-300 max-w-md mx-auto">
          Post your job in 60 seconds. Get matched with verified contractors.
          Pay in stages — you approve every step.
        </p>
        <div className="mt-8">
          <Link href="/post-job">
            <Button size="lg">Post a Job</Button>
          </Link>
        </div>
      </div>
    </section>
  );
}
