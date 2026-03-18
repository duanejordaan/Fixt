import { Card } from "@/components/ui/card";
import {
  Zap,
  Droplets,
  Hammer,
  Sparkles,
  Quote,
  ShieldCheck,
} from "lucide-react";

const stories = [
  {
    icon: Zap,
    trade: "The Electrician",
    iconBg: "bg-red-50",
    iconColor: "text-red-500",
    borderColor: "border-red-100",
    paragraphs: [
      `I needed my whole house rewired. The electrician quoted, I paid R52,000 as a 50% deposit — like you're told to. He showed up with a different labourer every day. None of them knew the plan. After doing maybe 10% of the work, he demanded the full amount upfront.`,
      `When I refused, he swore at me, sent me threatening WhatsApp messages, and refused to set foot on site unless I paid everything upfront. He was also supposed to issue the Certificate of Compliance — which can't be done until the job is actually finished. So not only was the work incomplete, I was left with no COC, no recourse, and an unfinished electrical system.`,
      `Then I hired a second electrician. Same thing happened again.`,
    ],
    highlight: "Two electricians. R100,000 in deposits. Zero completed work. Zero certificates.",
  },
  {
    icon: Droplets,
    trade: "The Plumber",
    iconBg: "bg-red-50",
    iconColor: "text-red-500",
    borderColor: "border-red-100",
    paragraphs: [
      `By the time I needed a plumber, I was desperate — and they knew it. The quote came in at more than double what others charge. But I was mid-build, couldn't afford more delays, so I paid it.`,
    ],
    highlight: "That's the trap: when you're already in trouble, you overpay just to keep moving.",
  },
  {
    icon: Hammer,
    trade: "The Builder",
    iconBg: "bg-red-50",
    iconColor: "text-red-500",
    borderColor: "border-red-100",
    paragraphs: [
      `I hired a building contractor to demolish and rebuild part of my house — three bedrooms, three bathrooms. He quoted, we accepted.`,
      `From day one, every phase was a fight. He invoiced extra for every little thing. His original quote conveniently left out work he knew would be needed. As someone who doesn't know the building industry inside out, you trust the quote. Contractors know this. They know you'll accept the price, and they know they'll double it with extras once you're committed. And if you don't pay, they don't show up.`,
      `Then one Sunday afternoon, my 11-year-old daughter pulled a brick out of a newly built wall — with her hands.`,
      `When I confronted the builder about the mortar, he assured me everything was fine. It wasn't. We had to fire him, break down every wall he'd built — up to window height — and start from scratch with a new builder.`,
    ],
    highlight: "Money down the drain. Months wasted. A wall my child could dismantle.",
  },
  {
    icon: Sparkles,
    trade: "The Cupboard Company",
    iconBg: "bg-success-50",
    iconColor: "text-success-600",
    borderColor: "border-success-200",
    paragraphs: [
      `But not every experience was a disaster.`,
      `When we needed built-in cupboards for the bedrooms and a TV room unit, we got four quotes. The company we chose was exceptional — they provided full 3D renderings of what to expect before a single board was cut. Installation started on time, finished on time, and came in at exactly the quoted amount. No extras. No drama. No stress.`,
      `It was a wonderful experience. But here's the thing — we got lucky.`,
    ],
    highlight:
      "How would you know, before handing over your money, that you're choosing the right contractor?",
  },
];

export function FounderStory() {
  return (
    <section className="py-16 sm:py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <div className="mx-auto max-w-2xl text-center">
          <div className="inline-flex items-center gap-2 rounded-full bg-primary-100 px-4 py-1.5 text-sm font-medium text-primary-800 mb-6">
            <Quote className="h-4 w-4" />
            Founder&apos;s Story
          </div>

          <h2 className="text-2xl font-bold text-slate-900 sm:text-3xl lg:text-4xl">
            We built Completo because this happened to me.
          </h2>
          <p className="mt-4 text-slate-600 leading-relaxed">
            These aren&apos;t hypothetical scenarios. This is what I went through
            building my own home.
          </p>
        </div>

        <div className="mt-12 flex flex-col gap-6">
          {stories.map(
            ({
              icon: Icon,
              trade,
              iconBg,
              iconColor,
              borderColor,
              paragraphs,
              highlight,
            }) => (
              <Card key={trade} className={`${borderColor}`}>
                <div className="flex items-start gap-4">
                  <div
                    className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-lg ${iconBg}`}
                  >
                    <Icon className={`h-5 w-5 ${iconColor}`} />
                  </div>
                  <div className="min-w-0 flex-1">
                    <h3 className="text-lg font-semibold text-slate-900">
                      {trade}
                    </h3>
                    <div className="mt-3 space-y-3">
                      {paragraphs.map((text, i) => (
                        <p
                          key={i}
                          className="text-sm leading-relaxed text-slate-600 sm:text-base"
                        >
                          {text}
                        </p>
                      ))}
                    </div>
                    <p className="mt-4 text-sm font-semibold text-slate-900 sm:text-base">
                      {highlight}
                    </p>
                  </div>
                </div>
              </Card>
            )
          )}
        </div>

        <div className="mx-auto mt-12 max-w-2xl rounded-xl bg-primary-900 p-6 text-center sm:p-8">
          <ShieldCheck className="mx-auto h-8 w-8 text-accent-400" />
          <p className="mt-4 text-base leading-relaxed text-primary-100 sm:text-lg">
            I started Completo because luck shouldn&apos;t be the strategy. Your
            contractor should be verified. Your reviews should be real. And your
            money should be protected at every stage — from material purchases
            to final sign-off.
          </p>
        </div>
      </div>
    </section>
  );
}
