import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import * as api from '../api/endpoints';
import type { AuthResponse, UserSummary } from '../types';

interface AuthState {
  user: UserSummary | null;
  token: string | null;
  login: (emailOrUsername: string, password: string) => Promise<void>;
  register: (email: string, username: string, displayName: string, password: string) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthState | null>(null);

function persist(auth: AuthResponse) {
  localStorage.setItem('ss_token', auth.accessToken);
  localStorage.setItem('ss_user', JSON.stringify(auth.user));
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem('ss_token'));
  const [user, setUser] = useState<UserSummary | null>(() => {
    const raw = localStorage.getItem('ss_user');
    if (!raw) return null;
    try {
      return JSON.parse(raw) as UserSummary;
    } catch {
      return null;
    }
  });

  const applyAuth = useCallback((auth: AuthResponse) => {
    persist(auth);
    setToken(auth.accessToken);
    setUser(auth.user);
  }, []);

  const login = useCallback(
    async (emailOrUsername: string, password: string) => {
      const auth = await api.login({ emailOrUsername, password });
      applyAuth(auth);
    },
    [applyAuth],
  );

  const register = useCallback(
    async (email: string, username: string, displayName: string, password: string) => {
      const auth = await api.register({ email, username, displayName, password });
      applyAuth(auth);
    },
    [applyAuth],
  );

  const logout = useCallback(() => {
    localStorage.removeItem('ss_token');
    localStorage.removeItem('ss_user');
    setToken(null);
    setUser(null);
  }, []);

  const value = useMemo(
    () => ({ user, token, login, register, logout }),
    [user, token, login, register, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return ctx;
}
