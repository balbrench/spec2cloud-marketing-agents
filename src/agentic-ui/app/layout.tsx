import type { Metadata } from "next";
import { Inter } from "next/font/google";
import { CopilotKit } from "@copilotkit/react-core";
import "@copilotkit/react-ui/styles.css";
import "./globals.css";

const inter = Inter({ subsets: ["latin"] });

export const metadata: Metadata = {
  title: "Marketing Campaign AI - Spec2Cloud",
  description: "AI-powered marketing campaign automation and content generation platform",
  keywords: ["marketing", "AI", "campaigns", "automation", "content generation"],
  authors: [{ name: "Spec2Cloud Team" }],
  viewport: "width=device-width, initial-scale=1",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en" className={inter.className}>
      <body className="antialiased">
        <CopilotKit 
          runtimeUrl="/api/copilotkit"
          agent="marketing_campaign_agent"
        >
          <div id="root">
            {children}
          </div>
        </CopilotKit>
      </body>
    </html>
  );
}