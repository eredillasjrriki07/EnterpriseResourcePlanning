'use client';

import { useState } from 'react';
import type { PartnerListItem, PartyType } from '@/lib/api/masterDataTypes';
import { useGetPartnersQuery, type PartnerListKind } from '@/lib/api/partnersApi';
import { useDebouncedValue } from '@/lib/hooks/useDebouncedValue';
import { Button } from '@/components/ui/Button';
import { TextField } from '@/components/ui/TextField';

interface PartnerPickerProps {
    label: string;
    kind?: PartnerListKind;
    partyType?: PartyType;
    excludeId?: string;
    value: PartnerListItem | null;
    onChange: (partner: PartnerListItem | null) => void;
}

// Search for an active partner and choose one
export function PartnerPicker({
    label,
    kind = 'business-partners',
    partyType,
    excludeId,
    value,
    onChange,
}: PartnerPickerProps) {
    const [text, setText] = useState('');
    const search = useDebouncedValue(text.trim());

    const { data, isFetching } = useGetPartnersQuery(
        { kind, partyType, text: search, status: 'Active', page: 1, size: 10 },
        { skip: value !== null || search === '' },
    );

    if (value) {
        return (
            <div>
                <p className="text-sm font-semibold text-ink-900">{label}</p>
                <div className="mt-2 flex items-center justify-between gap-3 rounded-lg border border-slate-300 px-3.5 py-2 text-sm">
                    <span className="min-w-0 truncate">
                        <span className="font-semibold">{value.displayName}</span>{' '}
                        <span className="text-slate-500">{value.partnerCode}</span>
                    </span>
                    <Button variant="secondary" size="sm" onClick={() => onChange(null)}>
                        Change
                    </Button>
                </div>
            </div>
        );
    }

    const found = search && text.trim() === search ? data?.items.filter((partner) => partner.id !== excludeId) : undefined;

    return (
        <div>
            <TextField
                label={label}
                type="search"
                placeholder="Search by name or code"
                value={text}
                onChange={(e) => setText(e.target.value)}
            />

            {found && !isFetching && (
                <ul aria-label="Results" className="mt-2 max-h-52 overflow-y-auto rounded-lg border border-line">
                    {found.length === 0 && <li className="px-3.5 py-2.5 text-sm text-slate-500">Nothing found.</li>}

                    {found.map((partner) => (
                        <li key={partner.id} className="border-t border-line first:border-t-0">
                            <button
                                type="button"
                                onClick={() => onChange(partner)}
                                className="block w-full px-3.5 py-2.5 text-left text-sm hover:bg-slate-50"
                            >
                                <span className="font-semibold">{partner.displayName}</span>{' '}
                                <span className="text-slate-500">{partner.partnerCode}</span>
                            </button>
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
}
