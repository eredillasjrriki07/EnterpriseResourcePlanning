import { api } from './api';
import type {
    ActiveStatus,
    CreateItemRequest,
    ItemConversionInput,
    ItemDetails,
    ItemIdentifierInput,
    ItemListItem,
    ItemType,
    ReactivateItemRequest,
    SupplierReferenceInput,
    UnitProfile,
    UpdateItemRequest,
} from './masterDataTypes';
import { whenOk } from './tags';
import type { PagedResult } from './types';

export interface ItemFilter {
    text?: string;
    status?: ActiveStatus;
    itemType?: ItemType;
    categoryId?: string; // includes the categories below it
}

const root = '/master-data/items';

// The number of active items shows on the category page
const changed = whenOk('Items' as const, 'Item' as const, 'Category' as const);

export const itemsApi = api.injectEndpoints({
    endpoints: (build) => ({
        getItems: build.query<PagedResult<ItemListItem>, ItemFilter & { page: number; size: number }>({
            query: ({ text, ...rest }) => ({ url: root, params: { text: text || undefined, ...rest } }),
            providesTags: ['Items'],
        }),

        getItem: build.query<ItemDetails, string>({
            query: (id) => `${root}/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'Item', id }],
        }),

        createItem: build.mutation<{ itemId: string; itemCode: string }, CreateItemRequest>({
            query: (body) => ({ url: root, method: 'POST', body }),
            invalidatesTags: changed,
        }),

        updateItem: build.mutation<void, { itemId: string } & UpdateItemRequest>({
            query: ({ itemId, ...body }) => ({ url: `${root}/${itemId}`, method: 'PUT', body }),
            invalidatesTags: changed,
        }),

        deactivateItem: build.mutation<void, string>({
            query: (id) => ({ url: `${root}/${id}/deactivate`, method: 'POST' }),
            invalidatesTags: changed,
        }),

        // "fixes" repairs what stopped being valid while the item was inactive
        reactivateItem: build.mutation<void, { itemId: string; fixes?: ReactivateItemRequest }>({
            query: ({ itemId, fixes }) => ({ url: `${root}/${itemId}/reactivate`, method: 'POST', body: fixes }),
            invalidatesTags: changed,
        }),

        setUnitProfile: build.mutation<void, { itemId: string; units: UnitProfile; version: string }>({
            query: ({ itemId, ...body }) => ({ url: `${root}/${itemId}/unit-profile`, method: 'PUT', body }),
            invalidatesTags: changed,
        }),

        addItemConversion: build.mutation<void, { itemId: string; conversion: ItemConversionInput }>({
            query: ({ itemId, conversion }) => ({
                url: `${root}/${itemId}/conversions`,
                method: 'POST',
                body: conversion,
            }),
            invalidatesTags: changed,
        }),

        addItemIdentifier: build.mutation<void, { itemId: string; identifier: ItemIdentifierInput }>({
            query: ({ itemId, identifier }) => ({
                url: `${root}/${itemId}/identifiers`,
                method: 'POST',
                body: identifier,
            }),
            invalidatesTags: changed,
        }),

        addSupplierReference: build.mutation<
            void,
            { itemId: string; supplierPartnerId: string } & SupplierReferenceInput
        >({
            query: ({ itemId, ...body }) => ({ url: `${root}/${itemId}/supplier-references`, method: 'POST', body }),
            invalidatesTags: changed,
        }),

        updateSupplierReference: build.mutation<
            void,
            { itemId: string; id: string; version: string } & SupplierReferenceInput
        >({
            query: ({ itemId, id, ...body }) => ({
                url: `${root}/${itemId}/supplier-references/${id}`,
                method: 'PUT',
                body,
            }),
            invalidatesTags: changed,
        }),

        removeItemPart: build.mutation<
            void,
            { itemId: string; part: 'conversions' | 'identifiers' | 'supplier-references'; id: string }
        >({
            query: ({ itemId, part, id }) => ({ url: `${root}/${itemId}/${part}/${id}`, method: 'DELETE' }),
            invalidatesTags: changed,
        }),
    }),
});

export const {
    useGetItemsQuery,
    useGetItemQuery,
    useCreateItemMutation,
    useUpdateItemMutation,
    useDeactivateItemMutation,
    useReactivateItemMutation,
    useSetUnitProfileMutation,
    useAddItemConversionMutation,
    useAddItemIdentifierMutation,
    useAddSupplierReferenceMutation,
    useUpdateSupplierReferenceMutation,
    useRemoveItemPartMutation,
} = itemsApi;
