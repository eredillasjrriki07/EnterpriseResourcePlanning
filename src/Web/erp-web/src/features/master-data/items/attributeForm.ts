import type { AttributeDefinition, AttributeValues, ItemAttribute } from '@/lib/api/masterDataTypes';

export type AttributeForm = Record<string, string>; // attribute code -> text, '' = no value

export function toAttributeForm(attributes: ItemAttribute[]): AttributeForm {
    return Object.fromEntries(attributes.map(({ code, value }) => [code, value]));
}

// Only what the person changed, and only attributes the item can have. The API checks the required
// attributes as soon as one is sent, and a simple rename must not run into that.
export function changedAttributes(
    form: AttributeForm,
    saved: AttributeForm,
    definitions: AttributeDefinition[],
): AttributeValues | null {
    const changes = definitions
        .map(({ code }) => [code, (form[code] ?? '').trim()] as const)
        .filter(([code, value]) => value !== (saved[code] ?? ''));

    return changes.length > 0 ? Object.fromEntries(changes.map(([code, value]) => [code, value || null])) : null;
}
