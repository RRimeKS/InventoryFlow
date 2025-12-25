import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type { User } from '@/types';
import Cookies from 'js-cookie';

interface AuthState {
  user: User | null;
  isAuthenticated: boolean;
}

// Check for existing token on load
const token = Cookies.get('accessToken');

const initialState: AuthState = {
  user: null,
  isAuthenticated: !!token,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setCredentials: (
      state,
      action: PayloadAction<{ user: User; token: string }>
    ) => {
      state.user = action.payload.user;
      state.isAuthenticated = true;
      // Store token in secure cookie
      Cookies.set('accessToken', action.payload.token, {
        secure: true,
        sameSite: 'strict',
        expires: 1, // 1 day
      });
    },
    logout: (state) => {
      state.user = null;
      state.isAuthenticated = false;
      Cookies.remove('accessToken');
    },
  },
});

export const { setCredentials, logout } = authSlice.actions;
export default authSlice.reducer;

// Selectors
export const selectCurrentUser = (state: { auth: AuthState }) => state.auth.user;
export const selectIsAuthenticated = (state: { auth: AuthState }) =>
  state.auth.isAuthenticated;
