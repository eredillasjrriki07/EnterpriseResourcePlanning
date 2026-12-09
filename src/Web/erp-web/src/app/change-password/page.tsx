import { AuthGuard } from '@/components/auth/AuthGuard';
import { TopBarPage } from '@/components/layout/TopBarPage';
import { ChangePasswordCard } from '@/features/auth/ChangePasswordCard';
import { SignOutLink } from '@/features/auth/SignOutLink';

export default function ChangePasswordPage() {
    return (
        <AuthGuard allowWhenPasswordChangeRequired>
            <TopBarPage action={<SignOutLink />}>
                <ChangePasswordCard />
            </TopBarPage>
        </AuthGuard>
    );
}