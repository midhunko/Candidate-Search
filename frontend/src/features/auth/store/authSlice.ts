import { createSelector, createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { AUTH_TOKEN_STORAGE_KEY } from '../../../config/constants';

export interface AuthState {
  token: string | null;
}

const initialState: AuthState = {
  token: localStorage.getItem(AUTH_TOKEN_STORAGE_KEY),
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setToken: (state, action: PayloadAction<string>) => {
      state.token = action.payload;
      localStorage.setItem(AUTH_TOKEN_STORAGE_KEY, action.payload);
    },
    logout: (state) => {
      state.token = null;
      localStorage.removeItem(AUTH_TOKEN_STORAGE_KEY);
    },
  },
});

export const { setToken, logout } = authSlice.actions;

const selectAuthSlice = (state: { auth: AuthState }) => state.auth;

export const selectIsAuthenticated = createSelector(
  selectAuthSlice,
  (auth) => Boolean(auth.token)
);

export const authReducer = authSlice.reducer;
