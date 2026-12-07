export interface PaginatedResult<T> {
  page: number;
  pageSize: number;
  totalCount: number;
  items: T[];
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}
