import { NextRequest, NextResponse } from "next/server";
import { clientLeadSchema } from "@/lib/validation";
import { submitLead } from "@/lib/airtable";

export async function POST(request: NextRequest) {
  try {
    const body = await request.json();
    const parsed = clientLeadSchema.safeParse(body);

    if (!parsed.success) {
      return NextResponse.json(
        { success: false, errors: parsed.error.flatten().fieldErrors },
        { status: 400 }
      );
    }

    const table = process.env.AIRTABLE_CLIENT_TABLE ?? "ClientLeads";
    const result = await submitLead(table, {
      "Full Name": parsed.data.fullName,
      Email: parsed.data.email,
      City: parsed.data.city,
      Service: parsed.data.service,
      "Wants Payment Protection": parsed.data.wantsPaymentProtection,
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
