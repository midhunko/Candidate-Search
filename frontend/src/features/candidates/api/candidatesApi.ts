import { baseApi } from '../../../lib/baseApi';
import type { PaginatedResult } from '../../../types/api';
import type { Candidate, CandidateSearchParams } from '../types/candidate.types';

/**
 * Converts UI search params into clean HTTP query params, omitting blank filters.
 */
function buildSearchQueryParams(params: CandidateSearchParams): Record<string, string | number> {
  const query: Record<string, string | number> = {
    page: params.page,
    pageSize: params.pageSize,
    sortBy: params.sortBy,
    sortOrder: params.sortOrder,
  };

  if (params.minAge.trim()) query.minAge = Number(params.minAge);
  if (params.maxAge.trim()) query.maxAge = Number(params.maxAge);
  if (params.gender.trim()) query.gender = params.gender.trim();
  if (params.location.trim()) query.location = params.location.trim();
  if (params.education.length > 0) query.education = params.education.join(',');
  if (params.createdFrom) query.createdFrom = params.createdFrom;
  if (params.createdTo) query.createdTo = params.createdTo;
  if (params.lastLoginFrom) query.lastLoginFrom = params.lastLoginFrom;
  if (params.lastLoginTo) query.lastLoginTo = params.lastLoginTo;

  return query;
}

export const candidatesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    searchCandidates: builder.query<PaginatedResult<Candidate>, CandidateSearchParams>({
      query: (params) => ({
        url: '/api/candidates/search',
        params: buildSearchQueryParams(params),
      }),
      providesTags: ['Candidates'],
    }),
  }),
});

export const { useSearchCandidatesQuery } = candidatesApi;
