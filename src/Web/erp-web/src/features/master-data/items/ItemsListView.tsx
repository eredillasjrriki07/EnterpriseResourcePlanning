'use client';

import Link from 'next/link';
import { useState } from 'react';
import { ChevronRight, Plus } from 'lucide-react';
import { useGetItemsQuery } from '@/lib/api/itemsApi';
import type { ActiveStatus, ItemType } from '@/lib/api/masterDataTypes';
import { formatDateTime } from '@/lib/format';
import { useDebouncedValue } from '@/lib/hooks/useDebouncedValue';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { ButtonLink } from '@/components/ui/Button';
import { SearchInput } from '@/components/ui/SearchInput';
import { Select } from '@/components/ui/Select';
import { Td, Th, Tr } from '@/components/ui/Table';
import { CategorySelect } from '../categories/CategorySelect';
import { ExportButton } from '../shared/ExportButton';
import { PagedCard } from '../shared/PagedCard';
import { StatusBadge } from '../shared/StatusBadge';
import { label } from '../shared/text';
import { useCategories } from './useCategories';

export function ItemsListView() {
    const { can } = usePermissions();
    const { allowed: seesCategories, categories } = useCategories();

    const [text, setText] = useState('');
    const [itemType, setItemType] = useState<ItemType | ''>('');
    const [categoryId, setCategoryId] = useState('');
    const [status, setStatus] = useState<ActiveStatus | ''>('');
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);

    // The search runs when the person stops typing
    const filter = {
        text: useDebouncedValue(text.trim()),
        itemType: itemType || undefined,
        categoryId: categoryId || undefined,
        status: status || undefined,
    };

    const query = useGetItemsQuery({ ...filter, page, size });

    return (
        <>
            <PageHeader
                title="Items"
                description="The products and services you buy, sell and keep in stock."
                action={
                    <div className="flex flex-wrap justify-end gap-3">
                        <ExportButton resource="items" permission={P.ItemsExport} filter={filter} />
                        {can(P.ItemsCreate) && (
                            <ButtonLink href="/master-data/items/new">
                                <Plus className="h-4 w-4" aria-hidden="true" />
                                New item
                            </ButtonLink>
                        )}
                    </div>
                }
            />

            <PagedCard
                what="The items"
                query={query}
                empty="No items match your filters."
                onPageChange={setPage}
                onSizeChange={(next) => {
                    setSize(next);
                    setPage(1);
                }}
                toolbar={
                    <div
                        className={`grid gap-3 ${seesCategories ? 'md:grid-cols-2 xl:grid-cols-[1fr_14rem_10rem_10rem]' : 'md:grid-cols-[1fr_10rem_10rem]'}`}
                    >
                        <SearchInput
                            aria-label="Search items"
                            placeholder="Search by name, code or barcode"
                            value={text}
                            onChange={(e) => {
                                setText(e.target.value);
                                setPage(1);
                            }}
                        />

                        {seesCategories && (
                            <CategorySelect
                                ariaLabel="Filter by category"
                                categories={categories}
                                includeInactive
                                empty="All categories"
                                value={categoryId}
                                onChange={(id) => {
                                    setCategoryId(id);
                                    setPage(1);
                                }}
                            />
                        )}

                        <Select
                            aria-label="Filter by type"
                            value={itemType}
                            onChange={(e) => {
                                setItemType(e.target.value as ItemType | '');
                                setPage(1);
                            }}
                        >
                            <option value="">All types</option>
                            <option value="Stocked">Stocked</option>
                            <option value="NonStock">Non-stock</option>
                            <option value="Service">Service</option>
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
                        <Th>Item</Th>
                        <Th>Type</Th>
                        <Th>Category</Th>
                        <Th>Base unit</Th>
                        <Th>Status</Th>
                        <Th>Last change</Th>
                        <Th className="w-12">
                            <span className="sr-only">Open</span>
                        </Th>
                    </>
                }
                row={(item) => (
                    <Tr key={item.id} className="hover:bg-slate-50">
                        <Td>
                            <Link
                                href={`/master-data/items/${item.id}`}
                                className="font-semibold text-ink-900 hover:text-brand-700"
                            >
                                {item.name}
                            </Link>
                            <p className="text-slate-500">{item.itemCode}</p>
                        </Td>
                        <Td>{label(item.itemType)}</Td>
                        <Td>{item.categoryName ?? '—'}</Td>
                        <Td>{item.baseUomCode ?? '—'}</Td>
                        <Td>
                            <StatusBadge status={item.status} />
                        </Td>
                        <Td>{formatDateTime(item.updatedAt)}</Td>
                        <Td className="text-right">
                            <Link
                                href={`/master-data/items/${item.id}`}
                                aria-label={`Open ${item.name}`}
                                className="inline-flex text-slate-400 hover:text-brand-700"
                            >
                                <ChevronRight className="h-5 w-5" aria-hidden="true" />
                            </Link>
                        </Td>
                    </Tr>
                )}
            />
        </>
    );
}
