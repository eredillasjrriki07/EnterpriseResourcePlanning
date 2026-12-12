import { Suspense } from 'react';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { TopBarPage } from '@/components/layout/TopBarPage';
import { ResetPasswordView } from '@/features/auth/ResetPasswordView';

export default function ResetPasswordPage() {
    return (
        <TopBarPage>
            <Suspense>
                <FreshOnVisit>
                    <ResetPasswordView />
                </FreshOnVisit>
            </Suspense>
        </TopBarPage>
    );
}