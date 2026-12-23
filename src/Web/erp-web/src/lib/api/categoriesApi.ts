import { api } from './api';
import type {
    AttributeDefinition,
    CategoryDetails,
    CategoryNode,
    CreateAttributeRequest,
    CreateCategoryRequest,
    CreatedResponse,
} from './masterDataTypes';
import { whenOk } from './tags';

const root = '/master-data/item-categories';
const attributes = '/master-data/category-attributes';

// The name of the category shows on the items
const categoryChanged = whenOk('Categories' as const, 'Category' as const, 'Items' as const, 'Item' as const);
const attributeChanged = whenOk('Attributes' as const, 'Item' as const);

export const categoriesApi = api.injectEndpoints({
    endpoints: (build) => ({
        // The whole tree, with the inactive categories
        getCategoryTree: build.query<CategoryNode[], void>({
            query: () => ({ url: root, params: { includeInactive: true } }),
            providesTags: ['Categories'],
        }),

        getCategory: build.query<CategoryDetails, string>({
            query: (id) => `${root}/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'Category', id }],
        }),

        createCategory: build.mutation<{ categoryId: string; categoryCode: string }, CreateCategoryRequest>({
            query: (body) => ({ url: root, method: 'POST', body }),
            invalidatesTags: categoryChanged,
        }),

        updateCategory: build.mutation<
            void,
            { id: string; name: string; description: string | null; sortOrder: number; version: string }
        >({
            query: ({ id, ...body }) => ({ url: `${root}/${id}`, method: 'PUT', body }),
            invalidatesTags: categoryChanged,
        }),

        // null = move to the top level
        moveCategory: build.mutation<void, { id: string; newParentCategoryId: string | null; version: string }>({
            query: ({ id, ...body }) => ({ url: `${root}/${id}/move`, method: 'POST', body }),
            invalidatesTags: categoryChanged,
        }),

        setCategoryActive: build.mutation<void, { id: string; active: boolean }>({
            query: ({ id, active }) => ({
                url: `${root}/${id}/${active ? 'reactivate' : 'deactivate'}`,
                method: 'POST',
            }),
            invalidatesTags: categoryChanged,
        }),

        // ---------- Attributes ----------

        getAttributes: build.query<AttributeDefinition[], void>({
            query: () => ({ url: attributes, params: { includeInactive: true } }),
            providesTags: ['Attributes'],
        }),

        createAttribute: build.mutation<CreatedResponse, CreateAttributeRequest>({
            query: (body) => ({ url: attributes, method: 'POST', body }),
            invalidatesTags: attributeChanged,
        }),

        updateAttribute: build.mutation<
            void,
            {
                id: string;
                label: string;
                isRequired: boolean;
                applicableCategoryIds: string[];
                version: string;
            }
        >({
            query: ({ id, ...body }) => ({ url: `${attributes}/${id}`, method: 'PUT', body }),
            invalidatesTags: attributeChanged,
        }),

        setAttributeActive: build.mutation<void, { id: string; active: boolean }>({
            query: ({ id, active }) => ({
                url: `${attributes}/${id}/${active ? 'reactivate' : 'deactivate'}`,
                method: 'POST',
            }),
            invalidatesTags: attributeChanged,
        }),

        addAllowedValue: build.mutation<void, { id: string; code: string; label: string; sortOrder: number }>({
            query: ({ id, ...body }) => ({ url: `${attributes}/${id}/allowed-values`, method: 'POST', body }),
            invalidatesTags: attributeChanged,
        }),

        updateAllowedValue: build.mutation<
            void,
            { id: string; code: string; label: string; sortOrder: number; isActive: boolean; version: string }
        >({
            query: ({ id, code, ...body }) => ({
                url: `${attributes}/${id}/allowed-values/${encodeURIComponent(code)}`,
                method: 'PUT',
                body,
            }),
            invalidatesTags: attributeChanged,
        }),
    }),
});

export const {
    useGetCategoryTreeQuery,
    useGetCategoryQuery,
    useCreateCategoryMutation,
    useUpdateCategoryMutation,
    useMoveCategoryMutation,
    useSetCategoryActiveMutation,
    useGetAttributesQuery,
    useCreateAttributeMutation,
    useUpdateAttributeMutation,
    useSetAttributeActiveMutation,
    useAddAllowedValueMutation,
    useUpdateAllowedValueMutation,
} = categoriesApi;
