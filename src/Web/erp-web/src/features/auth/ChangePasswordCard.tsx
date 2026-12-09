'use client';

import { useState, type FormEvent } from 'react';
import { useRouter } from 'next/navigation';
import { useChangePasswordMutation } from '@/lib/api/authApi';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import { useAppSelector } from '@/lib/store/hooks';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { TextField } from '@/components/ui/TextField';

export function ChangePasswordCard() {
    const router = useRouter();
    const [changePassword, { isLoading }] = useChangePasswordMutation();
    const mustChangePassword = useAppSelector((state) => state.auth.mustChangePassword);

    const [currentPassword, setCurrentPassword] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');
    const [error, setError] = useState<ApiError | null>(null);
    const [mismatch, setMismatch] = useState(false);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        if (newPassword !== confirmPassword) {
            setMismatch(true);
            return;
        }

        setMismatch(false);

        try {
            await changePassword({ currentPassword, newPassword }).unwrap();
            router.replace('/');
        } catch (err) {
            setError(toApiError(err));
        }
    }

    // A general error is one that isn't about a single field
    const hasFieldErrors = error !== null && Object.keys(error.fieldErrors).length > 0;

    return (
        <Card className="w-full max-w-md p-8">
            {mustChangePassword && (
                <div className="mb-6">
                    <Alert tone="warning">
                        You need to change your password before you can continue. Until then, only this page and
                        sign out are available.
                    </Alert>
                </div>
            )}

            <h1 className="text-2xl font-bold tracking-tight">Choose a new password</h1>

            <form onSubmit={onSubmit} className="mt-6 space-y-5">
                {error && !hasFieldErrors && <Alert tone="error">{error.title}</Alert>}

                <TextField
                    label="Current password"
                    type="password"
                    autoComplete="current-password"
                    required
                    value={currentPassword}
                    onChange={(event) => setCurrentPassword(event.target.value)}
                    error={fieldError(error, 'currentPassword')}
                />

                <TextField
                    label="New password"
                    type="password"
                    autoComplete="new-password"
                    placeholder="12 to 128 characters"
                    required
                    value={newPassword}
                    onChange={(event) => setNewPassword(event.target.value)}
                    error={fieldError(error, 'newPassword')}
                />

                <TextField
                    label="Confirm new password"
                    type="password"
                    autoComplete="new-password"
                    required
                    value={confirmPassword}
                    onChange={(event) => setConfirmPassword(event.target.value)}
                    error={mismatch ? 'The passwords do not match.' : undefined}
                />

                <Button type="submit" loading={isLoading} fullWidth>
                    Change password
                </Button>
            </form>

            <p className="mt-5 text-center text-sm text-slate-500">
                Your other sessions will be signed out when the password changes.
            </p>
        </Card>
    );
}