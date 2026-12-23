'use client';

import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { Unit, UomClass } from '@/lib/api/masterDataTypes';
import { useRenameUomClassMutation, useSetUnitActiveMutation, useSetUomClassActiveMutation } from '@/lib/api/unitsApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';
import { ActiveButton } from '../shared/ActiveButton';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { StatusBadge } from '../shared/StatusBadge';
import { useSubmit } from '../shared/useSubmit';
import { UnitDialog } from './UnitDialogs';

// The parent gives this key={uomClass.version}, so the form starts again from the saved values
export function ClassPanel({ uomClass, onReload }: { uomClass: UomClass; onReload: () => void }) {
    const { can } = usePermissions();
    const [rename] = useRenameUomClassMutation();
    const [setActive, { isLoading: changing }] = useSetUomClassActiveMutation();
    const { submit, busy, error } = useSubmit();
    const [name, setName] = useState(uomClass.name);

    const canEdit = uomClass.status === 'Active' && can(P.UnitsOfMeasureUpdate);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        await submit(() => rename({ id: uomClass.id, name: name.trim(), version: uomClass.version }).unwrap(), 'Saved.');
    }

    return (
        <Panel
            title={uomClass.name}
            description={`${uomClass.classCode} · ${uomClass.dimensionType}`}
            action={
                <div className="flex items-center gap-3">
                    <StatusBadge status={uomClass.status} />
                    <ActiveButton
                        name={uomClass.name}
                        size="sm"
                        active={uomClass.status === 'Active'}
                        canDeactivate={can(P.UnitsOfMeasureDeactivate)}
                        canReactivate={can(P.UnitsOfMeasureReactivate)}
                        busy={changing}
                        onChange={(active) =>
                            submit(
                                () => setActive({ id: uomClass.id, active }).unwrap(),
                                active ? 'Unit class reactivated.' : 'Unit class deactivated.',
                            )
                        }
                    >
                        Its units can no longer be chosen for items. This is refused while active items use them.
                    </ActiveButton>
                </div>
            }
        >
            <form onSubmit={onSubmit} className="space-y-5">
                <FormError error={error} shown={['name']} onReload={onReload} />

                <TextField
                    label="Name"
                    required
                    readOnly={!canEdit}
                    value={name}
                    onChange={(e) => setName(e.target.value)}
                    error={fieldError(error, 'name')}
                />

                {canEdit && (
                    <div className="flex justify-end">
                        <Button type="submit" loading={busy} disabled={name.trim() === uomClass.name}>
                            Save changes
                        </Button>
                    </div>
                )}
            </form>
        </Panel>
    );
}

export function UnitsPanel({ uomClass }: { uomClass: UomClass }) {
    const { can } = usePermissions();
    const [setActive, { isLoading: changing, originalArgs }] = useSetUnitActiveMutation();
    const { submit, error } = useSubmit();
    const [open, setOpen] = useState<Unit | 'new' | null>(null);

    const classActive = uomClass.status === 'Active';
    const reference = uomClass.units.find((unit) => unit.isReferenceUnit);

    return (
        <div className="space-y-4">
            <FormError error={error} />

            <CollectionPanel
                title="Units"
                rows={uomClass.units}
                empty="This class has no units."
                nameOf={(unit) => unit.code}
                addLabel="Add unit"
                onAdd={classActive && can(P.UnitsOfMeasureCreate) ? () => setOpen('new') : undefined}
                onEdit={classActive && can(P.UnitsOfMeasureUpdate) ? setOpen : undefined}
                canEditRow={(unit) => unit.status === 'Active'}
                columns={[
                    {
                        header: 'Unit',
                        cell: (unit) => (
                            <>
                                <span className="flex items-center gap-2">
                                    <span className="font-semibold">{unit.code}</span>
                                    {unit.isReferenceUnit && <Badge tone="blue">Reference</Badge>}
                                </span>
                                <span className="text-slate-500">
                                    {unit.name}
                                    {unit.symbol && ` (${unit.symbol})`}
                                </span>
                            </>
                        ),
                    },
                    { header: 'Equals', cell: (unit) => `${unit.referenceFactor} ${reference?.code ?? ''}` },
                    { header: 'Decimals', cell: (unit) => unit.decimalPrecision },
                    { header: 'Status', cell: (unit) => <StatusBadge status={unit.status} /> },
                ]}
                rowAction={(unit) =>
                    !unit.isReferenceUnit &&
                    classActive && (
                        <ActiveButton
                            name={unit.code}
                            size="sm"
                            active={unit.status === 'Active'}
                            canDeactivate={can(P.UnitsOfMeasureDeactivate)}
                            canReactivate={can(P.UnitsOfMeasureReactivate)}
                            busy={changing && originalArgs?.id === unit.id}
                            onChange={(active) =>
                                submit(
                                    () => setActive({ id: unit.id, active }).unwrap(),
                                    active ? 'Unit reactivated.' : 'Unit deactivated.',
                                )
                            }
                        >
                            It can no longer be chosen for items. This is refused while active items use it.
                        </ActiveButton>
                    )
                }
            />

            {open && <UnitDialog uomClass={uomClass} unit={open === 'new' ? null : open} onClose={() => setOpen(null)} />}
        </div>
    );
}
