import { describe, expect, it } from 'vitest';
import { safeNextPath } from './navigation';

describe('safeNextPath', () => {
    it('accepts a path inside the app', () => {
        expect(safeNextPath('/identity/users')).toBe('/identity/users');
        expect(safeNextPath('/identity/users?page=2')).toBe('/identity/users?page=2');
    });

    it.each(['https://evil.example', '//evil.example', '/\\evil.example', 'javascript:alert(1)', ''])(
        'refuses %s',
        (value) => {
            expect(safeNextPath(value)).toBe('/');
        },
    );

    it('goes to Home when there is nothing', () => {
        expect(safeNextPath(null)).toBe('/');
    });
});