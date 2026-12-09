'use client';

import { useState, type FormEvent } from 'react';
import { useChangePasswordMutation } from '@/lib/api/authApi';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';

export function AccountPasswordCard() {
    const [changePassword, { isLoading }] = useChangePasswordMutation();

    const [currentPassword, setCurrentPassword] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');
    const [error, setError] = useState<ApiError | null>(null);
    const [mismatch, setMismatch] = useState(false);
    const [done, setDone] = useState(false);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);
        setDone(false);

        if (newPassword !== confirmPassword) {
            setMismatch(true);
            return;
        }

        setMismatch(false);

        try {
            await changePassword({ currentPassword, newPassword }).unwrap();

            setCurrentPassword('');
            setNewPassword('');
            setConfirmPassword('');
            setDone(true);
        } catch (err) {
            setError(toApiError(err));
        }
    }

    // A general error is one that isn't about a single field
    const hasFieldErrors = error !== null && Object.keys(error.fieldErrors).length > 0;

    return (
        <Panel title="Change password">
            <form onSubmit={onSubmit} className="space-y-5">
                {done && (
                    <Alert tone="success">Your password was changed. Your other devices were signed out.</Alert>
                )}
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

                <div className="grid gap-5 sm:grid-cols-2">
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
                </div>

                <div className="flex items-center justify-between gap-4">
                    <p className="text-sm text-slate-500">Your other devices are signed out when you change it.</p>

                    <Button type="submit" loading={isLoading}>
                        Update password
                    </Button>
                </div>
            </form>
        </Panel>
    );
}