'use client';

import Link from 'next/link';
import { useState } from 'react';
import { ChevronRight, Plus } from 'lucide-react';
import type { ActiveStatus, PartyType, RoleType } from '@/lib/api/masterDataTypes';
import { useGetPartnersQuery, type PartnerListKind } from '@/lib/api/partnersApi';
import { formatDateTime } from '@/lib/format';
import { useDebouncedValue } from '@/lib/hooks/useDebouncedValue';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Avatar } from '@/components/ui/Avatar';
import { Badge } from '@/components/ui/Badge';
import { ButtonLink } from '@/components/ui/Button';
import { SearchInput } from '@/components/ui/SearchInput';
import { Select } from '@/components/ui/Select';
import { Td, Th, Tr } from '@/components/ui/Table';
import { ExportButton } from '../shared/ExportButton';
import { PagedCard } from '../shared/PagedCard';
import { StatusBadge } from '../shared/StatusBadge';

const texts: Record<PartnerListKind, { title: string; description: string; role?: RoleType }> = {
    'business-partners': {
        title: 'Business partners',
        description: 'Every organization and person you do business with. Customers and suppliers are roles of a partner.',
    },
    customers: {
        title: 'Customers',
        description: 'Business partners with the Customer role.',
        role: 'Customer',
    },
    suppliers: {
        title: 'Suppliers',
        description: 'Business partners with the Supplier role.',
        role: 'Supplier',
    },
};

export function PartnersListView({ kind }: { kind: PartnerListKind }) {
    const { can } = usePermissions();
    const { title, description, role: fixedRole } = texts[kind];

    const [text, setText] = useState('');
    const [role, setRole] = useState<RoleType | ''>('');
    const [status, setStatus] = useState<ActiveStatus | ''>('');
    const [partyType, setPartyType] = useState<PartyType | ''>('');
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);

    // The search runs when the person stops typing
    const filter = {
        text: useDebouncedValue(text.trim()),
        role: fixedRole ?? (role || undefined),
        status: status || undefined,
        partyType: partyType || undefined,
    };

    const query = useGetPartnersQuery({ kind, ...filter, page, size });
    const canOpen = can(P.BusinessPartnersView);

    return (
        <>
            <PageHeader
                title={title}
                description={description}
                action={
                    <div className="flex flex-wrap justify-end gap-3">
                        <ExportButton resource="business-partners" permission={P.BusinessPartnersExport} filter={filter} />
                        {can(P.BusinessPartnersCreate) && (
                            <ButtonLink href={`/master-data/business-partners/new${fixedRole ? `?role=${fixedRole}` : ''}`}>
                                <Plus className="h-4 w-4" aria-hidden="true" />
                                New {fixedRole?.toLowerCase() ?? 'partner'}
                            </ButtonLink>
                        )}
                    </div>
                }
            />

            <PagedCard
                what={`The ${title.toLowerCase()}`}
                query={query}
                empty={`No ${title.toLowerCase()} match your filters.`}
                onPageChange={setPage}
                onSizeChange={(next) => {
                    setSize(next);
                    setPage(1);
                }}
                toolbar={
                    <div className={`grid gap-3 ${fixedRole ? 'md:grid-cols-[1fr_11rem_11rem]' : 'md:grid-cols-2 xl:grid-cols-[1fr_11rem_11rem_11rem]'}`}>
                        <SearchInput
                            aria-label={`Search ${title.toLowerCase()}`}
                            placeholder="Search by name or code"
                            value={text}
                            onChange={(e) => {
                                setText(e.target.value);
                                setPage(1);
                            }}
                        />

                        {!fixedRole && (
                            <Select
                                aria-label="Filter by role"
                                value={role}
                                onChange={(e) => {
                                    setRole(e.target.value as RoleType | '');
                                    setPage(1);
                                }}
                            >
                                <option value="">All roles</option>
                                <option value="Customer">Customer</option>
                                <option value="Supplier">Supplier</option>
                            </Select>
                        )}

                        <Select
                            aria-label="Filter by type"
                            value={partyType}
                            onChange={(e) => {
                                setPartyType(e.target.value as PartyType | '');
                                setPage(1);
                            }}
                        >
                            <option value="">All types</option>
                            <option value="Organization">Organization</option>
                            <option value="Person">Person</option>
                        </Select>

                        <Select
                            aria-label="Filter by status"
                            value={status}
                            onChange={(e) => {
                                setStatus(e.target.value as ActiveStatus | '');
                                setPage(1);
                            }}
                        >
                            <option value="">All statuses</option>
                            <option value="Active">Active</option>
                            <option value="Inactive">Inactive</option>
                        </Select>
                    </div>
                }
                head={
                    <>
                        <Th>Partner</Th>
                        <Th>Type</Th>
                        <Th>Roles</Th>
                        <Th>Status</Th>
                        <Th>Last change</Th>
                        <Th className="w-12">
                            <span className="sr-only">Open</span>
                        </Th>
                    </>
                }
                row={(partner) => {
                    const href = `/master-data/business-partners/${partner.id}`;

                    return (
                        <Tr key={partner.id} className="hover:bg-slate-50">
                            <Td>
                                <div className="flex items-center gap-3">
                                    <Avatar name={partner.displayName} muted={partner.status === 'Inactive'} />
                                    <div className="min-w-0">
                                        {canOpen ? (
                                            <Link
                                                href={href}
                                                className="block truncate font-semibold text-ink-900 hover:text-brand-700"
                                            >
                                                {partner.displayName}
                                            </Link>
                                        ) : (
                                            <p className="truncate font-semibold text-ink-900">{partner.displayName}</p>
                                        )}
                                        <p className="truncate text-slate-500">{partner.partnerCode}</p>
                                    </div>
                                </div>
                            </Td>
                            <Td>{partner.partyType}</Td>
                            <Td>
                                {partner.enabledRoles.length > 0 ? (
                                    <div className="flex flex-wrap gap-1.5">
                                        {partner.enabledRoles.map((name) => (
                                            <Badge key={name} tone="blue">
                                                {name}
                                            </Badge>
                                        ))}
                                    </div>
                                ) : (
                                    <span className="text-slate-500">No roles</span>
                                )}
                            </Td>
                            <Td>
                                <StatusBadge status={partner.status} />
                            </Td>
                            <Td>{formatDateTime(partner.updatedAt)}</Td>
                            <Td className="text-right">
                                {canOpen && (
                                    <Link
                                        href={href}
                                        aria-label={`Open ${partner.displayName}`}
                                        className="inline-flex text-slate-400 hover:text-brand-700"
                                    >
                                        <ChevronRight className="h-5 w-5" aria-hidden="true" />
                                    </Link>
                                )}
                            </Td>
                        </Tr>
                    );
                }}
            />
        </>
    );
}
