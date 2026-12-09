import type { ReactNode } from 'react';
import { IdentitySidebar } from '@/features/identity/IdentitySidebar';

export default function IdentityLayout({ children }: { children: ReactNode }) {
    return (
        <>
            <IdentitySidebar />
            <main className="min-w-0 flex-1 px-8 py-10 lg:px-12">{children}</main>
        </>
    );
}