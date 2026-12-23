'use client';

import { useState } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { DimensionType, Unit, UomClass, UomConversion } from '@/lib/api/masterDataTypes';
import {
    useAddUnitMutation,
    useCreateConversionMutation,
    useCreateUomClassMutation,
    useRetireConversionMutation,
    useUpdateUnitMutation,
} from '@/lib/api/unitsApi';
import { Checkbox } from '@/components/ui/Checkbox';
import { FormDialog } from '@/components/ui/FormDialog';
import { Select } from '@/components/ui/Select';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { formatFactor, orNull, today } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { UnitSelect } from './UnitSelect';

const dimensions: DimensionType[] = ['Count', 'Length', 'Mass', 'Area', 'Volume', 'Time'];

export function ClassDialog({ onClose, onCreated }: { onClose: () => void; onCreated: (id: string) => void }) {
    const [createClass] = useCreateUomClassMutation();
    const { submit, busy, error } = useSubmit();

    const [classCode, setClassCode] = useState('');
    const [name, setName] = useState('');
    const [dimensionType, setDimensionType] = useState<DimensionType>('Count');
    const [unitCode, setUnitCode] = useState('');
    const [unitName, setUnitName] = useState('');
    const [unitSymbol, setUnitSymbol] = useState('');
    const [precision, setPrecision] = useState('0');
    const [isStandard, setIsStandard] = useState(true);

    async function onSubmit() {
        let id = '';

        const saved = await submit(async () => {
            id = (
                await createClass({
                    classCode: classCode.trim(),
                    name: name.trim(),
                    dimensionType,
                    referenceUnitCode: unitCode.trim(),
                    referenceUnitName: unitName.trim(),
                    referenceUnitSymbol: orNull(unitSymbol),
                    decimalPrecision: Number(precision),
                    isStandard,
                }).unwrap()
            ).id;
        }, 'Unit class created.');

        if (saved) onCreated(id);
    }

    return (
        <FormDialog title="New unit class" submitLabel="Create class" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Class code" required value={classCode} onChange={(e) => setClassCode(e.target.value)} />
                <TextField label="Class name" required value={name} onChange={(e) => setName(e.target.value)} />
            </div>

            <Select
                label="Dimension"
                value={dimensionType}
                onChange={(e) => setDimensionType(e.target.value as DimensionType)}
            >
                {dimensions.map((dimension) => (
                    <option key={dimension}>{dimension}</option>
                ))}
            </Select>

            <p className="text-sm text-slate-500">
                The reference unit is the one every other unit of the class is compared with, for example Piece or
                Kilogram. It cannot be changed later.
            </p>

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Reference unit code" required value={unitCode} onChange={(e) => setUnitCode(e.target.value)} />
                <TextField label="Reference unit name" required value={unitName} onChange={(e) => setUnitName(e.target.value)} />
                <TextField label="Symbol" value={unitSymbol} onChange={(e) => setUnitSymbol(e.target.value)} />
                <TextField
                    label="Decimals"
                    type="number"
                    min={0}
                    required
                    value={precision}
                    onChange={(e) => setPrecision(e.target.value)}
                />
            </div>

            <Checkbox label="Standard unit" checked={isStandard} onChange={(e) => setIsStandard(e.target.checked)} />
        </FormDialog>
    );
}

interface UnitDialogProps {
    uomClass: UomClass;
    unit: Unit | null; // null = a new unit
    onClose: () => void;
}

