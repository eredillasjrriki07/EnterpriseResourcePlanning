import { describe, expect, it } from 'vitest';
import type { AttributeDefinition } from '@/lib/api/masterDataTypes';
import { changedAttributes } from './attributeForm';
import { toUnitForm, toUnitProfile } from './unitForm';

describe('toUnitProfile', () => {
    it('always allows the base, sales and purchase units, each one once', () => {
        expect(toUnitProfile({ base: 'pc', sales: 'box', purchase: 'box', others: ['pc', 'pallet'] })).toEqual({
            baseUomId: 'pc',
            salesUomId: 'box',
            purchaseUomId: 'box',
            allowedUomIds: ['pc', 'box', 'pallet'],
        });
    });

    it('gives no units without a base unit', () => {
        expect(toUnitProfile(toUnitForm(null))).toBeNull();
    });
});

describe('changedAttributes', () => {
    const definitions = [{ code: 'COLOR' }, { code: 'SIZE' }] as AttributeDefinition[];

    it('sends nothing when nothing changed', () => {
        expect(changedAttributes({ COLOR: 'Red' }, { COLOR: 'Red' }, definitions)).toBeNull();
    });

    it('sends only the changes, and null for a cleared value', () => {
        expect(changedAttributes({ COLOR: '', SIZE: ' L ' }, { COLOR: 'Red' }, definitions)).toEqual({
            COLOR: null,
            SIZE: 'L',
        });
    });

    it('leaves out attributes the category does not have', () => {
        expect(changedAttributes({ VOLTAGE: '18' }, {}, definitions)).toBeNull();
    });
});
