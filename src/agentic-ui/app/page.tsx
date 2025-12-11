"use client";

import { useState } from "react";
import { CopilotSidebar } from "@copilotkit/react-ui";
import { Header } from "@/components/Header";
import { CampaignDashboard } from "@/components/CampaignDashboard";
import { CampaignList } from "@/components/CampaignList";

export default function HomePage() {
  const [activeView, setActiveView] = useState<"dashboard" | "campaigns">("dashboard");

  return (
    <CopilotSidebar
      defaultOpen={false}
      labels={{
        title: "Marketing AI Assistant",
        initial: "Hi! 🚀 I'm your Marketing AI Assistant. I can help you create campaigns, generate content, and analyze performance. What would you like to work on today?",
        placeholder: "Ask about campaigns, content creation, or analytics...",
      }}
      instructions="You are a Marketing AI Assistant specialized in campaign management, content generation, and marketing analytics. Help users create effective marketing campaigns, generate compelling content, analyze campaign performance, and provide strategic marketing insights. Be proactive in suggesting campaign improvements and creative ideas."
    >
      <div className="min-h-screen bg-gray-50 dark:bg-gray-900">
        <Header activeView={activeView} setActiveView={setActiveView} />
        
        <main className="container mx-auto px-4 py-8">
          {activeView === "dashboard" ? (
            <CampaignDashboard />
          ) : (
            <CampaignList />
          )}
        </main>
      </div>
    </CopilotSidebar>
  );
}