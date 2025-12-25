import { baseApi } from '@/app/baseApi';
import type { Supplier, CreateSupplierRequest, UpdateSupplierRequest, CreateResponse } from '@/types';

export const suppliersApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getSuppliers: builder.query<Supplier[], void>({
      query: () => '/api/suppliers',
      providesTags: ['Suppliers'],
    }),
    getSupplierById: builder.query<Supplier, string>({
      query: (id) => `/api/suppliers/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'Suppliers', id }],
    }),
    createSupplier: builder.mutation<CreateResponse, CreateSupplierRequest>({
      query: (body) => ({
        url: '/api/suppliers',
        method: 'POST',
        body,
      }),
      invalidatesTags: ['Suppliers'],
    }),
    updateSupplier: builder.mutation<void, UpdateSupplierRequest>({
      query: ({ id, ...body }) => ({
        url: `/api/suppliers/${id}`,
        method: 'PUT',
        body: { id, ...body },
      }),
      invalidatesTags: (_result, _error, { id }) => [{ type: 'Suppliers', id }, 'Suppliers'],
    }),
    deleteSupplier: builder.mutation<void, string>({
      query: (id) => ({
        url: `/api/suppliers/${id}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Suppliers'],
    }),
  }),
});

export const {
  useGetSuppliersQuery,
  useGetSupplierByIdQuery,
  useCreateSupplierMutation,
  useUpdateSupplierMutation,
  useDeleteSupplierMutation,
} = suppliersApi;
