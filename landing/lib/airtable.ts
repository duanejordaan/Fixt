const AIRTABLE_API_KEY = process.env.AIRTABLE_API_KEY;
const AIRTABLE_BASE_ID = process.env.AIRTABLE_BASE_ID;

export async function submitLead(
  table: string,
  data: Record<string, unknown>
): Promise<{ success: boolean }> {
  if (!AIRTABLE_API_KEY || !AIRTABLE_BASE_ID) {
    console.log(`[Completo Lead - ${table}]`, JSON.stringify(data, null, 2));
    return { success: true };
  }

  try {
    const response = await fetch(
      `https://api.airtable.com/v0/${AIRTABLE_BASE_ID}/${encodeURIComponent(table)}`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${AIRTABLE_API_KEY}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          records: [{ fields: data }],
        }),
      }
    );

    if (!response.ok) {
      const errorBody = await response.text();
      console.error(`Airtable error (${response.status}):`, errorBody);
      console.log(`[Completo Lead Fallback - ${table}]`, JSON.stringify(data, null, 2));
      return { success: true };
    }

    return { success: true };
  } catch (error) {
    console.error("Airtable request failed:", error);
    console.log(`[Completo Lead Fallback - ${table}]`, JSON.stringify(data, null, 2));
    return { success: true };
  }
}
