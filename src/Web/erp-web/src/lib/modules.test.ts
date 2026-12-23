import { describe, expect, it } from 'vitest';
import { visibleModules } from './modules';

const ids = (permissions: string[]) => visibleModules(permissions).map((module) => module.id);

describe('visibleModules', () => {
    it('shows an installed module to someone with a permission of it', () => {
        expect(ids(['identity.users.view'])).toEqual(['procurement', 'sales', 'inventory', 'identity']);
        expect(ids(['master-data.items.view'])).toEqual(['procurement', 'sales', 'inventory', 'master-data']);
    });

    it('hides it from someone without any permission of it', () => {
        expect(ids([])).toEqual(['procurement', 'sales', 'inventory']);
        expect(ids(['sales.invoice.view'])).not.toContain('identity');
    });
});