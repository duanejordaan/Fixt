import { Header } from "./components/Header";
import { Hero } from "./components/Hero";
import { Features } from "./components/Features";
import { HowItWorks } from "./components/HowItWorks";
import { FinalCta } from "./components/FinalCta";
import { Footer } from "./components/Footer";

export default function AntigravityPage() {
  return (
    <>
      <Header />
      <main className="flex-1 w-full flex flex-col items-center">
        <Hero />
        <Features />
        <HowItWorks />
        <FinalCta />
      </main>
      <Footer />
    </>
  );
}
