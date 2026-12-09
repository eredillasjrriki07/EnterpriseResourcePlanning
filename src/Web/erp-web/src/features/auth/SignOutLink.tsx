'use client';

import { useLogoutMutation } from '@/lib/api/authApi';

// The "Sign out" link in the top bar of the pages that have no module rail
export function SignOutLink() {
    const [logout, { isLoading }] = useLogoutMutation();

    return (
        <button
            type="button"
            onClick={() => logout()}
            disabled={isLoading}
            className="text-sm font-medium text-brand-700 hover:underline disabled:opacity-60"
        >
            Sign out
        </button>
    );
}