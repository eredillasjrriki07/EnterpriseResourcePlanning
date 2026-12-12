'use client';

import { usePermissions } from '@/lib/hooks/usePermissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Alert } from '@/components/ui/Alert';
import { Spinner } from '@/components/ui/Spinner';
import { AccessCard } from '@/features/account/AccessCard';
import { AccountPasswordCard } from '@/features/account/AccountPasswordCard';
import { ProfileCard } from '@/features/account/ProfileCard';
import { SessionsCard } from '@/features/account/SessionsCard';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';

export default function AccountPage() {
    const { me, isLoading, isError, refetch } = usePermissions();

    return (
        <main className="min-w-0 flex-1 px-8 py-10 lg:px-12">
            <PageHeader title="My account" description="Your profile, password and signed-in devices." />

            {isLoading && (
                <div className="flex justify-center py-20 text-brand-700">
                    <Spinner className="h-7 w-7" />
                </div>
            )}

            {isError && (
                <Alert
                    tone="error"
                    title="Your account could not be loaded."
                    action={
                        <button type="button" onClick={() => refetch()} className="font-semibold underline">
                            Try again
                        </button>
                    }
                />
            )}

            {me && (
                <div className="space-y-6">
                    <div className="grid items-start gap-6 xl:grid-cols-[3fr_2fr]">
                        <div className="space-y-6">
                            <ProfileCard me={me} />
                            <FreshOnVisit>
                                <AccountPasswordCard />
                            </FreshOnVisit>
                        </div>

                        <AccessCard me={me} />
                    </div>

                    <SessionsCard />
                </div>
            )}
        </main>
    );
}