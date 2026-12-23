'use client';

import { ModuleSidebar } from '@/components/layout/ModuleSidebar';
import { masterDataNav } from './nav';

export function MasterDataSidebar() {
    return <ModuleSidebar title="Master Data" items={masterDataNav} />;
}
