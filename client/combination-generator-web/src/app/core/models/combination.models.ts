export type Screen = 'start' | 'main' | 'all';

export interface StartRequest {
  n: number;
}

export interface StartResponse {
  sessionId: string;
  totalCount: string;
}

export interface CombinationResponse {
  index: string;
  values: number[];
  totalCount: string;
  hasNext: boolean;
}

export interface CombinationItem {
  index: string;
  values: number[];
}

export interface PagedCombinationsResponse {
  items: CombinationItem[];
  page: string;
  pageSize: number;
  totalPages: string;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
  startIndex: string;
  endIndex: string;
}

export interface ReturnFromAllRequest {
  lastDisplayedIndex: string;
}

export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
}
