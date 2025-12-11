// Base API configuration
const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

// API response types
export interface ApiResponse<T = unknown> {
  data?: T;
  message?: string;
  success: boolean;
  errors?: string[];
}

export interface Campaign {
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

export interface CampaignStats {
  totalCampaigns: number;
  activeCampaigns: number;
  totalImpressions: number;
  conversionRate: number;
}

export interface CreateCampaignRequest {
  name: string;
  targetAudience: string;
  budget: number;
  startDate: string;
  endDate: string;
  description?: string;
}

export interface UpdateCampaignRequest extends Partial<CreateCampaignRequest> {
  status?: Campaign["status"];
}

// Generic API client class
class ApiClient {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<ApiResponse<T>> {
    const url = `${this.baseUrl}${endpoint}`;
    
    const defaultHeaders = {
      'Content-Type': 'application/json',
      'Accept': 'application/json',
    };

    const config: RequestInit = {
      ...options,
      headers: {
        ...defaultHeaders,
        ...options.headers,
      },
    };

    try {
      const response = await fetch(url, config);
      
      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        return {
          success: false,
          message: errorData.message || `HTTP error! status: ${response.status}`,
          errors: errorData.errors || [`Request failed with status ${response.status}`],
        };
      }

      const data = await response.json();
      return {
        success: true,
        data,
        message: 'Request successful',
      };
    } catch (error) {
      console.error('API request failed:', error);
      return {
        success: false,
        message: error instanceof Error ? error.message : 'Unknown error occurred',
        errors: ['Network error or server unavailable'],
      };
    }
  }

  async get<T>(endpoint: string): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, { method: 'GET' });
  }

  async post<T>(endpoint: string, data?: unknown): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, {
      method: 'POST',
      body: data ? JSON.stringify(data) : undefined,
    });
  }

  async put<T>(endpoint: string, data?: unknown): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, {
      method: 'PUT',
      body: data ? JSON.stringify(data) : undefined,
    });
  }

  async delete<T>(endpoint: string): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, { method: 'DELETE' });
  }
}

// Campaign-specific API methods
export class CampaignApi extends ApiClient {
  // Get all campaigns
  async getCampaigns(): Promise<ApiResponse<Campaign[]>> {
    return this.get<Campaign[]>('/api/campaigns');
  }

  // Get campaign by ID
  async getCampaign(id: string): Promise<ApiResponse<Campaign>> {
    return this.get<Campaign>(`/api/campaigns/${id}`);
  }

  // Create new campaign
  async createCampaign(campaign: CreateCampaignRequest): Promise<ApiResponse<Campaign>> {
    return this.post<Campaign>('/api/campaigns', campaign);
  }

  // Update existing campaign
  async updateCampaign(
    id: string,
    campaign: UpdateCampaignRequest
  ): Promise<ApiResponse<Campaign>> {
    return this.put<Campaign>(`/api/campaigns/${id}`, campaign);
  }

  // Delete campaign
  async deleteCampaign(id: string): Promise<ApiResponse<void>> {
    return this.delete<void>(`/api/campaigns/${id}`);
  }

  // Get campaign statistics
  async getCampaignStats(): Promise<ApiResponse<CampaignStats>> {
    return this.get<CampaignStats>('/api/campaigns/stats');
  }

  // Pause campaign
  async pauseCampaign(id: string): Promise<ApiResponse<Campaign>> {
    return this.put<Campaign>(`/api/campaigns/${id}`, { status: 'paused' });
  }

  // Resume campaign
  async resumeCampaign(id: string): Promise<ApiResponse<Campaign>> {
    return this.put<Campaign>(`/api/campaigns/${id}`, { status: 'active' });
  }
}

// Export singleton instance
export const campaignApi = new CampaignApi();

// Health check utility
export async function checkApiHealth(): Promise<boolean> {
  try {
    const response = await fetch(`${API_BASE_URL}/health`);
    return response.ok;
  } catch {
    return false;
  }
}

// Error handling utilities
export function getErrorMessage(response: ApiResponse): string {
  if (response.message) return response.message;
  if (response.errors && response.errors.length > 0) {
    return response.errors.join(', ');
  }
  return 'An unknown error occurred';
}

export function isApiError(response: ApiResponse): boolean {
  return !response.success;
}