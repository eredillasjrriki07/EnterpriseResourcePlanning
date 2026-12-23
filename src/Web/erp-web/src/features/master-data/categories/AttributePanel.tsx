'use client';

import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { AllowedValue, AttributeDefinition } from '@/lib/api/masterDataTypes';
import { useSetAttributeActiveMutation, useUpdateAttributeMutation } from '@/lib/api/categoriesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Button } from '@/components/ui/Button';
import { Checkbox } from '@/components/ui/Checkbox';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';
import { ActiveButton } from '../shared/ActiveButton';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { StatusBadge } from '../shared/StatusBadge';
import { label as nameOf } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';
import { AllowedValueDialog } from './AttributeDialogs';
import { CategoryPicker } from './CategoryPicker';
import type { FlatCategory } from './tree';

interface AttributePanelProps {
    attribute: AttributeDefinition;
    categories: FlatCategory[];
    onReload: () => void;
}

// The parent gives this a key with the version, so the form starts again from the saved values
export function AttributePanel({ attribute, categories, onReload }: AttributePanelProps) {
    const { can } = usePermissions();
    const [updateAttribute] = useUpdateAttributeMutation();
    const [setActive, { isLoading: changing }] = useSetAttributeActiveMutation();
    const { submit, busy, error } = useSubmit();

    const [label, setLabel] = useState(attribute.label);
    const [isRequired, setIsRequired] = useState(attribute.isRequired);
    const [categoryIds, setCategoryIds] = useState(attribute.applicableCategoryIds);
    const [open, setOpen] = useState<AllowedValue | 'new' | null>(null);

    const active = attribute.status === 'Active';
    const canEdit = active && can(P.ItemCategoriesUpdate);

    const dirty =
        label.trim() !== attribute.label ||
        isRequired !== attribute.isRequired ||
        [...categoryIds].sort().join() !== [...attribute.applicableCategoryIds].sort().join();

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        await submit(
            () =>
                updateAttribute({
                    id: attribute.id,
                    label: label.trim(),
                    isRequired,
                    applicableCategoryIds: categoryIds,
                    version: attribute.version,
                }).unwrap(),
            'Saved.',
        );
    }

    return (
        <div className="space-y-6">
            <Panel
                title={attribute.label}
                description={`${attribute.code} · ${nameOf(attribute.dataType)}`}
                action={
                    <div className="flex items-center gap-3">
                        <StatusBadge status={attribute.status} />
                        <ActiveButton
                            name={attribute.label}
                            size="sm"
                            active={active}
                            canDeactivate={can(P.ItemCategoriesDeactivate)}
                            canReactivate={can(P.ItemCategoriesReactivate)}
                            busy={changing}
                            onChange={(next) =>
                                submit(
                                    () => setActive({ id: attribute.id, active: next }).unwrap(),
                                    next ? 'Attribute reactivated.' : 'Attribute deactivated.',
                                )
                            }
                        >
                            It is no longer asked for on items.
                        </ActiveButton>
                    </div>
                }
            >
                <form onSubmit={onSubmit} className="space-y-5">
                    <FormError error={error} shown={['label']} onReload={onReload} />

                    <TextField
                        label="Label"
                        required
                        readOnly={!canEdit}
                        value={label}
                        onChange={(e) => setLabel(e.target.value)}
                        error={fieldError(error, 'label')}
                    />

                    <Checkbox
                        label="Required"
                        hint="Items must have a value for it."
                        disabled={!canEdit}
                        checked={isRequired}
                        onChange={(e) => setIsRequired(e.target.checked)}
                    />

                    <CategoryPicker
                        categories={categories}
                        selected={categoryIds}
                        disabled={!canEdit}
                        onChange={setCategoryIds}
                    />

                    {canEdit && (
                        <div className="flex justify-end">
                            <Button type="submit" loading={busy} disabled={!dirty}>
                                Save changes
                            </Button>
                        </div>
                    )}
                </form>
            </Panel>

            {attribute.dataType === 'Lookup' && (
                <CollectionPanel
                    title="Values"
                    rows={attribute.allowedValues.map((value) => ({ ...value, id: value.code }))}
                    empty="There are no values yet. Items can't use this attribute until you add one."
                    nameOf={(value) => value.label}
                    addLabel="Add value"
                    onAdd={canEdit ? () => setOpen('new') : undefined}
                    onEdit={canEdit ? setOpen : undefined}
                    columns={[
                        { header: 'Label', cell: (value) => <span className="font-semibold">{value.label}</span> },
                        { header: 'Code', cell: (value) => <span className="font-mono text-xs">{value.code}</span> },
                        { header: 'Order', cell: (value) => value.sortOrder },
                        {
                            header: 'Status',
                            cell: (value) => <StatusBadge status={value.isActive ? 'Active' : 'Inactive'} />,
                        },
                    ]}
                />
            )}

            {open && (
                <AllowedValueDialog attribute={attribute} value={open === 'new' ? null : open} onClose={() => setOpen(null)} />
            )}
        </div>
    );
}
