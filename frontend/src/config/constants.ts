export const AUTH_TOKEN_STORAGE_KEY = 'candidate_search_jwt';

export const EDUCATION_OPTIONS = ['B.Tech', 'M.Tech', 'MBA', 'MCA', 'PhD'] as const;

export const GENDER_OPTIONS = ['Female', 'Male', 'Non-binary', 'Other'] as const;

export const SORT_FIELD_OPTIONS = [
  { value: 'createdAt', label: 'Created Date' },
  { value: 'lastLoginAt', label: 'Last Login' },
  { value: 'age', label: 'Age' },
] as const;

export const PAGE_SIZE_OPTIONS = [10, 20, 50] as const;
