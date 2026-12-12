'use client';

import Link from 'next/link';
import { useState, type FormEvent } from 'react';
import { useForgotPasswordMutation } from '@/lib/api/authApi';
import { toApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { TextField } from '@/components/ui/TextField';

export function ForgotPasswordCard() {
    const [forgotPassword, { isLoading }] = useForgotPasswordMutation();
    const [email, setEmail] = useState('');
    const [sent, setSent] = useState(false);
    const [error, setError] = useState<string | null>(null);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        try {
            await forgotPassword({ email: email.trim() }).unwrap();
            setSent(true);
        } catch (err) {
            const apiError = toApiError(err);

            setError(
                apiError.status === 429
                    ? 'Too many reset requests for this address. Try again later.'
                    : apiError.title,
            );
        }
    }

    if (sent) {
        return (
            <Card className="w-full max-w-md p-8">
                <h1 className="text-2xl font-bold tracking-tight">Check your email</h1>

                <div className="mt-4">
                    {/* The same message whether or not the account exists, so this page can't be used to find out */}
                    <Alert tone="success">
                        If an account exists for <strong>{email.trim()}</strong>, a link to choose a new password is
                        on its way. The link works once and expires 1 hour after it was sent. If you ask for more than
                        one, only the newest link works.
                    </Alert>
                </div>

                <p className="mt-5 text-sm text-slate-500">
                    Nothing arrived? Check your spam folder, or ask your administrator.
                </p>

                <Link href="/login" className="mt-5 inline-block text-sm font-medium text-brand-700 hover:underline">
                    Back to sign in
                </Link>
            </Card>
        );
    }

    return (
        <Card className="w-full max-w-md p-8">
            <h1 className="text-2xl font-bold tracking-tight">Reset your password</h1>
            <p className="mt-2 text-slate-500">
                Enter your email address and we will send you a link to choose a new password.
            </p>

            <form onSubmit={onSubmit} className="mt-6 space-y-5">
                {error && <Alert tone="error">{error}</Alert>}

                <TextField
                    label="Email"
                    type="email"
                    autoComplete="username"
                    placeholder="name@company.com"
                    required
                    value={email}
                    onChange={(event) => setEmail(event.target.value)}
                />

                <Button type="submit" loading={isLoading} fullWidth>
                    Send reset link
                </Button>
            </form>
        </Card>
    );
}