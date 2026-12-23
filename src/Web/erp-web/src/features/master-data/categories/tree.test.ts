import { describe, expect, it } from 'vitest';
import type { AttributeDefinition, CategoryNode } from '@/lib/api/masterDataTypes';
import { attributesFor, flatten } from './tree';

const node = (id: string, children: CategoryNode[] = []): CategoryNode => ({
    id,
    categoryCode: id.toUpperCase(),
    name: id,
    sortOrder: 0,
    status: 'Active',
    children,
});

const attribute = (code: string, applicableCategoryIds: string[], status: 'Active' | 'Inactive' = 'Active') =>
    ({ id: code, code, applicableCategoryIds, status }) as AttributeDefinition;

const categories = flatten([node('tools', [node('drills', [node('cordless')])]), node('paint')]);

describe('flatten', () => {
    it('puts every category under its parent, with its depth and path', () => {
        expect(categories.map(({ id, depth }) => [id, depth])).toEqual([
            ['tools', 0],
            ['drills', 1],
            ['cordless', 2],
            ['paint', 0],
        ]);
        expect(categories[2].path).toEqual(['tools', 'drills', 'cordless']);
    });
});

describe('attributesFor', () => {
    const definitions = [
        attribute('brand', []),
        attribute('voltage', ['drills']),
        attribute('color', ['paint']),
        attribute('old', [], 'Inactive'),
    ];
    const codes = (categoryId: string | null) =>
        attributesFor(definitions, categories, categoryId).map(({ code }) => code);

    it('includes the attributes of the categories above', () => {
        expect(codes('cordless')).toEqual(['brand', 'voltage']);
    });

    it('does not include the attributes of categories below or beside', () => {
        expect(codes('tools')).toEqual(['brand']);
    });

    it('gives an item without a category only the attributes for every item', () => {
        expect(codes(null)).toEqual(['brand']);
    });
});
