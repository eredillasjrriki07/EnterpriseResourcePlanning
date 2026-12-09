import type { ReactNode } from 'react';
import { Logo } from '@/components/ui/Logo';

export function TopBarPage({ action, children }: { action?: ReactNode; children: ReactNode }) {
    return (
        <div className="min-h-screen">
            <header className="flex items-center justify-between px-8 py-6">
                <Logo />
                {action}
            </header>

            <main className="flex justify-center px-4 pb-16 pt-4 sm:pt-8">{children}</main>
        </div>
    );
}