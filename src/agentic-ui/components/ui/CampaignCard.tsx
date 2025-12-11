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

interface CampaignCardProps {
  campaign: Campaign;
}

const getStatusColor = (status: Campaign["status"]) => {
  switch (status) {
    case "active":
      return "bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-300";
    case "paused":
      return "bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-300";
    case "draft":
      return "bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-300";
    case "completed":
      return "bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-300";
    default:
      return "bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-300";
  }
};

const getStatusIcon = (status: Campaign["status"]) => {
  switch (status) {
    case "active":
      return (
        <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse"></div>
      );
    case "paused":
      return (
        <div className="w-2 h-2 bg-yellow-500 rounded-full"></div>
      );
    case "draft":
      return (
        <div className="w-2 h-2 bg-gray-500 rounded-full"></div>
      );
    case "completed":
      return (
        <div className="w-2 h-2 bg-blue-500 rounded-full"></div>
      );
    default:
      return (
        <div className="w-2 h-2 bg-gray-500 rounded-full"></div>
      );
  }
};

const formatCurrency = (amount: number) => {
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    minimumFractionDigits: 0,
  }).format(amount);
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString("en-US", {
    month: "short",
    day: "numeric",
    year: "numeric",
  });
};

const formatNumber = (num: number) => {
  if (num >= 1000000) {
    return (num / 1000000).toFixed(1) + "M";
  }
  if (num >= 1000) {
    return (num / 1000).toFixed(1) + "K";
  }
  return num.toLocaleString();
};

export function CampaignCard({ campaign }: CampaignCardProps) {
  const ctr = campaign.impressions > 0 ? ((campaign.clicks / campaign.impressions) * 100).toFixed(2) : "0.00";
  const spendPercentage = campaign.budget > 0 ? (campaign.spend / campaign.budget) * 100 : 0;

  return (
    <div className="bg-white dark:bg-gray-800 rounded-lg shadow-sm border border-gray-200 dark:border-gray-700 p-6 hover:shadow-md transition-shadow">
      <div className="flex items-start justify-between">
        <div className="flex-1 min-w-0">
          {/* Campaign Header */}
          <div className="flex items-center space-x-3 mb-3">
            <h3 className="text-lg font-semibold text-gray-900 dark:text-white truncate">
              {campaign.name}
            </h3>
            <div className="flex items-center space-x-2">
              {getStatusIcon(campaign.status)}
              <span
                className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${getStatusColor(
                  campaign.status
                )}`}
              >
                {campaign.status.charAt(0).toUpperCase() + campaign.status.slice(1)}
              </span>
            </div>
          </div>

          {/* Campaign Details */}
          <div className="grid grid-cols-2 lg:grid-cols-4 gap-4 mb-4">
            <div>
              <p className="text-xs text-gray-500 dark:text-gray-400">Impressions</p>
              <p className="text-sm font-semibold text-gray-900 dark:text-white">
                {formatNumber(campaign.impressions)}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500 dark:text-gray-400">Clicks</p>
              <p className="text-sm font-semibold text-gray-900 dark:text-white">
                {formatNumber(campaign.clicks)}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500 dark:text-gray-400">CTR</p>
              <p className="text-sm font-semibold text-gray-900 dark:text-white">
                {ctr}%
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500 dark:text-gray-400">Conversion Rate</p>
              <p className="text-sm font-semibold text-gray-900 dark:text-white">
                {campaign.conversionRate}%
              </p>
            </div>
          </div>

          {/* Budget Progress */}
          <div className="mb-4">
            <div className="flex justify-between items-center mb-1">
              <span className="text-xs text-gray-500 dark:text-gray-400">Budget</span>
              <span className="text-xs text-gray-900 dark:text-white">
                {formatCurrency(campaign.spend)} / {formatCurrency(campaign.budget)}
              </span>
            </div>
            <div className="w-full bg-gray-200 dark:bg-gray-700 rounded-full h-2">
              <div
                className="bg-blue-600 h-2 rounded-full transition-all duration-300"
                style={{ width: `${Math.min(spendPercentage, 100)}%` }}
              ></div>
            </div>
            <div className="text-xs text-gray-500 dark:text-gray-400 mt-1">
              {spendPercentage.toFixed(1)}% spent
            </div>
          </div>

          {/* Campaign Info */}
          <div className="flex flex-wrap items-center gap-4 text-xs text-gray-500 dark:text-gray-400">
            <div className="flex items-center">
              <svg className="w-3 h-3 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                />
              </svg>
              {campaign.targetAudience}
            </div>
            <div className="flex items-center">
              <svg className="w-3 h-3 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M8 7V3a4 4 0 118 0v4m-4 6v6m-4-6h8m-8 0H3a1 1 0 00-1 1v3a1 1 0 001 1h1m0-5h16v5a1 1 0 01-1 1H4a1 1 0 01-1-1v-3z"
                />
              </svg>
              {formatDate(campaign.startDate)} - {formatDate(campaign.endDate)}
            </div>
            <div className="flex items-center">
              <svg className="w-3 h-3 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"
                />
              </svg>
              {campaign.createdBy}
            </div>
          </div>
        </div>

        {/* Action Menu */}
        <div className="flex items-center space-x-2 ml-4">
          <button className="p-1 text-gray-400 hover:text-gray-600 dark:hover:text-gray-300 transition-colors">
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M15.232 5.232l3.536 3.536m-2.036-5.036a2.5 2.5 0 113.536 3.536L6.5 21.036H3v-3.572L16.732 3.732z"
              />
            </svg>
          </button>
          <button className="p-1 text-gray-400 hover:text-gray-600 dark:hover:text-gray-300 transition-colors">
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M12 5v.01M12 12v.01M12 19v.01M12 6a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2z"
              />
            </svg>
          </button>
        </div>
      </div>
    </div>
  );
}