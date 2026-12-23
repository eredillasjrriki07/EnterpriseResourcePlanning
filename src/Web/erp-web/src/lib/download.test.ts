import { describe, expect, it } from 'vitest';
import { fileNameFrom } from './download';

describe('fileNameFrom', () => {
    it('prefers the encoded name, which can hold every letter', () => {
        expect(fileNameFrom(`attachment; filename="_.csv"; filename*=UTF-8''pi%C3%B1a%20items.csv`)).toBe('piña items.csv');
    });

    it('reads a plain name, with or without quotes', () => {
        expect(fileNameFrom('attachment; filename="items.csv"')).toBe('items.csv');
        expect(fileNameFrom('attachment; filename=items.csv')).toBe('items.csv');
    });

    it('uses the plain name when the encoded one is broken', () => {
        expect(fileNameFrom(`attachment; filename="items.csv"; filename*=UTF-8''%E0%A4%A`)).toBe('items.csv');
    });

    it('gives null without a name', () => {
        expect(fileNameFrom(null)).toBeNull();
        expect(fileNameFrom('attachment')).toBeNull();
    });
});
