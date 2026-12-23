import { api } from './api';
import type {
    CreateConversionRequest,
    CreatedResponse,
    CreateUomClassRequest,
    RetireConversionRequest,
    UnitInput,
    UomClass,
    UomConversion,
} from './masterDataTypes';
import { whenOk } from './tags';

const classes = '/master-data/uom-classes';
const units = '/master-data/units-of-measure';
const conversions = '/master-data/uom-conversions';

// The code of the base unit shows in the list of items
const unitsChanged = whenOk('UomClasses' as const, 'UomConversions' as const, 'Items' as const);

export const unitsApi = api.injectEndpoints({
    endpoints: (build) => ({
        // Every class with its units, the inactive ones included
        getUomClasses: build.query<UomClass[], void>({
            query: () => ({ url: classes, params: { includeInactive: true } }),
            providesTags: ['UomClasses'],
        }),

        createUomClass: build.mutation<CreatedResponse, CreateUomClassRequest>({
            query: (body) => ({ url: classes, method: 'POST', body }),
            invalidatesTags: unitsChanged,
        }),

        renameUomClass: build.mutation<void, { id: string; name: string; version: string }>({
            query: ({ id, ...body }) => ({ url: `${classes}/${id}`, method: 'PUT', body }),
            invalidatesTags: unitsChanged,
        }),

        setUomClassActive: build.mutation<void, { id: string; active: boolean }>({
            query: ({ id, active }) => ({
                url: `${classes}/${id}/${active ? 'reactivate' : 'deactivate'}`,
                method: 'POST',
            }),
            invalidatesTags: unitsChanged,
        }),

        addUnit: build.mutation<CreatedResponse, { classId: string; code: string; isStandard: boolean } & UnitInput>({
            query: ({ classId, ...body }) => ({ url: `${classes}/${classId}/units`, method: 'POST', body }),
            invalidatesTags: unitsChanged,
        }),

        // The version is the one of the unit's class
        updateUnit: build.mutation<void, { id: string; version: string } & UnitInput>({
            query: ({ id, ...body }) => ({ url: `${units}/${id}`, method: 'PUT', body }),
            invalidatesTags: unitsChanged,
        }),

        setUnitActive: build.mutation<void, { id: string; active: boolean }>({
            query: ({ id, active }) => ({
                url: `${units}/${id}/${active ? 'reactivate' : 'deactivate'}`,
                method: 'POST',
            }),
            invalidatesTags: unitsChanged,
        }),

        // ---------- Conversions ----------

        getUomConversions: build.query<UomConversion[], void>({
            query: () => conversions,
            providesTags: ['UomConversions'],
        }),

        createConversion: build.mutation<CreatedResponse, CreateConversionRequest>({
            query: (body) => ({ url: conversions, method: 'POST', body }),
            invalidatesTags: whenOk('UomConversions' as const),
        }),

        retireConversion: build.mutation<{ replacementId: string | null }, { id: string } & RetireConversionRequest>({
            query: ({ id, ...body }) => ({ url: `${conversions}/${id}/retire`, method: 'POST', body }),
            invalidatesTags: whenOk('UomConversions' as const),
        }),
    }),
});

export const {
    useGetUomClassesQuery,
    useCreateUomClassMutation,
    useRenameUomClassMutation,
    useSetUomClassActiveMutation,
    useAddUnitMutation,
    useUpdateUnitMutation,
    useSetUnitActiveMutation,
    useGetUomConversionsQuery,
    useCreateConversionMutation,
    useRetireConversionMutation,
} = unitsApi;
