import type { ReactNode } from 'react';
import { ModuleRail } from './ModuleRail';
import { MobileNav } from './MobileNav';

// The frame around every signed-in page.
// Wide screens: the module rail on the left, then the page (or the module's sidebar and page).
// Small screens: a top bar with a menu button, and the page below it.
export function AppShell({ children }: { children: ReactNode }) {
    return (
        <div className="flex min-h-screen flex-col md:flex-row">
            <MobileNav />
            <ModuleRail />
            <div className="flex min-w-0 flex-1 flex-col md:flex-row">{children}</div>
        </div>
    );
}