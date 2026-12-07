import {
  createApi,
  fetchBaseQuery,
  type BaseQueryFn,
  type FetchArgs,
  type FetchBaseQueryError,
} from '@reduxjs/toolkit/query/react';
import { clearAuthToken, getAuthToken } from '../utils/tokenStorage';
import { env } from '../config/env';

const rawBaseQuery = fetchBaseQuery({
  baseUrl: env.apiBaseUrl,
  prepareHeaders: (headers) => {
    const token = getAuthToken();
    if (token) {
      headers.set('Authorization', `Bearer ${token}`);
    }
    return headers;
  },
});

/**
 * Wraps fetchBaseQuery so any 401 Unauthorized response automatically clears
 * the stored JWT token, resets cached server state, and logs the user out.
 */
const baseQueryWithAuthHandling: BaseQueryFn<
  string | FetchArgs,
  unknown,
  FetchBaseQueryError
> = async (args, api, extraOptions) => {
  const result = await rawBaseQuery(args, api, extraOptions);

  // Skip auto-redirect on login/register so invalid credentials show an inline error instead.
  const requestUrl = typeof args === 'string' ? args : args.url;
  const isAuthEndpoint = requestUrl.startsWith('/api/auth/');

  if (result.error && result.error.status === 401 && !isAuthEndpoint) {
    clearAuthToken();
    // Dispatch by action type string so lib/ stays independent of features/auth/.
    api.dispatch({ type: 'auth/logout' });
    api.dispatch(baseApi.util.resetApiState());
  }

  return result;
};

export const baseApi = createApi({
  reducerPath: 'api',
  baseQuery: baseQueryWithAuthHandling,
  tagTypes: ['Candidates'],
  endpoints: () => ({}),
});
