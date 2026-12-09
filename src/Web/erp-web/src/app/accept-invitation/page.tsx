import { Suspense } from 'react';
import { TopBarPage } from '@/components/layout/TopBarPage';
import { AcceptInvitationView } from '@/features/auth/AcceptInvitationView';

export default function AcceptInvitationPage() {
    return (
        <TopBarPage>
            {/* The view reads the address (?token=), which Next.js requires to be inside a Suspense */}
            <Suspense>
                <AcceptInvitationView />
            </Suspense>
        </TopBarPage>
    );
}