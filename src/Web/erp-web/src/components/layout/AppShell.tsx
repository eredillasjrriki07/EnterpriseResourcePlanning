import { ModuleRail } from '@/components/layout/ModuleRail';
import type { ReactNode } from 'react';

// The frame around every signed-in page: the module rail on the left, then whatever the page
// (or the module's layout, with its own sidebar) puts next to it.
export function AppShell({ children }: { children: ReactNode }) {
    return (
        <div className="flex min-h-screen">
            <ModuleRail />
            <div className="flex min-w-0 flex-1">{children}</div>
        </div>
    );
}