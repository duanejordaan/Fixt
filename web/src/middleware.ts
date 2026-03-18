import { NextResponse } from 'next/server';
import type { NextRequest } from 'next/server';

export function middleware(request: NextRequest) {
  const { pathname } = request.nextUrl;

  // Check for session marker cookie on protected routes.
  // The actual auth token (fixt_token) is an HttpOnly cookie scoped to the
  // API server and is NOT sent to the Next.js server.  Instead, the frontend
  // sets a lightweight fixt_session marker cookie after successful login so
  // the middleware can gate access to protected pages.
  const session = request.cookies.get('fixt_session')?.value;

  // Redirect unauthenticated users from protected routes to login
  if ((pathname.startsWith('/admin') || pathname.startsWith('/app')) && !session) {
    const loginUrl = new URL('/login', request.url);
    loginUrl.searchParams.set('redirect', pathname);
    return NextResponse.redirect(loginUrl);
  }

  return NextResponse.next();
}

export const config = {
  matcher: ['/admin/:path*', '/app/:path*'],
};
