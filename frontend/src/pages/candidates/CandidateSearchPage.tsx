import { useEffect, useRef } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useAppDispatch, useAppSelector } from '../../app/hooks';
import { AppLayout } from '../../components/layouts/AppLayout';
import { logout } from '../../features/auth';
import {
  applyFilters,
  CandidateFilters,
  CandidateResultsTable,
  hydrateFromUrl,
  initialCandidateSearchState,
  resetFilters,
  selectCandidateSearchParams,
  setPage,
  setPageSize,
  setSort,
  useSearchCandidatesQuery,
  type CandidateFilterValues,
  type CandidateSearchParams,
  type SortByField,
  type SortOrder,
} from '../../features/candidates';
import { baseApi } from '../../lib/baseApi';

function parseParamsFromUrl(urlParams: URLSearchParams): CandidateSearchParams {
  const page = Math.max(1, Number(urlParams.get('page')) || 1);
  const pageSize = Number(urlParams.get('pageSize')) || 20;
  const sortBy = (urlParams.get('sortBy') as SortByField) || 'createdAt';
  const sortOrder = (urlParams.get('sortOrder') as SortOrder) || 'desc';
  const rawEducation = urlParams.get('education') || '';

  return {
    ...initialCandidateSearchState,
    page,
    pageSize,
    sortBy,
    sortOrder,
    minAge: urlParams.get('minAge') || '',
    maxAge: urlParams.get('maxAge') || '',
    gender: urlParams.get('gender') || '',
    location: urlParams.get('location') || '',
    education: rawEducation ? rawEducation.split(',').filter(Boolean) : [],
    createdFrom: urlParams.get('createdFrom') || '',
    createdTo: urlParams.get('createdTo') || '',
    lastLoginFrom: urlParams.get('lastLoginFrom') || '',
    lastLoginTo: urlParams.get('lastLoginTo') || '',
  };
}

function writeParamsToUrl(params: CandidateSearchParams): URLSearchParams {
  const next = new URLSearchParams();
  next.set('page', String(params.page));
  next.set('pageSize', String(params.pageSize));
  next.set('sortBy', params.sortBy);
  next.set('sortOrder', params.sortOrder);

  if (params.minAge) next.set('minAge', params.minAge);
  if (params.maxAge) next.set('maxAge', params.maxAge);
  if (params.gender) next.set('gender', params.gender);
  if (params.location) next.set('location', params.location);
  if (params.education.length > 0) next.set('education', params.education.join(','));
  if (params.createdFrom) next.set('createdFrom', params.createdFrom);
  if (params.createdTo) next.set('createdTo', params.createdTo);
  if (params.lastLoginFrom) next.set('lastLoginFrom', params.lastLoginFrom);
  if (params.lastLoginTo) next.set('lastLoginTo', params.lastLoginTo);

  return next;
}

export function CandidateSearchPage() {
  const dispatch = useAppDispatch();
  const [urlParams, setUrlParams] = useSearchParams();
  const searchParams = useAppSelector(selectCandidateSearchParams);
  const hasHydratedRef = useRef(false);

  // Hydrate Redux filter state from URL query string on initial page load.
  useEffect(() => {
    if (!hasHydratedRef.current) {
      hasHydratedRef.current = true;
      if ([...urlParams.keys()].length > 0) {
        dispatch(hydrateFromUrl(parseParamsFromUrl(urlParams)));
      }
    }
  }, [dispatch, urlParams]);

  // Keep the browser URL synchronized with applied filters, sorting, and pagination.
  useEffect(() => {
    if (hasHydratedRef.current) {
      setUrlParams(writeParamsToUrl(searchParams), { replace: true });
    }
  }, [searchParams, setUrlParams]);

  const { data, isLoading, isFetching, error, refetch } = useSearchCandidatesQuery(searchParams);

  const handleLogout = () => {
    dispatch(logout());
    dispatch(baseApi.util.resetApiState());
  };

  const handleSearch = (filters: CandidateFilterValues) => {
    dispatch(applyFilters(filters));
  };

  const handleReset = () => {
    dispatch(resetFilters());
  };

  return (
    <AppLayout title="Candidate Search" isAuthenticated onLogout={handleLogout}>
      <CandidateFilters
        appliedFilters={searchParams}
        isLoading={isFetching}
        onSearch={handleSearch}
        onReset={handleReset}
      />

      <CandidateResultsTable
        data={data}
        isLoading={isLoading}
        isFetching={isFetching}
        error={error}
        page={searchParams.page}
        pageSize={searchParams.pageSize}
        sortBy={searchParams.sortBy}
        sortOrder={searchParams.sortOrder}
        onPageChange={(nextPage) => dispatch(setPage(nextPage))}
        onPageSizeChange={(nextSize) => dispatch(setPageSize(nextSize))}
        onSortChange={(sortBy, sortOrder) => dispatch(setSort({ sortBy, sortOrder }))}
        onRetry={refetch}
        onResetFilters={handleReset}
      />
    </AppLayout>
  );
}
