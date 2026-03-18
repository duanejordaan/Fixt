import { NextRequest, NextResponse } from "next/server";
import { tradieLeadSchema } from "@/lib/validation";
import { submitLead } from "@/lib/airtable";

export async function POST(request: NextRequest) {
  try {
    const body = await request.json();
    const parsed = tradieLeadSchema.safeParse(body);

    if (!parsed.success) {
      return NextResponse.json(
        { success: false, errors: parsed.error.flatten().fieldErrors },
        { status: 400 }
      );
    }

    const table = process.env.AIRTABLE_TRADIE_TABLE ?? "TradieLeads";
    const result = await submitLead(table, {
      "Full Name": parsed.data.fullName,
      "Company Name": parsed.data.companyName ?? "",
      Email: parsed.data.email,
      City: parsed.data.city,
      Trade: parsed.data.trade,
      "Wants More Leads": parsed.data.wantsMoreLeads,
      "Wants Secure Payments": parsed.data.wantsSecurePayments,
      "Wants Early Access": parsed.data.wantsEarlyAccess,
      "Submitted At": new Date().toISOString(),
    });

    return NextResponse.json(result);
  } catch {
    return NextResponse.json(
      { success: false, errors: { _form: ["Invalid request"] } },
      { status: 400 }
    );
  }
}
