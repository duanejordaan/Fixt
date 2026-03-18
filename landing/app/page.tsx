import { Header } from "@/components/header";
import { Hero } from "@/components/hero";
import { PainPoints } from "@/components/pain-points";
import { FounderStory } from "@/components/founder-story";
import { HowItWorks } from "@/components/how-it-works";
import { PaymentProtection } from "@/components/payment-protection";
import { Services } from "@/components/services";
import { MarketSection } from "@/components/market-section";
import { TradieSection } from "@/components/tradie-section";
import { FinalCta } from "@/components/final-cta";
import { Footer } from "@/components/footer";

export default function Home() {
  return (
    <>
      <Header />
      <main className="flex-1">
        <Hero />
        <PainPoints />
        <FounderStory />
        <HowItWorks />
        <PaymentProtection />
        <Services />
        <MarketSection />
        <TradieSection />
        <FinalCta />
      </main>
      <Footer />
    </>
  );
}
