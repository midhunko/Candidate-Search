import { createSelector, createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type {
  CandidateFilterValues,
  CandidateSearchParams,
  SortByField,
  SortOrder,
} from '../types/candidate.types';

export const DEFAULT_CANDIDATE_FILTERS: CandidateFilterValues = {
  minAge: '',
  maxAge: '',
  gender: '',
  location: '',
  education: [],
  createdFrom: '',
  createdTo: '',
  lastLoginFrom: '',
  lastLoginTo: '',
};

export const initialCandidateSearchState: CandidateSearchParams = {
  ...DEFAULT_CANDIDATE_FILTERS,
  page: 1,
  pageSize: 20,
  sortBy: 'createdAt',
  sortOrder: 'desc',
};

const candidatesSlice = createSlice({
  name: 'candidates',
  initialState: initialCandidateSearchState,
  reducers: {
    hydrateFromUrl: (_state, action: PayloadAction<CandidateSearchParams>) => {
      return action.payload;
    },
    applyFilters: (state, action: PayloadAction<CandidateFilterValues>) => {
      return {
        ...state,
        ...action.payload,
        page: 1, // Always return to page 1 when filter criteria change.
      };
    },
    resetFilters: () => {
      return initialCandidateSearchState;
    },
    setPage: (state, action: PayloadAction<number>) => {
      state.page = action.payload;
    },
    setPageSize: (state, action: PayloadAction<number>) => {
      state.pageSize = action.payload;
      state.page = 1;
    },
    setSort: (state, action: PayloadAction<{ sortBy: SortByField; sortOrder: SortOrder }>) => {
      state.sortBy = action.payload.sortBy;
      state.sortOrder = action.payload.sortOrder;
      state.page = 1;
    },
  },
});

export const {
  hydrateFromUrl,
  applyFilters,
  resetFilters,
  setPage,
  setPageSize,
  setSort,
} = candidatesSlice.actions;

const selectCandidatesSlice = (state: { candidates: CandidateSearchParams }) => state.candidates;

export const selectCandidateSearchParams = createSelector(
  selectCandidatesSlice,
  (candidates) => candidates
);

export const candidatesReducer = candidatesSlice.reducer;
