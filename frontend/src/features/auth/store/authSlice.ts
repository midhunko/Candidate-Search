import { createSelector, createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { getAuthToken } from '../../../utils/tokenStorage';

export interface AuthState {
  token: string | null;
}

const initialState: AuthState = {
  token: getAuthToken(),
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setToken: (state, action: PayloadAction<string>) => {
      state.token = action.payload;
    },
    logout: (state) => {
      state.token = null;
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
