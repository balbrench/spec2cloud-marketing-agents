"use client";

import { useState, useEffect } from "react";
import { StatsCard } from "./ui/StatsCard";
import { ChartCard } from "./ui/ChartCard";

interface DashboardStats {
  totalCampaigns: number;
  activeCampaigns: number;
  totalImpressions: number;
  conversionRate: number;
}

export function CampaignDashboard() {
  const [stats, setStats] = useState<DashboardStats>({
    totalCampaigns: 0,
    activeCampaigns: 0,
    totalImpressions: 0,
    conversionRate: 0,
  });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    // Simulate API call - replace with actual API integration
    const fetchDashboardData = async () => {
      try {
        setIsLoading(true);
        // TODO: Replace with actual API call to /api/campaigns/stats
        await new Promise((resolve) => setTimeout(resolve, 1000));
        
        // Mock data - replace with actual API response
        setStats({
          totalCampaigns: 24,
          activeCampaigns: 8,
          totalImpressions: 145032,
          conversionRate: 3.2,
        });
      } catch (error) {
        console.error("Failed to fetch dashboard data:", error);
      } finally {
        setIsLoading(false);
      }
    };

    fetchDashboardData();
  }, []);

  if (isLoading) {
    return (
      <div className="space-y-6">
        <div className="animate-pulse">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            {[...Array(4)].map((_, i) => (
              <div key={i} className="bg-white dark:bg-gray-800 rounded-lg p-6">
                <div className="h-4 bg-gray-300 dark:bg-gray-600 rounded w-3/4 mb-2"></div>
                <div className="h-8 bg-gray-300 dark:bg-gray-600 rounded w-1/2"></div>
              </div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900 dark:text-white">
            Campaign Dashboard
          </h1>
          <p className="mt-2 text-gray-600 dark:text-gray-300">
            Monitor your marketing campaigns and track performance metrics
          </p>
        </div>
        <div className="mt-4 sm:mt-0">
          <button className="inline-flex items-center px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-colors">
            <svg
              className="-ml-1 mr-2 h-5 w-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M12 4v16m8-8H4"
              />
            </svg>
            Create Campaign
          </button>
        </div>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <StatsCard
          title="Total Campaigns"
          value={stats.totalCampaigns.toString()}
          change="+12%"
          changeType="positive"
          icon="campaigns"
        />
        <StatsCard
          title="Active Campaigns"
          value={stats.activeCampaigns.toString()}
          change="+3"
          changeType="positive"
          icon="active"
        />
        <StatsCard
          title="Total Impressions"
          value={stats.totalImpressions.toLocaleString()}
          change="+24%"
          changeType="positive"
          icon="impressions"
        />
        <StatsCard
          title="Conversion Rate"
          value={`${stats.conversionRate}%`}
          change="+0.3%"
          changeType="positive"
          icon="conversion"
        />
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <ChartCard
          title="Campaign Performance"
          description="Track impressions and conversions over time"
        />
        <ChartCard
          title="Audience Engagement"
          description="Monitor engagement metrics across campaigns"
        />
      </div>

      {/* Recent Activity */}
      <div className="bg-white dark:bg-gray-800 rounded-lg shadow-sm border border-gray-200 dark:border-gray-700">
        <div className="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
          <h3 className="text-lg font-semibold text-gray-900 dark:text-white">
            Recent Activity
          </h3>
        </div>
        <div className="p-6">
          <div className="space-y-4">
            {[
              {
                action: "Campaign 'Summer Sale 2024' was created",
                time: "2 minutes ago",
                type: "create",
              },
              {
                action: "Campaign 'Brand Awareness Q1' performance updated",
                time: "15 minutes ago",
                type: "update",
              },
              {
                action: "New audience segment 'Tech Enthusiasts' added",
                time: "1 hour ago",
                type: "create",
              },
              {
                action: "Campaign 'Holiday Promo' reached 100k impressions",
                time: "3 hours ago",
                type: "milestone",
              },
            ].map((activity, index) => (
              <div key={index} className="flex items-start space-x-3">
                <div
                  className={`flex-shrink-0 w-2 h-2 rounded-full mt-2 ${
                    activity.type === "create"
                      ? "bg-green-500"
                      : activity.type === "update"
                      ? "bg-blue-500"
                      : "bg-purple-500"
                  }`}
                />
                <div className="flex-1 min-w-0">
                  <p className="text-sm text-gray-900 dark:text-white">
                    {activity.action}
                  </p>
                  <p className="text-xs text-gray-500 dark:text-gray-400">
                    {activity.time}
                  </p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}