export function UnitDialog({ uomClass, unit, onClose }: UnitDialogProps) {
    const [addUnit] = useAddUnitMutation();
    const [updateUnit] = useUpdateUnitMutation();
    const reload = useReload('UomClasses', onClose);
    const { submit, busy, error } = useSubmit();

    const [code, setCode] = useState(unit?.code ?? '');
    const [name, setName] = useState(unit?.name ?? '');
    const [symbol, setSymbol] = useState(unit?.symbol ?? '');
    const [factor, setFactor] = useState(String(unit?.referenceFactor ?? ''));
    const [precision, setPrecision] = useState(String(unit?.decimalPrecision ?? 0));
    const [isStandard, setIsStandard] = useState(unit?.isStandard ?? false);

    const reference = uomClass.units.find((candidate) => candidate.isReferenceUnit);

    async function onSubmit() {
        const input = {
            name: name.trim(),
            symbol: orNull(symbol),
            referenceFactor: Number(factor),
            decimalPrecision: Number(precision),
        };

        const saved = await submit(
            () =>
                unit
                    ? updateUnit({ id: unit.id, version: uomClass.version, ...input }).unwrap()
                    : addUnit({ classId: uomClass.id, code: code.trim(), isStandard, ...input }).unwrap(),
            unit ? 'Saved.' : 'Unit added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={unit ? `Edit ${unit.code}` : `Add a unit to ${uomClass.name}`}
            submitLabel={unit ? 'Save changes' : 'Add unit'}
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Code" required readOnly={unit !== null} value={code} onChange={(e) => setCode(e.target.value)} />
                <TextField label="Name" required value={name} onChange={(e) => setName(e.target.value)} />
                <TextField label="Symbol" value={symbol} onChange={(e) => setSymbol(e.target.value)} />
                <TextField
                    label="Decimals"
                    type="number"
                    min={0}
                    required
                    value={precision}
                    onChange={(e) => setPrecision(e.target.value)}
                />
            </div>

            <TextField
                label="Factor"
                type="number"
                step="any"
                min={0}
                required
                readOnly={unit?.isReferenceUnit}
                value={factor}
                onChange={(e) => setFactor(e.target.value)}
                error={fieldError(error, 'referenceFactor')}
                hint={`How many ${reference?.name ?? 'reference units'} one of this unit equals.`}
            />

            {!unit && (
                <Checkbox label="Standard unit" checked={isStandard} onChange={(e) => setIsStandard(e.target.checked)} />
            )}
        </FormDialog>
    );
}

export function ConversionDialog({ onClose }: { onClose: () => void }) {
    const [createConversion] = useCreateConversionMutation();
    const { submit, busy, error } = useSubmit();

    const [fromUomId, setFromUomId] = useState('');
    const [toUomId, setToUomId] = useState('');
    const [numerator, setNumerator] = useState('');
    const [denominator, setDenominator] = useState('1');
    const [effectiveFrom, setEffectiveFrom] = useState(today);
    const [effectiveTo, setEffectiveTo] = useState('');

    async function onSubmit() {
        const saved = await submit(
            () =>
                createConversion({
                    fromUomId,
                    toUomId,
                    numerator: Number(numerator),
                    denominator: Number(denominator),
                    effectiveFrom,
                    effectiveTo: effectiveTo || null,
                }).unwrap(),
            'Conversion created.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title="New conversion" submitLabel="Create conversion" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <div className="grid gap-5 sm:grid-cols-2">
                <UnitSelect label="From" required value={fromUomId} onChange={setFromUomId} />
                <UnitSelect label="To" required value={toUomId} onChange={setToUomId} />
            </div>

            <FactorFields
                numerator={numerator}
                denominator={denominator}
                onNumerator={setNumerator}
                onDenominator={setDenominator}
            />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField
                    label="Starts on"
                    type="date"
                    required
                    value={effectiveFrom}
                    onChange={(e) => setEffectiveFrom(e.target.value)}
                />
                <TextField label="Ends on (optional)" type="date" value={effectiveTo} onChange={(e) => setEffectiveTo(e.target.value)} />
            </div>
        </FormDialog>
    );
}

interface FactorFieldsProps {
    numerator: string;
    denominator: string;
    onNumerator: (value: string) => void;
    onDenominator: (value: string) => void;
}

// Two numbers and not one, so that 1/3 stays exact
export function FactorFields({ numerator, denominator, onNumerator, onDenominator }: FactorFieldsProps) {
    return (
        <div>
            <div className="grid gap-5 sm:grid-cols-2">
                <TextField
                    label="One “from” equals"
                    type="number"
                    step="any"
                    min={0}
                    required
                    value={numerator}
                    onChange={(e) => onNumerator(e.target.value)}
                />
                <TextField
                    label="Divided by"
                    type="number"
                    step="any"
                    min={0}
                    required
                    value={denominator}
                    onChange={(e) => onDenominator(e.target.value)}
                />
            </div>
            <p className="mt-1.5 text-sm text-slate-500">
                For 1 box = 12 pieces, enter 12 and 1. Use the second number for exact fractions.
            </p>
        </div>
    );
}

export function RetireDialog({ conversion, onClose }: { conversion: UomConversion; onClose: () => void }) {
    const [retire] = useRetireConversionMutation();
    const reload = useReload('UomConversions', onClose);
    const { submit, busy, error } = useSubmit();

    const [endDate, setEndDate] = useState(today);
    const [replace, setReplace] = useState(false);
    const [numerator, setNumerator] = useState(String(conversion.numerator));
    const [denominator, setDenominator] = useState(String(conversion.denominator));

    async function onSubmit() {
        const saved = await submit(
            () =>
                retire({
                    id: conversion.id,
                    endDate,
                    replacement: replace
                        ? { numerator: Number(numerator), denominator: Number(denominator), effectiveTo: null }
                        : null,
                    version: conversion.version,
                }).unwrap(),
            'Conversion retired.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={`Retire ${conversion.fromUomCode} to ${conversion.toUomCode}`}
            submitLabel="Retire"
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} shown={['endDate']} onReload={reload} />

            <p className="text-sm text-slate-500">
                Now: 1 {conversion.fromUomCode} = {formatFactor(conversion.numerator, conversion.denominator)}{' '}
                {conversion.toUomCode}
            </p>

            <TextField
                label="Last day"
                type="date"
                required
                min={today()}
                value={endDate}
                onChange={(e) => setEndDate(e.target.value)}
                error={fieldError(error, 'endDate')}
            />

            <Checkbox
                label="Start a replacement the next day"
                hint="Needed when active items depend on this conversion."
                checked={replace}
                onChange={(e) => setReplace(e.target.checked)}
            />

            {replace && (
                <FactorFields
                    numerator={numerator}
                    denominator={denominator}
                    onNumerator={setNumerator}
                    onDenominator={setDenominator}
                />
            )}
        </FormDialog>
    );
}
