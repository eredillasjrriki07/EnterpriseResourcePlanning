import { describe, expect, it } from 'vitest';
import { formatDay, formatFactor, formatPeriod, formatSize, label, orNull, today } from './text';

describe('master data texts', () => {
    it('turns the names of the API into readable text', () => {
        expect(label('NonStock')).toBe('Non-stock');
        expect(label('Office')).toBe('Office');
    });

    it('sends null for an empty box', () => {
        expect(orNull('   ')).toBeNull();
        expect(orNull(' Acme ')).toBe('Acme');
    });

    it('formats days, periods, sizes and factors', () => {
        expect(formatDay(null)).toBe('—');
        expect(formatPeriod(null, null)).toBe('Always');
        expect(formatPeriod('2026-01-01', null)).toBe(`From ${formatDay('2026-01-01')}`);
        expect(formatSize(500)).toBe('500 B');
        expect(formatSize(2048)).toBe('2 KB');
        expect(formatSize(5 * 1024 * 1024)).toBe('5.0 MB');
        expect(formatFactor(12, 1)).toBe('12');
        expect(formatFactor(1, 3)).toBe('1/3');
    });

    it('gives today as the browser sees it', () => {
        expect(today(new Date(2026, 0, 5, 23, 59))).toBe('2026-01-05');
    });
});
