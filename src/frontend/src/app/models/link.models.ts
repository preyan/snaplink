export interface CreateLinkRequest {
  longUrl: string;
  customAlias?: string;
  expiresAt?: string;
}

export interface ShortLinkResponse {
  id: number;
  shortCode: string;
  shortUrl: string;
  longUrl: string;
  createdAt: string;
  expiresAt?: string;
  clickCount: number;
}

export interface PagedLinksResponse {
  items: ShortLinkResponse[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface DailyClickCount {
  date: string;
  count: number;
}

export interface ReferrerCount {
  referrer: string;
  count: number;
}

export interface ClickEventResponse {
  id: number;
  clickedAt: string;
  referrer?: string;
  userAgent?: string;
}

export interface LinkStatsResponse {
  id: number;
  shortCode: string;
  shortUrl: string;
  longUrl: string;
  createdAt: string;
  expiresAt?: string;
  clickCount: number;
  dailyClicks: DailyClickCount[];
  topReferrers: ReferrerCount[];
  recentClicks: ClickEventResponse[];
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
}
