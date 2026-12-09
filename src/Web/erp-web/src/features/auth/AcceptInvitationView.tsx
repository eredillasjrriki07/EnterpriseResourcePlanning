'use client';

import { useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { useAcceptInvitationMutation } from '@/lib/api/authApi';
import { Card } from '@/components/ui/Card';
import { DoneCard } from './DoneCard';
import { SetPasswordForm } from './SetPasswordForm';

export function AcceptInvitationView() {
    const searchParams = useSearchParams();
    const token = searchParams.get('token');
    const email = searchParams.get('email'); // only present in links sent after the API change
    const [acceptInvitation] = useAcceptInvitationMutation();
    const [done, setDone] = useState(false);

    if (!token) {
        return (
            <Card className="w-full max-w-md p-8">
                <h1 className="text-2xl font-bold tracking-tight">This link is incomplete</h1>
                <p className="mt-3 text-slate-600">
                    Open the link from your invitation email again. If it still does not work, ask your
                    administrator to send a new invitation.
                </p>
            </Card>
        );
    }

    if (done) {
        return <DoneCard title="Your account is active">You can now sign in with your new password.</DoneCard>;
    }

    return (
        <SetPasswordForm
            title="Welcome. Set your password."
            intro="You were invited to ERP. Choose a password to activate your account."
            email={email}
            submitLabel="Set password and activate"
            footnote="This invitation link works once and expires 72 hours after it was sent."
            passwordField="password"
            linkProblem="This invitation link is no longer valid. It may have expired, it may have been replaced by a newer one, or it was already used. Ask your administrator to send a new invitation."
            submit={async (password) => {
                await acceptInvitation({ token, password }).unwrap();
            }}
            onDone={() => setDone(true)}
        />
    );
}