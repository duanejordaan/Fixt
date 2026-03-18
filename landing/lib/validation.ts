import { z } from "zod";
import { CITIES, SERVICES, TRADES } from "./constants";

export const clientLeadSchema = z.object({
  fullName: z.string().min(2, "Please enter your full name"),
  email: z.string().email("Please enter a valid email address"),
  city: z.enum(CITIES, { errorMap: () => ({ message: "Please select your city" }) }),
  service: z.enum(SERVICES, {
    errorMap: () => ({ message: "Please select a service" }),
  }),
  wantsPaymentProtection: z.boolean().default(false),
  wantsEarlyAccess: z.boolean().default(false),
});

export const tradieLeadSchema = z.object({
  fullName: z.string().min(2, "Please enter your full name"),
  companyName: z.string().optional(),
  email: z.string().email("Please enter a valid email address"),
  city: z.enum(CITIES, { errorMap: () => ({ message: "Please select your city" }) }),
  trade: z.enum(TRADES, {
    errorMap: () => ({ message: "Please select your trade" }),
  }),
  wantsMoreLeads: z.boolean().default(false),
  wantsSecurePayments: z.boolean().default(false),
  wantsEarlyAccess: z.boolean().default(false),
});

export type ClientLeadInput = z.infer<typeof clientLeadSchema>;
export type TradieLeadInput = z.infer<typeof tradieLeadSchema>;
