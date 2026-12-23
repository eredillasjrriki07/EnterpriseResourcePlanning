'use client';

import { Select } from '@/components/ui/Select';
import { label as nameOf } from './text';

interface OptionSelectProps<T extends string> {
    label: string;
    options: readonly T[];
    value: T;
    onChange: (value: T) => void;
}

// A choice between names of the API, shown as readable text
export function OptionSelect<T extends string>({ label, options, value, onChange }: OptionSelectProps<T>) {
    return (
        <Select label={label} value={value} onChange={(event) => onChange(event.target.value as T)}>
            {options.map((option) => (
                <option key={option} value={option}>
                    {nameOf(option)}
                </option>
            ))}
        </Select>
    );
}
