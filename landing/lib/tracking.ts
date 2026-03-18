declare global {
  interface Window {
    fbq?: (...args: unknown[]) => void;
    ttq?: {
      track: (event: string, data?: Record<string, unknown>) => void;
    };
  }
}

export function trackEvent(eventName: string, data?: Record<string, unknown>) {
  if (typeof window === "undefined") return;

  if (window.fbq) {
    window.fbq("track", eventName, data);
  }

  if (window.ttq) {
    window.ttq.track(eventName, data);
  }
}
