export interface ClientLead {
  fullName: string;
  email: string;
  city: string;
  service: string;
  wantsPaymentProtection: boolean;
  wantsEarlyAccess: boolean;
}

export interface TradieLead {
  fullName: string;
  email: string;
  city: string;
  trade: string;
  wantsMoreLeads: boolean;
  wantsSecurePayments: boolean;
  wantsEarlyAccess: boolean;
}
