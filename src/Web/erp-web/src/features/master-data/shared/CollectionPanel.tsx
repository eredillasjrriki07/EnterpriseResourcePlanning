'use client';

import { useState, type ReactNode } from 'react';
import { Plus } from 'lucide-react';
import { Button } from '@/components/ui/Button';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';
import { Panel } from '@/components/ui/Panel';
import { Table, Td, Th, Tr } from '@/components/ui/Table';
import { FormError } from './FormError';
import { useSubmit } from './useSubmit';

export interface Column<T> {
    header: string;
    cell: (row: T) => ReactNode;
}

interface CollectionPanelProps<T> {
    title: string;
    description?: string;
    rows: T[];
    columns: Column<T>[];
    empty: string;
    nameOf: (row: T) => string; // for the buttons and the confirmation
    addLabel?: string;
    onAdd?: () => void; // leave a handler out, and its button is not there
    onEdit?: (row: T) => void;
    canEditRow?: (row: T) => boolean;
    onRemove?: (row: T) => Promise<unknown>;
    rowAction?: (row: T) => ReactNode; // any other button
}

// The parts of a record (addresses, identifiers, ...) as a table with add, edit and remove
export function CollectionPanel<T extends { id: string }>({
    title,
    description,
    rows,
    columns,
    empty,
    nameOf,
    addLabel = 'Add',
    onAdd,
    onEdit,
    canEditRow = () => true,
    onRemove,
    rowAction,
}: CollectionPanelProps<T>) {
    const [removing, setRemoving] = useState<T | null>(null);
    const { submit, busy, error } = useSubmit();
    const hasActions = Boolean(onEdit || onRemove || rowAction);

    async function confirmRemove() {
        if (!removing || !onRemove) return;

        await submit(() => onRemove(removing), 'Removed.');
        setRemoving(null);
    }

    return (
        <Panel
            title={title}
            description={description}
            flush
            action={
                onAdd && (
                    <Button variant="secondary" size="sm" onClick={onAdd}>
                        <Plus className="h-4 w-4" aria-hidden="true" />
                        {addLabel}
                    </Button>
                )
            }
        >
            {error && (
                <div className="p-6">
                    <FormError error={error} />
                </div>
            )}

            {rows.length === 0 ? (
                <p className="p-6 text-sm text-slate-500">{empty}</p>
            ) : (
                <Table compact>
                    <thead>
                        <tr>
                            {columns.map((column) => (
                                <Th key={column.header}>{column.header}</Th>
                            ))}
                            {hasActions && (
                                <Th>
                                    <span className="sr-only">Actions</span>
                                </Th>
                            )}
                        </tr>
                    </thead>

                    <tbody>
                        {rows.map((row) => (
                            <Tr key={row.id}>
                                {columns.map((column) => (
                                    <Td key={column.header}>{column.cell(row)}</Td>
                                ))}

                                {hasActions && (
                                    <Td>
                                        <div className="flex justify-end gap-2">
                                            {rowAction?.(row)}

                                            {onEdit && canEditRow(row) && (
                                                <Button
                                                    variant="secondary"
                                                    size="sm"
                                                    aria-label={`Edit ${nameOf(row)}`}
                                                    onClick={() => onEdit(row)}
                                                >
                                                    Edit
                                                </Button>
                                            )}

                                            {onRemove && (
                                                <Button
                                                    variant="secondary"
                                                    size="sm"
                                                    aria-label={`Remove ${nameOf(row)}`}
                                                    onClick={() => setRemoving(row)}
                                                >
                                                    Remove
                                                </Button>
                                            )}
                                        </div>
                                    </Td>
                                )}
                            </Tr>
                        ))}
                    </tbody>
                </Table>
            )}

            <ConfirmDialog
                open={removing !== null}
                title={removing ? `Remove ${nameOf(removing)}?` : ''}
                confirmLabel="Remove"
                tone="danger"
                loading={busy}
                onConfirm={confirmRemove}
                onCancel={() => setRemoving(null)}
            >
                This cannot be undone.
            </ConfirmDialog>
        </Panel>
    );
}
