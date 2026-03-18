'use client';

import React, { createContext, useContext, useEffect, useState, useCallback } from 'react';
import { api } from '@/lib/api';
import type { User, LoginRequest, RegisterRequest, UserRole } from '@/types';

// Cookie helpers for the session marker cookie.
// This is a non-HttpOnly cookie readable by Next.js middleware to gate
// protected routes.  Actual auth still uses the HttpOnly API cookies.
const SESSION_COOKIE = 'fixt_session';

function setSessionCookie() {
  if (typeof document === 'undefined') return;
  // Set a marker cookie with a 7-day expiry, accessible on all paths
  const expires = new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toUTCString();
  document.cookie = `${SESSION_COOKIE}=1; path=/; expires=${expires}; SameSite=Lax`;
}

function clearSessionCookie() {
  if (typeof document === 'undefined') return;
  document.cookie = `${SESSION_COOKIE}=; path=/; expires=Thu, 01 Jan 1970 00:00:00 GMT; SameSite=Lax`;
}

interface AuthContextType {
  user: User | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => Promise<void>;
  refreshUser: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const refreshUser = useCallback(async () => {
    try {
      // Auth state is determined by calling /auth/me.
      // HttpOnly cookies are sent automatically with the request.
      // If the cookie is missing or expired, the server returns 401.
      const userInfo = await api.getCurrentUser();
      setUser(userInfo);
      setSessionCookie();
    } catch {
      setUser(null);
      clearSessionCookie();
    }
  }, []);

  useEffect(() => {
    const initAuth = async () => {
      setIsLoading(true);
      await refreshUser();
      setIsLoading(false);
    };
    initAuth();
  }, [refreshUser]);

  const login = async (data: LoginRequest) => {
    const response = await api.login(data);
    // Build User object from flat response
    const user: User = {
      id: response.userId,
      email: response.email,
      firstName: response.firstName,
      lastName: response.lastName,
      role: response.roles[0] as UserRole,
      isEmailVerified: true,
      isPhoneVerified: false,
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString(),
    };
    setUser(user);
    setSessionCookie();
  };

  const register = async (data: RegisterRequest) => {
    const response = await api.register(data);
    // Build User object from flat response
    const user: User = {
      id: response.userId,
      email: response.email,
      firstName: response.firstName,
      lastName: response.lastName,
      role: response.roles[0] as UserRole,
      isEmailVerified: true,
      isPhoneVerified: false,
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString(),
    };
    setUser(user);
    setSessionCookie();
  };

  const logout = async () => {
    await api.logout();
    setUser(null);
    clearSessionCookie();
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        isLoading,
        isAuthenticated: !!user,
        login,
        register,
        logout,
        refreshUser,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}

// Helper hook to check user role
export function useUserRole() {
  const { user } = useAuth();
  
  return {
    isClient: user?.role === ('Client' as UserRole),
    isTradie: user?.role === ('Tradie' as UserRole),
    isSubcontractor: user?.role === ('Subcontractor' as UserRole),
    isAdmin: user?.role === ('Admin' as UserRole),
    role: user?.role,
  };
}
