import { PainPointsA } from "@/components/pain-points-a";
import { PainPointsB } from "@/components/pain-points-b";
import { PainPointsC } from "@/components/pain-points-c";
import { PainPoints } from "@/components/pain-points";

export default function Preview() {
  return (
    <div>
      <div className="bg-primary-950 py-6 text-center">
        <h1 className="text-2xl font-bold text-white">
          Pain Points Section — Compare Options
        </h1>
        <p className="mt-1 text-sm text-slate-300">
          Scroll down to see all 4 versions (current + 3 new)
        </p>
      </div>

      <div className="border-b-4 border-dashed border-primary-500 bg-primary-50 py-3 text-center text-sm font-semibold text-primary-700">
        CURRENT (Original)
      </div>
      <PainPoints />

      <div className="border-b-4 border-dashed border-primary-500 bg-primary-50 py-3 text-center text-sm font-semibold text-primary-700">
        OPTION A — Dark Editorial
      </div>
      <PainPointsA />

      <div className="border-b-4 border-dashed border-primary-500 bg-primary-50 py-3 text-center text-sm font-semibold text-primary-700">
        OPTION B — Split Layout with Accent Borders
      </div>
      <PainPointsB />

      <div className="border-b-4 border-dashed border-primary-500 bg-primary-50 py-3 text-center text-sm font-semibold text-primary-700">
        OPTION C — Bento Grid with Stats
      </div>
      <PainPointsC />
    </div>
  );
}
