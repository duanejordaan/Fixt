import { ThemeProvider } from "./components/ThemeProvider";

export default function AntigravityLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div className="min-h-screen bg-white text-slate-900 dark:bg-[#050505] dark:text-white selection:bg-indigo-500/30 font-sans antialiased relative overflow-hidden transition-colors duration-300">
      <ThemeProvider attribute="class" defaultTheme="dark" enableSystem>
        {/* Ambient background glow */}
        <div className="absolute top-[-20%] left-1/2 -translate-x-1/2 w-[800px] h-[600px] bg-indigo-600/10 dark:bg-indigo-600/20 blur-[120px] rounded-full pointer-events-none transition-colors duration-500" />
        <div className="relative z-10 flex flex-col min-h-screen">{children}</div>
      </ThemeProvider>
    </div>
  );
}
