# Completo — Validation Landing Page

A standalone Next.js landing page for [completo.co.za](https://completo.co.za), designed as a fake-door test to measure demand for a trusted contractor platform with payment protection in South Africa.

**This is a validation page, not the product.** It collects leads via forms and stores them in Airtable (with console.log fallback).

## Prerequisites

- Node.js 18+
- npm

## Setup

```bash
# Install dependencies
npm install

# Copy environment template
cp .env.example .env.local

# Edit .env.local with your values (optional — works without Airtable)
```

## Run

```bash
npm run dev
```

Open [http://localhost:3000](http://localhost:3000).

## Configure Airtable (optional)

1. Create an [Airtable](https://airtable.com) account
2. Create a new base with two tables: `ClientLeads` and `TradieLeads`
3. Generate a [Personal Access Token](https://airtable.com/create/tokens) with `data.records:write` scope
4. Add these to `.env.local`:

```
AIRTABLE_API_KEY=pat_xxxxx
AIRTABLE_BASE_ID=appXXXXXXXXXXXXXX
AIRTABLE_CLIENT_TABLE=ClientLeads
AIRTABLE_TRADIE_TABLE=TradieLeads
```

Without Airtable configured, leads are logged to the server console as JSON.

## Configure Tracking Pixels (optional)

Add your pixel IDs to `.env.local`:

```
NEXT_PUBLIC_META_PIXEL_ID=your_meta_pixel_id
NEXT_PUBLIC_TIKTOK_PIXEL_ID=your_tiktok_pixel_id
```

Leave empty to disable pixels (recommended for local dev).

## Manual Test Checklist

1. Visit `/` — landing page loads with all sections
2. Click "Post a Job" — navigates to `/post-job`
3. Click a service card — navigates to `/post-job?service=Plumbing` (pre-selected)
4. Submit the client form — check server console for lead JSON
5. Verify redirect to `/thanks?type=client`
6. Visit `/join-as-tradie` — submit tradie form
7. Verify redirect to `/thanks?type=tradie`
8. Test mobile responsiveness (resize browser or use DevTools)

## Deployment

Recommended: Deploy to [Vercel](https://vercel.com) and point `completo.co.za` DNS.

```bash
npx vercel
```

Set environment variables in the Vercel dashboard.

## Tech Stack

- Next.js 14 (App Router)
- TypeScript
- Tailwind CSS v4
- React Hook Form + Zod
- Lucide React icons
