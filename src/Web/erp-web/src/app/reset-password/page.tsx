import { Suspense } from 'react';
import { TopBarPage } from '@/components/layout/TopBarPage';
import { ResetPasswordView } from '@/features/auth/ResetPasswordView';

export default function ResetPasswordPage() {
    return (
        <TopBarPage>
            <Suspense>
                <ResetPasswordView />
            </Suspense>
        </TopBarPage>
    );
}