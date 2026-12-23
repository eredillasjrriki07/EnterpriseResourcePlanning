import { describe, expect, it } from 'vitest';
import type { PartnerRelationship } from '@/lib/api/masterDataTypes';
import { describeRelationship } from './RelationshipsPanel';

const row = {
    id: 'r1',
    type: 'ContactFor',
    fromPartyId: 'ana',
    fromPartyName: 'Ana Cruz',
    toPartyId: 'acme',
    toPartyName: 'Acme Inc',
} as PartnerRelationship;

describe('describeRelationship', () => {
    it('reads a relationship from the side of the open partner', () => {
        expect(describeRelationship(row, 'ana')).toEqual({
            text: 'Is a contact person of',
            otherId: 'acme',
            otherName: 'Acme Inc',
        });
        expect(describeRelationship(row, 'acme')).toEqual({
            text: 'Has the contact person',
            otherId: 'ana',
            otherName: 'Ana Cruz',
        });
    });
});
