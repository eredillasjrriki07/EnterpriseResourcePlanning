'use client';

import { useState, type FormEvent } from 'react';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import type { UserDetails } from '@/lib/api/types';
import { useUpdateUserMutation } from '@/lib/api/usersApi';
import { useToast } from '@/lib/hooks/useToast';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';

interface ProfilePanelProps {
    user: UserDetails;
    canEdit: boolean;
    onReload: () => void;
}

// The parent gives this panel key={user.version}, so the form starts again from the saved
// values after every save, and after every reload that brings a new version.
export function ProfilePanel({ user, canEdit, onReload }: ProfilePanelProps) {
    const [updateUser, { isLoading }] = useUpdateUserMutation();
    const toast = useToast();
    const [displayName, setDisplayName] = useState(user.displayName);
    const [error, setError] = useState<ApiError | null>(null);

    const dirty = displayName.trim() !== user.displayName;

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError(null);

        try {
            await updateUser({ id: user.id, displayName: displayName.trim(), version: user.version }).unwrap();

            // A toast, because this panel starts again when the new version arrives, and a message
            // inside it would disappear at once
            toast.success('Saved.');
        } catch (err) {
            setError(toApiError(err));
        }
    }

    const nameError =
        error?.code === 'identity.invalid_display_name' ? error.title : fieldError(error, 'displayName');

    const conflict = error?.code === 'identity.concurrency_conflict';

    return (
        <Panel title="Profile">
            <form onSubmit={onSubmit} className="space-y-5">
                {conflict && (
                    <Alert
                        tone="warning"
                        action={
                            <button type="button" onClick={onReload} className="font-semibold underline">
                                Reload
                            </button>
                        }
                    >
                        Someone else changed this user while you were editing. Reload to see the latest version.
                    </Alert>
                )}

                {error && !conflict && !nameError && <Alert tone="error">{error.title}</Alert>}

                <TextField
                    label="Display name"
                    value={displayName}
                    readOnly={!canEdit}
                    onChange={(event) => setDisplayName(event.target.value)}
                    error={nameError}
                />

                <TextField
                    label="Email"
                    type="email"
                    value={user.email}
                    readOnly
                    hint="The email address cannot be changed."
                />

                {canEdit && (
                    <div className="flex justify-end">
                        <Button type="submit" loading={isLoading} disabled={!dirty}>
                            Save changes
                        </Button>
                    </div>
                )}
            </form>
        </Panel>
    );
}