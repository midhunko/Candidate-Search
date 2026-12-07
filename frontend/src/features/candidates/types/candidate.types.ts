export type SortByField = 'createdAt' | 'lastLoginAt' | 'age';
export type SortOrder = 'asc' | 'desc';

export interface Candidate {
  id: number;
  name: string;
  age: number | null;
  gender: string | null;
  education: string | null;
  location: string | null;
  createdAt: string;
  lastLoginAt: string | null;
}

export interface CandidateFilterValues {
  minAge: string;
  maxAge: string;
  gender: string;
  location: string;
  education: string[];
  createdFrom: string;
  createdTo: string;
  lastLoginFrom: string;
  lastLoginTo: string;
}

export interface CandidateSearchParams extends CandidateFilterValues {
  page: number;
  pageSize: number;
  sortBy: SortByField;
  sortOrder: SortOrder;
}
