'use client';

import type { FlatCategory } from './tree';

interface CategoryPickerProps {
    categories: FlatCategory[];
    selected: string[];
    disabled?: boolean;
    onChange: (ids: string[]) => void;
}

export function CategoryPicker({ categories, selected, disabled = false, onChange }: CategoryPickerProps) {
    const choices = categories.filter((category) => category.status === 'Active' || selected.includes(category.id));

    return (
        <fieldset disabled={disabled}>
            <legend className="text-sm font-semibold text-ink-900">Categories</legend>
            <p className="mt-1 text-sm text-slate-500">
                Choose none to use the attribute for every item. The categories below a chosen one are included.
            </p>

            <div className="mt-3 max-h-56 space-y-1 overflow-y-auto rounded-lg border border-slate-300 p-3">
                {choices.length === 0 && <p className="text-sm text-slate-500">There are no categories yet.</p>}

                {choices.map((category) => (
                    <label
                        key={category.id}
                        className="flex items-center gap-3 py-1 text-sm"
                        style={{ paddingLeft: `${category.depth * 1.25}rem` }}
                    >
                        <input
                            type="checkbox"
                            className="h-4 w-4 accent-brand-700"
                            checked={selected.includes(category.id)}
                            onChange={(event) =>
                                onChange(
                                    event.target.checked
                                        ? [...selected, category.id]
                                        : selected.filter((id) => id !== category.id),
                                )
                            }
                        />
                        {category.name}
                    </label>
                ))}
            </div>
        </fieldset>
    );
}
