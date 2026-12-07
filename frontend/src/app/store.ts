import { configureStore } from '@reduxjs/toolkit';
import { authReducer } from '../features/auth';
import { candidatesReducer } from '../features/candidates';
import { baseApi } from '../lib/baseApi';

export const store = configureStore({
  reducer: {
    [baseApi.reducerPath]: baseApi.reducer,
    auth: authReducer,
    candidates: candidatesReducer,
  },
  middleware: (getDefaultMiddleware) => getDefaultMiddleware().concat(baseApi.middleware),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
