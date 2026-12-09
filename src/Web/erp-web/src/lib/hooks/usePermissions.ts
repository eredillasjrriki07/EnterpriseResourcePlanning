'use client';

import { useMemo } from 'react';
import { useMeQuery } from '@/lib/api/authApi';

// The signed-in user and what they may do. The data comes from GET /me, cached by RTK Query.
export function usePermissions() {
  const { data: me, isLoading, isError, refetch } = useMeQuery();

  const granted = useMemo(() => new Set(me?.permissions ?? []), [me]);

  return {
    me,
    isLoading,
    isError,
    refetch,
    can: (code: string) => granted.has(code),
  };
}