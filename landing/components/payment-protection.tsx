import { Shield, Lock, CheckCircle2, Package } from "lucide-react";

const features = [
  {
    icon: Shield,
    title: "Escrow on every rand",
    description: "Your full payment is held in escrow — never in the contractor's pocket — until you approve each stage.",
  },
  {
    icon: Package,
    title: "Materials you control",
    description: "When contractors need to buy materials upfront, funds are only released from escrow with your sign-off and proof of purchase.",
  },
  {
    icon: Lock,
    title: "Milestone-based releases",
    description: "Payment is released in stages as work progresses. Contractors get guaranteed payment for approved work.",
  },
  {
    icon: CheckCircle2,
    title: "Dispute resolution",
    description: "If something goes wrong, we step in to mediate and protect your interests.",
  },
];

export function PaymentProtection() {
  return (
    <section className="bg-primary-900 text-white py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="max-w-2xl mx-auto text-center">
          <div className="inline-flex items-center gap-2 rounded-full bg-accent-600/20 px-4 py-1.5 text-sm font-medium text-accent-300 mb-6">
            <Shield className="h-4 w-4" />
            Payment Protection
          </div>

          <h2 className="text-2xl font-bold sm:text-3xl lg:text-4xl">
            Your money is protected at every stage — from materials to completion.
          </h2>
          <p className="mt-4 text-primary-300 leading-relaxed">
            Designed to protect both sides. Even when contractors need to
            purchase materials upfront, your funds stay in escrow until you
            approve each phase. No blind deposits. You stay in control.
          </p>
        </div>

        <div className="mt-12 grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
          {features.map(({ icon: Icon, title, description }) => (
            <div
              key={title}
              className="flex flex-col rounded-xl border border-primary-700 bg-primary-800/50 p-6 text-center"
            >
              <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-accent-600/20">
                <Icon className="h-6 w-6 text-accent-400" />
              </div>
              <h3 className="mt-4 font-semibold text-white">{title}</h3>
              <p className="mt-2 flex-1 text-sm leading-relaxed text-primary-300 break-words">
                {description}
              </p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
