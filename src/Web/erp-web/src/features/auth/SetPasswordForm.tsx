'use client';

import { useState, type FormEvent } from 'react';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { TextField } from '@/components/ui/TextField';

interface SetPasswordFormProps {
    title: string;
    intro: string;
    email?: string | null; // shown read-only, when we know it
    submitLabel: string;
    footnote: string;
    // The name the API uses for the password in its error answers
    passwordField: 'password' | 'newPassword';
    // Shown when the API says the link is not valid (expired, already used, or replaced)
    linkProblem: string;
    // Calls the API. It must throw when the API answers with an error.
    submit: (password: string) => Promise<void>;
    onDone: () => void;
}

export function SetPasswordForm({
    title,
    intro,
    email,
    submitLabel,
    footnote,
    passwordField,
    linkProblem,
    submit,
    onDone,
}: SetPasswordFormProps) {
    const [password, setPassword] = useState('');
    const [confirm, setConfirm] = useState('');
    const [error, setError] = useState<ApiError | null>(null);
    const [mismatch, setMismatch] = useState(false);
    const [saving, setSaving] = useState(false);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        if (password !== confirm) {
            setMismatch(true);
            return;
        }

        setMismatch(false);
        setSaving(true);

        try {
            await submit(password);
            onDone();
        } catch (err) {
            setError(toApiError(err));
        } finally {
            setSaving(false);
        }
    }

    const linkInvalid = error?.code === 'auth.invalid_link';
    const hasFieldErrors = error !== null && Object.keys(error.fieldErrors).length > 0;

    return (
        <Card className="w-full max-w-md p-8">
            <h1 className="text-2xl font-bold tracking-tight">{title}</h1>
            <p className="mt-2 text-slate-500">{intro}</p>

            <form onSubmit={onSubmit} className="mt-6 space-y-5">
                {linkInvalid && <Alert tone="error">{linkProblem}</Alert>}
                {error && !linkInvalid && !hasFieldErrors && <Alert tone="error">{error.title}</Alert>}

                {email && <TextField label="Email" type="email" value={email} readOnly />}

                <TextField
                    label="New password"
                    type="password"
                    autoComplete="new-password"
                    placeholder="12 to 128 characters"
                    required
                    value={password}
                    onChange={(event) => setPassword(event.target.value)}
                    error={fieldError(error, passwordField)}
                />

                <TextField
                    label="Confirm password"
                    type="password"
                    autoComplete="new-password"
                    required
                    value={confirm}
                    onChange={(event) => setConfirm(event.target.value)}
                    error={mismatch ? 'The passwords do not match.' : undefined}
                />

                <div className="rounded-lg bg-slate-100 p-4 text-sm text-slate-600">
                    <p className="font-semibold text-ink-900">Password rules</p>
                    <ul className="mt-2 list-disc space-y-1 pl-5">
                        <li>12 to 128 characters. No special characters or numbers required.</li>
                        <li>Not a commonly used password, and not your email address.</li>
                    </ul>
                </div>

                <Button type="submit" loading={saving} fullWidth>
                    {submitLabel}
                </Button>
            </form>

            <p className="mt-5 text-center text-sm text-slate-500">{footnote}</p>
        </Card>
    );
}