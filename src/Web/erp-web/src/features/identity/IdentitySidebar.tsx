'use client';

import { ModuleSidebar } from '@/components/layout/ModuleSidebar';
import { identityNav } from './nav';

export function IdentitySidebar() {
    return <ModuleSidebar title="Identity & Access" items={identityNav} />;
}