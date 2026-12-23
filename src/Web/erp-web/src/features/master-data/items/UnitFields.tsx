'use client';

import { UnitSelect } from '../units/UnitSelect';
import { useUnits } from '../units/useUnits';
import type { UnitForm } from './unitForm';

interface UnitFieldsProps {
    form: UnitForm;
    required: boolean;
    onChange: (form: UnitForm) => void;
}

export function UnitFields({ form, required, onChange }: UnitFieldsProps) {
    const { allowed, classes } = useUnits();

    if (!allowed) {
        return <p className="text-sm text-slate-500">You need access to units of measure to choose the units.</p>;
    }

    const fixed = [form.base, form.sales, form.purchase];

    return (
        <div className="space-y-5">
            <div className="grid gap-5 sm:grid-cols-3">
                <UnitSelect
                    label="Base unit"
                    required={required}
                    empty={required ? 'Choose a unit' : 'None'}
                    value={form.base}
                    onChange={(base) => onChange({ ...form, base })}
                />
                <UnitSelect
                    label="Sales unit"
                    empty="None"
                    disabled={!form.base}
                    value={form.sales}
                    onChange={(sales) => onChange({ ...form, sales })}
                />
                <UnitSelect
                    label="Purchase unit"
                    empty="None"
                    disabled={!form.base}
                    value={form.purchase}
                    onChange={(purchase) => onChange({ ...form, purchase })}
                />
            </div>

            <fieldset disabled={!form.base}>
                <legend className="text-sm font-semibold text-ink-900">Other allowed units</legend>
                <div className="mt-2 flex max-h-40 flex-wrap gap-x-6 gap-y-2 overflow-y-auto rounded-lg border border-slate-300 p-3">
                    {classes
                        .flatMap((uomClass) => uomClass.units)
                        .filter((unit) => unit.status === 'Active' || form.others.includes(unit.id))
                        .map((unit) => (
                            <label key={unit.id} className="flex items-center gap-2 text-sm" title={unit.name}>
                                <input
                                    type="checkbox"
                                    className="h-4 w-4 accent-brand-700"
                                    disabled={fixed.includes(unit.id)}
                                    checked={fixed.includes(unit.id) || form.others.includes(unit.id)}
                                    onChange={(event) =>
                                        onChange({
                                            ...form,
                                            others: event.target.checked
                                                ? [...form.others, unit.id]
                                                : form.others.filter((id) => id !== unit.id),
                                        })
                                    }
                                />
                                {unit.code}
                            </label>
                        ))}
                </div>
                <p className="mt-1.5 text-sm text-slate-500">
                    Every unit must convert to the base unit, by its class, a conversion or the packaging of the item.
                </p>
            </fieldset>
        </div>
    );
}
