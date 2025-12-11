"use client";

import { useState, useEffect } from "react";
import { CampaignCard } from "./ui/CampaignCard";

interface Campaign {
  id: string;
  name: string;
  status: "active" | "paused" | "draft" | "completed";
  impressions: number;
  clicks: number;
  conversionRate: number;
  budget: number;
  spend: number;
  startDate: string;
  endDate: string;
  targetAudience: string;
  createdBy: string;
  lastModified: string;
}

export function CampaignList() {
  const [campaigns, setCampaigns] = useState<Campaign[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [filter, setFilter] = useState<"all" | "active" | "paused" | "draft">("all");
  const [searchTerm, setSearchTerm] = useState("");

  useEffect(() => {
    // Simulate API call - replace with actual API integration
    const fetchCampaigns = async () => {
      try {
        setIsLoading(true);
        // TODO: Replace with actual API call to /api/campaigns
        await new Promise((resolve) => setTimeout(resolve, 800));
        
        // Mock data - replace with actual API response
        setCampaigns([
          {
            id: "1",
            name: "Summer Sale 2024",
            status: "active",
            impressions: 45230,
            clicks: 1456,
            conversionRate: 3.2,
            budget: 5000,
            spend: 2340,
            startDate: "2024-06-01",
            endDate: "2024-08-31",
            targetAudience: "Young Adults 18-35",
            createdBy: "Sarah Johnson",
            lastModified: "2024-01-15T10:30:00Z",
          },
          {
            id: "2",
            name: "Brand Awareness Q1",
            status: "active",
            impressions: 78900,
            clicks: 2134,
            conversionRate: 2.7,
            budget: 8000,
            spend: 4560,
            startDate: "2024-01-01",
            endDate: "2024-03-31",
            targetAudience: "Business Professionals",
            createdBy: "Mike Chen",
            lastModified: "2024-01-14T15:45:00Z",
          },
          {
            id: "3",
            name: "Holiday Promo",
            status: "paused",
            impressions: 123450,
            clicks: 3876,
            conversionRate: 4.1,
            budget: 12000,
            spend: 8750,
            startDate: "2023-11-15",
            endDate: "2024-01-15",
            targetAudience: "Holiday Shoppers",
            createdBy: "Emily Rodriguez",
            lastModified: "2024-01-10T09:20:00Z",
          },
          {
            id: "4",
            name: "Product Launch - Tech Series",
            status: "draft",
            impressions: 0,
            clicks: 0,
            conversionRate: 0,
            budget: 15000,
            spend: 0,
            startDate: "2024-02-01",
            endDate: "2024-04-30",
            targetAudience: "Tech Enthusiasts",
            createdBy: "David Kim",
            lastModified: "2024-01-13T14:15:00Z",
          },
        ]);
      } catch (error) {
        console.error("Failed to fetch campaigns:", error);
      } finally {
        setIsLoading(false);
      }
    };

    fetchCampaigns();
  }, []);

  const filteredCampaigns = campaigns
    .filter((campaign) => {
      if (filter === "all") return true;
      return campaign.status === filter;
    })
    .filter((campaign) =>
      campaign.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
      campaign.targetAudience.toLowerCase().includes(searchTerm.toLowerCase())
    );

  const getStatusCount = (status: Campaign["status"]) => {
    return campaigns.filter((c) => c.status === status).length;
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <div className="animate-pulse">
          <div className="h-8 bg-gray-300 dark:bg-gray-600 rounded w-1/4 mb-4"></div>
          <div className="space-y-4">
            {[...Array(3)].map((_, i) => (
              <div key={i} className="bg-white dark:bg-gray-800 rounded-lg p-6 h-32"></div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900 dark:text-white">
            Marketing Campaigns
          </h1>
          <p className="mt-2 text-gray-600 dark:text-gray-300">
            Manage and monitor all your marketing campaigns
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
            New Campaign
          </button>
        </div>
      </div>

      {/* Filters and Search */}
      <div className="bg-white dark:bg-gray-800 rounded-lg shadow-sm border border-gray-200 dark:border-gray-700 p-6">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between space-y-4 sm:space-y-0">
          {/* Status Filters */}
          <div className="flex flex-wrap gap-2">
            <button
              onClick={() => setFilter("all")}
              className={`px-3 py-1.5 rounded-full text-sm font-medium transition-colors ${
                filter === "all"
                  ? "bg-blue-100 text-blue-700 dark:bg-blue-900 dark:text-blue-300"
                  : "bg-gray-100 text-gray-700 hover:bg-gray-200 dark:bg-gray-700 dark:text-gray-300 dark:hover:bg-gray-600"
              }`}
            >
              All ({campaigns.length})
            </button>
            <button
              onClick={() => setFilter("active")}
              className={`px-3 py-1.5 rounded-full text-sm font-medium transition-colors ${
                filter === "active"
                  ? "bg-green-100 text-green-700 dark:bg-green-900 dark:text-green-300"
                  : "bg-gray-100 text-gray-700 hover:bg-gray-200 dark:bg-gray-700 dark:text-gray-300 dark:hover:bg-gray-600"
              }`}
            >
              Active ({getStatusCount("active")})
            </button>
            <button
              onClick={() => setFilter("paused")}
              className={`px-3 py-1.5 rounded-full text-sm font-medium transition-colors ${
                filter === "paused"
                  ? "bg-yellow-100 text-yellow-700 dark:bg-yellow-900 dark:text-yellow-300"
                  : "bg-gray-100 text-gray-700 hover:bg-gray-200 dark:bg-gray-700 dark:text-gray-300 dark:hover:bg-gray-600"
              }`}
            >
              Paused ({getStatusCount("paused")})
            </button>
            <button
              onClick={() => setFilter("draft")}
              className={`px-3 py-1.5 rounded-full text-sm font-medium transition-colors ${
                filter === "draft"
                  ? "bg-gray-100 text-gray-700 dark:bg-gray-700 dark:text-gray-300"
                  : "bg-gray-100 text-gray-700 hover:bg-gray-200 dark:bg-gray-700 dark:text-gray-300 dark:hover:bg-gray-600"
              }`}
            >
              Draft ({getStatusCount("draft")})
            </button>
          </div>

          {/* Search */}
          <div className="relative">
            <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
              <svg
                className="h-5 w-5 text-gray-400"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                />
              </svg>
            </div>
            <input
              type="text"
              placeholder="Search campaigns..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="block w-full pl-10 pr-3 py-2 border border-gray-300 dark:border-gray-600 rounded-md leading-5 bg-white dark:bg-gray-700 placeholder-gray-500 dark:placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm"
            />
          </div>
        </div>
      </div>

      {/* Campaign Cards */}
      <div className="space-y-4">
        {filteredCampaigns.length > 0 ? (
          filteredCampaigns.map((campaign) => (
            <CampaignCard key={campaign.id} campaign={campaign} />
          ))
        ) : (
          <div className="text-center py-12 bg-white dark:bg-gray-800 rounded-lg border border-gray-200 dark:border-gray-700">
            <svg
              className="mx-auto h-12 w-12 text-gray-400"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M9 5H7a2 2 0 00-2 2v10a2 2 0 002 2h8a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2"
              />
            </svg>
            <h3 className="mt-2 text-sm font-medium text-gray-900 dark:text-white">
              No campaigns found
            </h3>
            <p className="mt-1 text-sm text-gray-500 dark:text-gray-400">
              {searchTerm || filter !== "all"
                ? "Try adjusting your search or filters"
                : "Get started by creating a new campaign"}
            </p>
          </div>
        )}
      </div>
    </div>
  );
}