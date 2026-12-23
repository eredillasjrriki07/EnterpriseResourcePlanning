import { api } from './api';
import type {
    ActiveStatus,
    AddressInput,
    ContactPointInput,
    CreatePartnerRequest,
    CreatePartnerResponse,
    IdentifierInput,
    PartnerDetails,
    PartnerListItem,
    PartyType,
    RelationshipType,
    RoleType,
} from './masterDataTypes';
import { whenOk } from './tags';
import type { PagedResult } from './types';

export interface PartnerFilter {
    text?: string;
    role?: RoleType;
    status?: ActiveStatus;
    partyType?: PartyType;
}

// "customers" and "suppliers" are the same search with a fixed role and their own permission
export type PartnerListKind = 'business-partners' | 'customers' | 'suppliers';

export type PartnersQuery = PartnerFilter & { kind: PartnerListKind; page: number; size: number };

type Versioned<T> = { partnerId: string; version: string } & T;

const root = '/master-data/business-partners';

// Names of partners also show on other partners (relationships) and on items (suppliers)
const changed = whenOk('Partners' as const, 'Partner' as const, 'Item' as const);

export const partnersApi = api.injectEndpoints({
    endpoints: (build) => ({
        getPartners: build.query<PagedResult<PartnerListItem>, PartnersQuery>({
            query: ({ kind, text, role, ...rest }) => ({
                url: `/master-data/${kind}`,
                params: { text: text || undefined, role: kind === 'business-partners' ? role : undefined, ...rest },
            }),
            providesTags: ['Partners'],
        }),

        getPartner: build.query<PartnerDetails, string>({
            query: (id) => `${root}/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'Partner', id }],
        }),

        createPartner: build.mutation<CreatePartnerResponse, CreatePartnerRequest>({
            query: (body) => ({ url: root, method: 'POST', body }),
            invalidatesTags: whenOk('Partners' as const),
        }),

        updatePartner: build.mutation<
            void,
            Versioned<{
                partnerCode: string;
                legalName: string;
                displayName: string | null;
                notes: string | null;
                externalReference: string | null;
            }>
        >({
            query: ({ partnerId, ...body }) => ({ url: `${root}/${partnerId}`, method: 'PUT', body }),
            invalidatesTags: changed,
        }),

        setPartnerActive: build.mutation<void, { partnerId: string; active: boolean }>({
            query: ({ partnerId, active }) => ({
                url: `${root}/${partnerId}/${active ? 'reactivate' : 'deactivate'}`,
                method: 'POST',
            }),
            invalidatesTags: changed,
        }),

        // ---------- Roles ----------

        changePartnerRole: build.mutation<
            void,
            { partnerId: string; role: RoleType; change: 'add' | 'deactivate' | 'reactivate' }
        >({
            query: ({ partnerId, role, change }) => ({
                url: `${root}/${partnerId}/${role.toLowerCase()}-role${change === 'add' ? '' : `/${change}`}`,
                method: 'POST',
            }),
            invalidatesTags: changed,
        }),

        updateCustomerProfile: build.mutation<
            void,
            Versioned<{
                defaultBillToAddressId: string | null;
                defaultShipToAddressId: string | null;
                segment: string | null;
            }>
        >({
            query: ({ partnerId, ...body }) => ({
                url: `${root}/${partnerId}/customer-profile`,
                method: 'PUT',
                body,
            }),
            invalidatesTags: changed,
        }),

        updateSupplierProfile: build.mutation<
            void,
            Versioned<{
                defaultRemitToAddressId: string | null;
                defaultOrderAddressId: string | null;
                classification: string | null;
            }>
        >({
            query: ({ partnerId, ...body }) => ({
                url: `${root}/${partnerId}/supplier-profile`,
                method: 'PUT',
                body,
            }),
            invalidatesTags: changed,
        }),

        // ---------- Addresses, contacts, identifiers: without an id, a new one is added ----------

        saveAddress: build.mutation<void, Versioned<{ id?: string; address: AddressInput }>>({
            query: ({ partnerId, id, address, version }) =>
                id
                    ? { url: `${root}/${partnerId}/addresses/${id}`, method: 'PUT', body: { address, version } }
                    : { url: `${root}/${partnerId}/addresses`, method: 'POST', body: address },
            invalidatesTags: changed,
        }),

        saveContactPoint: build.mutation<void, Versioned<{ id?: string; contactPoint: ContactPointInput }>>({
            query: ({ partnerId, id, contactPoint, version }) =>
                id
                    ? { url: `${root}/${partnerId}/contacts/${id}`, method: 'PUT', body: { contactPoint, version } }
                    : { url: `${root}/${partnerId}/contacts`, method: 'POST', body: contactPoint },
            invalidatesTags: changed,
        }),

        saveIdentifier: build.mutation<void, Versioned<{ id?: string; identifier: IdentifierInput }>>({
            query: ({ partnerId, id, identifier, version }) =>
                id
                    ? { url: `${root}/${partnerId}/identifiers/${id}`, method: 'PUT', body: { identifier, version } }
                    : { url: `${root}/${partnerId}/identifiers`, method: 'POST', body: identifier },
            invalidatesTags: changed,
        }),

        removePartnerPart: build.mutation<
            void,
            { partnerId: string; part: 'addresses' | 'contacts' | 'identifiers'; id: string }
        >({
            query: ({ partnerId, part, id }) => ({ url: `${root}/${partnerId}/${part}/${id}`, method: 'DELETE' }),
            invalidatesTags: changed,
        }),

        // ---------- Relationships ----------

        createRelationship: build.mutation<
            void,
            {
                fromPartyId: string;
                toPartyId: string;
                type: RelationshipType;
                validFrom: string | null;
                validTo: string | null;
            }
        >({
            query: (body) => ({ url: '/master-data/partner-relationships', method: 'POST', body }),
            invalidatesTags: changed,
        }),

        changeRelationshipValidity: build.mutation<
            void,
            { id: string; validFrom: string | null; validTo: string | null; version: string }
        >({
            query: ({ id, ...body }) => ({
                url: `/master-data/partner-relationships/${id}/validity`,
                method: 'PUT',
                body,
            }),
            invalidatesTags: changed,
        }),

        removeRelationship: build.mutation<void, string>({
            query: (id) => ({ url: `/master-data/partner-relationships/${id}`, method: 'DELETE' }),
            invalidatesTags: changed,
        }),
    }),
});

export const {
    useGetPartnersQuery,
    useGetPartnerQuery,
    useCreatePartnerMutation,
    useUpdatePartnerMutation,
    useSetPartnerActiveMutation,
    useChangePartnerRoleMutation,
    useUpdateCustomerProfileMutation,
    useUpdateSupplierProfileMutation,
    useSaveAddressMutation,
    useSaveContactPointMutation,
    useSaveIdentifierMutation,
    useRemovePartnerPartMutation,
    useCreateRelationshipMutation,
    useChangeRelationshipValidityMutation,
    useRemoveRelationshipMutation,
} = partnersApi;
