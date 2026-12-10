'use client';

import type { PermissionInfo } from '@/lib/api/types';
import { actionLabel, groupPermissions } from '@/lib/permissionCodes';
import { Card } from '@/components/ui/Card';

interface PermissionPickerProps {
    permissions: PermissionInfo[];
    selected: ReadonlySet<string>; // the permissions the role has, as edited
    held: ReadonlySet<string>; // the permissions the signed-in person holds
    readOnly: boolean;
    onToggle: (code: string) => void;
}

export function PermissionPicker({ permissions, selected, held, readOnly, onToggle }: PermissionPickerProps) {
    const groups = groupPermissions(permissions);

    if (groups.length === 0) {
        return <Card className="p-6 text-sm text-slate-500">There are no permissions to show.</Card>;
    }

    return (
        <div className="space-y-4">
            {groups.map((group) => (
                <Card key={group.key} className="overflow-hidden">
                    <div className="border-b border-line bg-slate-100 px-5 py-3 font-mono text-sm font-semibold">
                        {group.key}
                    </div>

                    <ul>
                        {group.items.map((permission) => {
                            const checked = selected.has(permission.code);

                            // Granting a permission you don't hold is refused by the API. Taking one away is allowed.
                            const cannotGrant = !held.has(permission.code) && !checked;
                            const disabled = readOnly || cannotGrant;

                            return (
                                <li key={permission.code} className="border-t border-line first:border-t-0">
                                    <label
                                        className={`flex items-start gap-3 px-5 py-3 ${disabled ? 'cursor-not-allowed opacity-60' : 'cursor-pointer hover:bg-slate-50'
                                            }`}
                                        title={
                                            cannotGrant && !readOnly ? 'You can only grant permissions you hold yourself.' : undefined
                                        }
                                    >
                                        <input
                                            type="checkbox"
                                            className="mt-1 h-4 w-4 accent-brand-700"
                                            checked={checked}
                                            disabled={disabled}
                                            onChange={() => onToggle(permission.code)}
                                        />

                                        <span className="min-w-0">
                                            <span className="block font-semibold">{actionLabel(permission.code)}</span>

                                            {permission.description && (
                                                <span className="block text-sm text-slate-500">{permission.description}</span>
                                            )}
                                        </span>
                                    </label>
                                </li>
                            );
                        })}
                    </ul>
                </Card>
            ))}
        </div>
    );
}