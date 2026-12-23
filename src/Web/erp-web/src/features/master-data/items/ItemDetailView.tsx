'use client';

import { useParams } from 'next/navigation';
import { useState } from 'react';
import { toApiError, type ApiError } from '@/lib/api/errors';
import { useDeactivateItemMutation, useGetItemQuery, useReactivateItemMutation } from '@/lib/api/itemsApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { useToast } from '@/lib/hooks/useToast';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { HistoryPanel } from '../audit/HistoryPanel';
import { ActiveButton } from '../shared/ActiveButton';
import { AttachmentsPanel } from '../shared/AttachmentsPanel';
import { FormError } from '../shared/FormError';
import { Loading } from '../shared/Loading';
import { RecordHeader } from '../shared/RecordHeader';
import { RecordMissing } from '../shared/RecordMissing';
import { label } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';
import { ItemDetailsPanel } from './ItemDetailsPanel';
import { ItemIdentifiersPanel } from './ItemIdentifiersPanel';
import { PackagingPanel, UnitProfilePanel } from './ItemUnitsPanels';
import { ReactivateItemDialog } from './ReactivateItemDialog';
import { SupplierReferencesPanel } from './SupplierReferencesPanel';

const list = { label: 'Items', href: '/master-data/items' };

export function ItemDetailView() {
    const { id } = useParams<{ id: string }>();
    const { can } = usePermissions();
    const toast = useToast();
    const { currentData: item, isError, error, refetch } = useGetItemQuery(id);
    const [deactivate, { isLoading: deactivating }] = useDeactivateItemMutation();
    const [reactivate, { isLoading: reactivating }] = useReactivateItemMutation();
    const { submit, error: actionError } = useSubmit();
    const [problem, setProblem] = useState<ApiError | null>(null); // why reactivating was refused

    if (!item) {
        return isError ? <RecordMissing what="item" back={list} error={error} onRetry={refetch} /> : <Loading />;
    }

    const active = item.status === 'Active';
    const canEdit = active && can(P.ItemsUpdate);

    async function onReactivate(itemId: string) {
        try {
            await reactivate({ itemId }).unwrap();
            toast.success('The item was reactivated.');
        } catch (err) {
            setProblem(toApiError(err));
        }
    }

    return (
        <>
            <RecordHeader
                list={list}
                name={item.name}
                status={item.status}
                subtitle={`${item.itemCode} · ${label(item.itemType)}`}
            >
                <ActiveButton
                    name={item.name}
                    active={active}
                    canDeactivate={can(P.ItemsDeactivate)}
                    canReactivate={can(P.ItemsReactivate)}
                    busy={deactivating || reactivating}
                    onChange={(next) =>
                        next
                            ? onReactivate(item.id)
                            : submit(() => deactivate(item.id).unwrap(), 'The item was deactivated.')
                    }
                >
                    It can no longer be changed or chosen for new documents until you reactivate it.
                </ActiveButton>
            </RecordHeader>

            <FormError error={actionError} />

            <div className="mt-6 grid grid-cols-1 items-start gap-6 xl:grid-cols-[minmax(0,1fr)_20rem]">
                <div className="space-y-6">
                    <ItemDetailsPanel key={item.version} item={item} canEdit={canEdit} onReload={refetch} />
                    <PackagingPanel item={item} canEdit={canEdit} />
                    <SupplierReferencesPanel item={item} />
                    <ItemIdentifiersPanel item={item} canEdit={canEdit} />
                    <AttachmentsPanel ownerType="Item" ownerId={item.id} />
                </div>

                <div className="space-y-6">
                    <UnitProfilePanel item={item} canEdit={canEdit} />
                    <HistoryPanel subjectType="Item" subjectId={item.id} version={item.version} />
                </div>
            </div>

            {problem && <ReactivateItemDialog item={item} reason={problem} onClose={() => setProblem(null)} />}
        </>
    );
}
