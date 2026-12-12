'use client';

import Link from 'next/link';
import { useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { useResetPasswordMutation } from '@/lib/api/authApi';
import { toApiError } from '@/lib/api/errors';
import { useCheckLinkQuery } from '@/lib/api/linksApi';
import { ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { DoneCard } from './DoneCard';
import { CheckingLinkCard, InvalidLinkCard } from './LinkCards';
import { SetPasswordForm } from './SetPasswordForm';

export function ResetPasswordView() {
    const searchParams = useSearchParams();
    const token = searchParams.get('token');
    const [resetPassword] = useResetPasswordMutation();
    const [done, setDone] = useState(false);

    // Is the link still good? Asked as soon as the page opens, so nobody types a password for nothing.
    const check = useCheckLinkQuery(
        { purpose: 'password-reset', token: token ?? '' },
        { skip: !token, refetchOnMountOrArgChange: true },
    );

    // Only a clear "invalid link" answer blocks the form. A network problem or a busy server does not.
    const linkIsInvalid = check.isError && toApiError(check.error).code === 'auth.invalid_link';

    if (!token) {
        return (
            <Card className="w-full max-w-md p-8">
                <h1 className="text-2xl font-bold tracking-tight">This link is incomplete</h1>
                <p className="mt-3 text-slate-600">Open the link from your email again, or request a new one.</p>
                <Link href="/forgot-password" className="mt-5 inline-block text-sm font-medium text-brand-700 hover:underline">
                    Request a new link
                </Link>
            </Card>
        );
    }

    if (done) {
        return (
            <DoneCard title="Your password was changed">
                You were signed out of every device. Sign in with your new password.
            </DoneCard>
        );
    }

    if (check.isLoading) {
        return <CheckingLinkCard />;
    }

    if (linkIsInvalid) {
        return (
            <InvalidLinkCard
                title="This link is no longer valid"
                action={
                    <div className="flex flex-wrap items-center gap-4">
                        <ButtonLink href="/forgot-password">Request a new link</ButtonLink>

                        <Link href="/login" className="text-sm font-medium text-brand-700 hover:underline">
                            Back to sign in
                        </Link>
                    </div>
                }
            >
                It may have expired, it may have been replaced by a newer link, or it was already used. Request a
                new link to choose a new password.
            </InvalidLinkCard>
        );
    }

    return (
        <div className="flex w-full max-w-md flex-col items-center">
            <SetPasswordForm
                title="Choose a new password"
                intro="Enter a new password for your account."
                submitLabel="Reset password"
                footnote="This link works once and expires 1 hour after it was sent."
                passwordField="newPassword"
                linkProblem="This reset link is no longer valid. It may have expired, it may have been replaced by a newer one, or it was already used."
                submit={async (newPassword) => {
                    await resetPassword({ token, newPassword }).unwrap();
                }}
                onDone={() => setDone(true)}
            />

            <Link href="/forgot-password" className="mt-5 text-sm font-medium text-brand-700 hover:underline">
                Request a new link
            </Link>
        </div>
    );
}