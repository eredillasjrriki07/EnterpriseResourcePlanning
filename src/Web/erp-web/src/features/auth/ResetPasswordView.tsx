'use client';

import Link from 'next/link';
import { useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { useResetPasswordMutation } from '@/lib/api/authApi';
import { Card } from '@/components/ui/Card';
import { DoneCard } from './DoneCard';
import { SetPasswordForm } from './SetPasswordForm';

export function ResetPasswordView() {
    const searchParams = useSearchParams();
    const token = searchParams.get('token');
    const [resetPassword] = useResetPasswordMutation();
    const [done, setDone] = useState(false);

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

    return (
        <div className="flex w-full max-w-md flex-col items-center">
            <SetPasswordForm
                title="Choose a new password"
                intro="Enter a new password for your account."
                submitLabel="Reset password"
                footnote="This link works once and expires 1 hour after it was sent."
                passwordField="newPassword"
                linkProblem="This reset link is no longer valid. It may have expired, or it was already used."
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