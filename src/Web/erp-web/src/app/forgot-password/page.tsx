import Link from 'next/link';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { TopBarPage } from '@/components/layout/TopBarPage';
import { ForgotPasswordCard } from '@/features/auth/ForgotPasswordCard';

export default function ForgotPasswordPage() {
    return (
        <TopBarPage
            centered
            action={
                <Link href="/login" className="text-sm font-medium text-brand-700 hover:underline">
                    Back to sign in
                </Link>
            }
        >
            <FreshOnVisit>
                <ForgotPasswordCard />
            </FreshOnVisit>
        </TopBarPage>
    );
}