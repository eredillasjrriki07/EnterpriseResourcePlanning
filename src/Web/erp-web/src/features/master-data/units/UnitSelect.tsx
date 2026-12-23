'use client';

import { Select } from '@/components/ui/Select';
import { useUnits } from './useUnits';

interface UnitSelectProps {
    label: string;
    value: string;
    onChange: (id: string) => void;
    empty?: string; // the text of "nothing chosen"
    required?: boolean;
    disabled?: boolean;
    only?: readonly string[]; // offer just these units
}

// Active units, grouped by class. The unit that is chosen now stays in the list, even an inactive one.
export function UnitSelect({
    label,
    value,
    onChange,
    empty = 'Choose a unit',
    required,
    disabled,
    only,
}: UnitSelectProps) {
    const { classes } = useUnits();

    return (
        <Select
            label={label}
            value={value}
            required={required}
            disabled={disabled}
            onChange={(event) => onChange(event.target.value)}
        >
            <option value="">{empty}</option>

            {classes.map((uomClass) => {
                const units = uomClass.units.filter(
                    (unit) => unit.id === value || (unit.status === 'Active' && (!only || only.includes(unit.id))),
                );

                return (
                    units.length > 0 && (
                        <optgroup key={uomClass.id} label={uomClass.name}>
                            {units.map((unit) => (
                                <option key={unit.id} value={unit.id}>
                                    {unit.code} – {unit.name}
                                </option>
                            ))}
                        </optgroup>
                    )
                );
            })}
        </Select>
    );
}
