'use client';

import type { AttributeDefinition } from '@/lib/api/masterDataTypes';
import { Select } from '@/components/ui/Select';
import { TextField } from '@/components/ui/TextField';
import type { AttributeForm } from './attributeForm';

interface AttributeFieldsProps {
    definitions: AttributeDefinition[]; // the ones of the item's category
    values: AttributeForm;
    readOnly?: boolean;
    onChange: (values: AttributeForm) => void;
}

// One field for every attribute, by its type
export function AttributeFields({ definitions, values, readOnly = false, onChange }: AttributeFieldsProps) {
    if (definitions.length === 0) return null;

    return (
        <fieldset>
            <legend className="text-sm font-bold text-ink-900">Attributes</legend>

            <div className="mt-3 grid gap-5 sm:grid-cols-2">
                {definitions.map((definition) => {
                    const value = values[definition.code] ?? '';
                    const label = definition.isRequired ? `${definition.label} *` : definition.label;
                    const set = (text: string) => onChange({ ...values, [definition.code]: text });

                    if (definition.dataType === 'Boolean' || definition.dataType === 'Lookup') {
                        const options =
                            definition.dataType === 'Boolean'
                                ? [
                                    { code: 'true', label: 'Yes' },
                                    { code: 'false', label: 'No' },
                                ]
                                : definition.allowedValues.filter((option) => option.isActive || option.code === value);

                        return (
                            <Select
                                key={definition.id}
                                label={label}
                                disabled={readOnly}
                                value={value}
                                onChange={(event) => set(event.target.value)}
                            >
                                <option value="">No value</option>
                                {options.map((option) => (
                                    <option key={option.code} value={option.code}>
                                        {option.label}
                                    </option>
                                ))}
                            </Select>
                        );
                    }

                    return (
                        <TextField
                            key={definition.id}
                            label={label}
                            type={{ Text: 'text', Number: 'number', Date: 'date' }[definition.dataType]}
                            step={definition.dataType === 'Number' ? 'any' : undefined}
                            maxLength={500}
                            readOnly={readOnly}
                            value={value}
                            onChange={(event) => set(event.target.value)}
                        />
                    );
                })}
            </div>
        </fieldset>
    );
}
