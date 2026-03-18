export const CITIES = [
  "Johannesburg",
  "Pretoria",
  "Cape Town",
  "Durban",
  "Other",
] as const;

export const SERVICES = [
  "Plumbing",
  "Electrical",
  "Renovations",
  "Painting",
  "Roofing",
  "Building / General",
] as const;

export const TRADES = [
  "Plumber",
  "Electrician",
  "Builder",
  "Painter",
  "Roofer",
  "Renovation Specialist",
  "Handyman",
  "Other",
] as const;

export type City = (typeof CITIES)[number];
export type Service = (typeof SERVICES)[number];
export type Trade = (typeof TRADES)[number];
