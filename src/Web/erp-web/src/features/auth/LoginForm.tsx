'use client';

import Link from 'next/link';
import { useState, type FormEvent } from 'react';
import { useLoginMutation } from '@/lib/api/authApi';
import { toApiError, type ApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { TextField } from '@/components/ui/TextField';

function messageFor(error: ApiError): string {
    if (error.status === 401) return 'Invalid email or password.'; // one message for every cause, as in the API
    if (error.status === 429) return 'Too many attempts. Wait a minute and try again.';
    return error.title;
}

export function LoginForm() {
    const [login, { isLoading }] = useLoginMutation();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        try {
            // On success the session is saved in the store, and GuestGuard moves the user on
            await login({ email: email.trim(), password }).unwrap();
        } catch (err) {
            setError(messageFor(toApiError(err)));
        }
    }

    return (
        <form onSubmit={onSubmit} className="space-y-5">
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

            <TextField
                label="Password"
                type="password"
                autoComplete="current-password"
                placeholder="At least 12 characters"
                required
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                labelAction={
                    <Link href="/forgot-password" className="text-sm font-medium text-brand-700 hover:underline">
                        Forgot password?
                    </Link>
                }
            />

            <Button type="submit" loading={isLoading} fullWidth>
                Sign in
            </Button>
        </form>
    );
}