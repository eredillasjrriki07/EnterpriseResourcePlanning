import type { ReactNode } from 'react';
import { Logo } from '@/components/ui/Logo';

interface TopBarPageProps {
    action?: ReactNode; // on the right of the top bar, for example "Back to sign in"
    centered?: boolean; // true: the card sits in the middle of the page. false: near the top.
    children: ReactNode;
}

export function TopBarPage({ action, centered = false, children }: TopBarPageProps) {
    return (
        <div className="flex min-h-screen flex-col">
            <header className="flex items-center justify-between px-8 py-6">
                <Logo />
                {action}
            </header>

            <main
                className={`flex flex-1 justify-center px-4 ${centered ? 'items-center pb-28' : 'items-start pb-16 pt-4 sm:pt-8'
                    }`}
            >
                {children}
            </main>
        </div>
    );
}