'use client';

import type { RoleListItem } from '@/lib/api/types';
import { Badge } from '@/components/ui/Badge';
import { Card } from '@/components/ui/Card';

interface RoleListProps {
    roles: RoleListItem[];
    selectedId: string | null;
    onSelect: (id: string) => void;
}

export function RoleList({ roles, selectedId, onSelect }: RoleListProps) {
    return (
        <Card className="p-2">
            <ul className="space-y-1" aria-label="Roles">
                {roles.map((role) => {
                    const active = role.id === selectedId;

                    return (
                        <li key={role.id}>
                            <button
                                type="button"
                                aria-current={active ? 'true' : undefined}
                                onClick={() => onSelect(role.id)}
                                className={`block w-full rounded-lg border px-3 py-2.5 text-left transition-colors ${active ? 'border-brand-200 bg-brand-100' : 'border-transparent hover:bg-slate-50'
                                    }`}
                            >
                                <span className="flex items-center gap-2">
                                    <span className="font-semibold">{role.name}</span>
                                    {role.isSystem && <Badge>System</Badge>}
                                </span>

                                {role.description && (
                                    <span className="mt-0.5 block truncate text-sm text-slate-500">{role.description}</span>
                                )}
                            </button>
                        </li>
                    );
                })}
            </ul>

            <p className="px-3 pb-2 pt-4 text-sm text-slate-500">
                Business roles such as Purchaser or Stock Clerk are added with each module.
            </p>
        </Card>
    );
}