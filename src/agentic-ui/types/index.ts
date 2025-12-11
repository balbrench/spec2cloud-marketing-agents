// Global type definitions for the Marketing Campaign application

// Campaign-related types
export interface Campaign {
  id: string;
  name: string;
  status: CampaignStatus;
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
  description?: string;
  tags?: string[];
  createdAt?: string;
  updatedAt?: string;
}

export type CampaignStatus = "active" | "paused" | "draft" | "completed";

export interface CampaignStats {
  totalCampaigns: number;
  activeCampaigns: number;
  pausedCampaigns: number;
  draftCampaigns: number;
  completedCampaigns: number;
  totalImpressions: number;
  totalClicks: number;
  totalSpend: number;
  totalBudget: number;
  averageConversionRate: number;
  averageCTR: number;
}

export interface CreateCampaignRequest {
  name: string;
  targetAudience: string;
  budget: number;
  startDate: string;
  endDate: string;
  description?: string;
  tags?: string[];
}

export interface UpdateCampaignRequest extends Partial<CreateCampaignRequest> {
  status?: CampaignStatus;
}

// API Response types
export interface ApiResponse<T = unknown> {
  data?: T;
  message?: string;
  success: boolean;
  errors?: string[];
  timestamp?: string;
}

export interface PaginatedResponse<T> extends ApiResponse<T[]> {
  pagination: {
    page: number;
    pageSize: number;
    totalItems: number;
    totalPages: number;
    hasNext: boolean;
    hasPrevious: boolean;
  };
}

// UI State types
export interface FilterState {
  status: CampaignStatus | "all";
  searchTerm: string;
  sortBy: "name" | "startDate" | "impressions" | "spend" | "conversionRate";
  sortOrder: "asc" | "desc";
  dateRange?: {
    from: string;
    to: string;
  };
}

export interface NotificationState {
  id: string;
  type: "success" | "error" | "warning" | "info";
  title: string;
  message: string;
  duration?: number;
  timestamp: number;
}

// User and Authentication types
export interface User {
  id: string;
  email: string;
  name: string;
  role: UserRole;
  avatar?: string;
  lastLoginAt?: string;
  createdAt: string;
}

export type UserRole = "admin" | "manager" | "user" | "viewer";

export interface AuthState {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  token?: string;
}

// Dashboard and Analytics types
export interface DashboardMetrics {
  campaigns: CampaignStats;
  performance: PerformanceMetrics;
  trends: TrendData[];
  recentActivity: ActivityItem[];
}

export interface PerformanceMetrics {
  impressions: MetricData;
  clicks: MetricData;
  conversions: MetricData;
  revenue: MetricData;
  ctr: MetricData;
  conversionRate: MetricData;
  costPerClick: MetricData;
  returnOnAdSpend: MetricData;
}

export interface MetricData {
  current: number;
  previous: number;
  change: number;
  changePercent: number;
  trend: "up" | "down" | "stable";
}

export interface TrendData {
  date: string;
  impressions: number;
  clicks: number;
  conversions: number;
  spend: number;
}

export interface ActivityItem {
  id: string;
  type: ActivityType;
  title: string;
  description: string;
  timestamp: string;
  userId: string;
  userName: string;
  metadata?: Record<string, any>;
}

export type ActivityType = 
  | "campaign_created"
  | "campaign_updated" 
  | "campaign_paused"
  | "campaign_resumed"
  | "campaign_completed"
  | "campaign_deleted"
  | "user_login"
  | "system_alert";

// Form and Validation types
export interface FormField {
  name: string;
  label: string;
  type: "text" | "email" | "number" | "date" | "textarea" | "select" | "checkbox";
  required: boolean;
  placeholder?: string;
  options?: SelectOption[];
  validation?: ValidationRule[];
}

export interface SelectOption {
  value: string;
  label: string;
  disabled?: boolean;
}

export interface ValidationRule {
  type: "required" | "email" | "minLength" | "maxLength" | "min" | "max" | "pattern";
  value?: any;
  message: string;
}

export interface FormErrors {
  [fieldName: string]: string[];
}

// Configuration types
export interface AppConfig {
  apiUrl: string;
  appName: string;
  version: string;
  features: {
    darkMode: boolean;
    notifications: boolean;
    analytics: boolean;
    realTimeUpdates: boolean;
  };
  limits: {
    maxCampaigns: number;
    maxBudgetPerCampaign: number;
    maxFileSize: number;
  };
}

// Event types for state management
export interface AppEvent {
  type: string;
  payload?: any;
  timestamp: number;
  userId?: string;
}

// Chart and visualization types
export interface ChartDataPoint {
  x: string | number;
  y: number;
  label?: string;
}

export interface ChartConfig {
  title: string;
  type: "line" | "bar" | "pie" | "doughnut" | "area";
  data: ChartDataPoint[];
  colors?: string[];
  showLegend?: boolean;
  showTooltip?: boolean;
}

// Navigation and routing types
export interface NavigationItem {
  id: string;
  label: string;
  href: string;
  icon?: string;
  badge?: string | number;
  children?: NavigationItem[];
  permissions?: UserRole[];
}

// Theme and styling types
export interface Theme {
  mode: "light" | "dark" | "system";
  colors: {
    primary: string;
    secondary: string;
    success: string;
    warning: string;
    error: string;
    info: string;
  };
  spacing: Record<string, string>;
  typography: Record<string, string>;
}

// Utility types
export type Nullable<T> = T | null;
export type Optional<T> = T | undefined;
export type DeepPartial<T> = {
  [P in keyof T]?: T[P] extends object ? DeepPartial<T[P]> : T[P];
};

// Component props types
export interface BaseComponentProps {
  className?: string;
  children?: React.ReactNode;
  'data-testid'?: string;
}

export interface LoadingProps extends BaseComponentProps {
  isLoading?: boolean;
  size?: "sm" | "md" | "lg";
  text?: string;
}

export interface ErrorProps extends BaseComponentProps {
  error?: Error | string;
  onRetry?: () => void;
  title?: string;
}

// CopilotKit integration types
export interface CopilotConfig {
  runtimeUrl: string;
  agent: string;
  instructions?: string;
  labels?: {
    title: string;
    initial: string;
    placeholder: string;
  };
}

export interface CopilotAction {
  name: string;
  description: string;
  parameters?: Record<string, any>;
  handler: (args: any) => Promise<any> | any;
}