'use client';

import { useState, type FormEvent } from 'react';
import { useRouter } from 'next/navigation';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import { useInviteUserMutation } from '@/lib/api/usersApi';
import { PageHeader } from '@/components/layout/PageHeader';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button, ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Spinner } from '@/components/ui/Spinner';
import { TextField } from '@/components/ui/TextField';
import { useAssignableRoles } from './useAssignableRoles';

export function InviteUserView() {
    const router = useRouter();
    const [inviteUser, { isLoading }] = useInviteUserMutation();
    const { roles, allowed, isLoading: rolesLoading, isError: rolesError } = useAssignableRoles();

    const [displayName, setDisplayName] = useState('');
    const [email, setEmail] = useState('');
    const [selected, setSelected] = useState<string[]>([]);
    const [error, setError] = useState<ApiError | null>(null);

    function toggle(roleId: string) {
        setSelected((current) =>
            current.includes(roleId) ? current.filter((id) => id !== roleId) : [...current, roleId],
        );
    }

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        try {
            const response = await inviteUser({
                email: email.trim(),
                displayName: displayName.trim(),
                roleIds: selected,
            }).unwrap();

            router.push(`/identity/users/${response.userId}?invited=1`);
        } catch (err) {
            setError(toApiError(err));
        }
    }

    // Some errors belong under one field
    const emailError =
        error?.code === 'identity.email_taken' || error?.code === 'identity.invalid_email'
            ? error.title
            : fieldError(error, 'email');

    const nameError =
        error?.code === 'identity.invalid_display_name' ? error.title : fieldError(error, 'displayName');

    const hasFieldError = Boolean(emailError || nameError);

    return (
        <>
            <PageHeader
                breadcrumb={[{ label: 'Users', href: '/identity/users' }, { label: 'Invite user' }]}
                title="Invite a user"
                description="We email them a link to set a password. Their account becomes active once they do."
            />

            <div className="grid items-start gap-6 lg:grid-cols-[minmax(0,1fr)_20rem]">
                <Card className="p-6">
                    <form onSubmit={onSubmit} className="space-y-6">
                        {error && !hasFieldError && <Alert tone="error">{error.title}</Alert>}

                        <div className="grid gap-5 sm:grid-cols-2">
                            <TextField
                                label="Display name"
                                placeholder="Full name"
                                required
                                value={displayName}
                                onChange={(event) => setDisplayName(event.target.value)}
                                error={nameError}
                            />

                            <TextField
                                label="Email"
                                type="email"
                                placeholder="name@company.com"
                                required
                                value={email}
                                onChange={(event) => setEmail(event.target.value)}
                                error={emailError}
                            />
                        </div>

                        <fieldset>
                            <legend className="text-sm font-semibold text-ink-900">Roles</legend>

                            {rolesLoading && (
                                <div className="mt-3 flex justify-center py-6 text-brand-700">
                                    <Spinner className="h-6 w-6" />
                                </div>
                            )}

                            {!allowed && (
                                <p className="mt-3 text-sm text-slate-500">
                                    You don&apos;t have permission to view roles, so the user is invited without one. You
                                    can assign roles later.
                                </p>
                            )}

                            {rolesError && (
                                <div className="mt-3">
                                    <Alert tone="error">The roles could not be loaded.</Alert>
                                </div>
                            )}

                            <div className="mt-3 space-y-3">
                                {roles.map(({ role, grantable }) => {
                                    const checked = selected.includes(role.id);

                                    return (
                                        <label
                                            key={role.id}
                                            className={`flex items-start gap-3 rounded-lg border p-4 ${grantable
                                                    ? `cursor-pointer hover:border-brand-600 ${checked ? 'border-brand-600 bg-brand-50' : 'border-slate-300'
                                                    }`
                                                    : 'cursor-not-allowed border-slate-200 bg-slate-50 opacity-60'
                                                }`}
                                        >
                                            <input
                                                type="checkbox"
                                                className="mt-1 h-4 w-4 accent-brand-700"
                                                checked={checked}
                                                disabled={!grantable}
                                                onChange={() => toggle(role.id)}
                                            />

                                            <span className="min-w-0">
                                                <span className="flex items-center gap-2 font-semibold">
                                                    {role.name}
                                                    {role.isSystem && <Badge>System</Badge>}
                                                </span>

                                                {role.description && (
                                                    <span className="mt-0.5 block text-sm text-slate-500">{role.description}</span>
                                                )}

                                                {!grantable && (
                                                    <span className="mt-1 block text-xs text-amber-700">
                                                        Includes permissions you do not hold.
                                                    </span>
                                                )}
                                            </span>
                                        </label>
                                    );
                                })}
                            </div>
                        </fieldset>

                        <div className="flex justify-end gap-3 border-t border-line pt-6">
                            <ButtonLink href="/identity/users" variant="secondary">
                                Cancel
                            </ButtonLink>

                            <Button type="submit" loading={isLoading}>
                                Send invitation
                            </Button>
                        </div>
                    </form>
                </Card>

                <div className="space-y-4">
                    <Card className="p-5">
                        <h2 className="font-bold">What happens next</h2>

                        <ol className="mt-3 list-decimal space-y-2 pl-5 text-sm text-slate-600">
                            <li>
                                The user appears in the list as <Badge tone="amber">Invited</Badge>.
                            </li>
                            <li>The email link is valid for 72 hours and works once.</li>
                            <li>
                                They set a password and become <Badge tone="green">Active</Badge>.
                            </li>
                        </ol>

                        <p className="mt-4 text-sm text-slate-500">Resending an invitation replaces the previous link.</p>
                    </Card>

                    <div className="rounded-xl bg-slate-100 p-5">
                        <h2 className="font-bold">You can only grant what you hold</h2>
                        <p className="mt-2 text-sm text-slate-600">
                            Roles that include permissions beyond your own are not available to you. For example, a
                            User Admin cannot assign Super Admin.
                        </p>
                    </div>
                </div>
            </div>
        </>
    );
}