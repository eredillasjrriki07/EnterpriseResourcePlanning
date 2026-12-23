'use client';

import { Select } from '@/components/ui/Select';
import type { FlatCategory } from './tree';

interface CategorySelectProps {
    label?: string;
    ariaLabel?: string;
    categories: FlatCategory[];
    value: string;
    onChange: (id: string) => void;
    empty: string; // the text of "none"
    includeInactive?: boolean;
    disabled?: boolean;
}

export function CategorySelect({
    label,
    ariaLabel,
    categories,
    value,
    onChange,
    empty,
    includeInactive = false,
    disabled,
}: CategorySelectProps) {
    return (
        <Select
            label={label}
            aria-label={ariaLabel}
            value={value}
            disabled={disabled}
            onChange={(event) => onChange(event.target.value)}
        >
            <option value="">{empty}</option>

            {categories
                .filter((category) => includeInactive || category.status === 'Active' || category.id === value)
                .map((category) => (
                    <option key={category.id} value={category.id}>
                        {'\u00a0\u00a0\u00a0'.repeat(category.depth)}
                        {category.name}
                        {category.status === 'Inactive' && ' (inactive)'}
                    </option>
                ))}
        </Select>
    );
}
