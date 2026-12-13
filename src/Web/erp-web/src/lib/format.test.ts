import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { firstName, formatDate, formatDateTime, greeting, initials, longDate } from './format';

describe('initials', () => {
    it('uses the first letters of the first two words', () => {
        expect(initials('Amara Santos')).toBe('AS');
        expect(initials('Marco Dela Cruz')).toBe('MD');
    });

    it('uses the first two letters of a single word', () => {
        expect(initials('madonna')).toBe('MA');
    });

    it('copes with nothing', () => {
        expect(initials(null)).toBe('');
        expect(initials('   ')).toBe('');
    });
});

describe('firstName', () => {
    it('takes the first word', () => {
        expect(firstName('Amara Santos')).toBe('Amara');
        expect(firstName('  Amara  ')).toBe('Amara');
    });
});

describe('greeting', () => {
    it('follows the hour of the day', () => {
        expect(greeting(new Date(2026, 11, 13, 9))).toBe('Good morning');
        expect(greeting(new Date(2026, 11, 13, 12))).toBe('Good afternoon');
        expect(greeting(new Date(2026, 11, 13, 17))).toBe('Good afternoon');
        expect(greeting(new Date(2026, 11, 13, 18))).toBe('Good evening');
    });
});

describe('longDate', () => {
    it('writes the weekday, the day and the month', () => {
        expect(longDate(new Date(2026, 11, 13))).toBe('Sunday, 13 December');
    });
});

describe('formatDate and formatDateTime', () => {
    beforeEach(() => {
        vi.useFakeTimers();
        vi.setSystemTime(new Date('2026-12-13T10:00:00Z'));
    });

    afterEach(() => {
        vi.useRealTimers();
    });

    it('formats a date', () => {
        expect(formatDate('2026-12-02T13:58:00Z')).toBe('2 Dec 2026');
    });

    it('shows a placeholder when there is no date', () => {
        expect(formatDate(null)).toBe('—');
        expect(formatDate(undefined, 'n/a')).toBe('n/a');
        expect(formatDateTime(null)).toBe('Never');
    });

    it('says "Today" for the current day', () => {
        expect(formatDateTime('2026-12-13T09:12:00Z')).toBe('Today, 09:12');
    });

    it('writes the date for other days', () => {
        expect(formatDateTime('2026-12-02T13:58:00Z')).toBe('2 Dec 2026, 13:58');
    });
});