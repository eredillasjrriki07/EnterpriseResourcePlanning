import type { ReactNode } from 'react';
import { MasterDataSidebar } from '@/features/master-data/MasterDataSidebar';

export default function MasterDataLayout({ children }: { children: ReactNode }) {
    return (
        <>
            <MasterDataSidebar />
            <main className="min-w-0 flex-1 px-4 py-6 sm:px-8 md:py-10 lg:px-12">{children}</main>
        </>
    );
}