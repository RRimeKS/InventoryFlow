import { baseApi } from '@/app/baseApi';
import type { Sale, SaleDetail, CreateSaleRequest, CreateResponse } from '@/types';

export const salesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getSales: builder.query<Sale[], void>({
      query: () => '/api/sales',
      providesTags: ['Sales'],
    }),
    getSaleById: builder.query<SaleDetail, string>({
      query: (id) => `/api/sales/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'Sales', id }],
    }),
    createSale: builder.mutation<CreateResponse, CreateSaleRequest>({
      query: (body) => ({
        url: '/api/sales',
        method: 'POST',
        body,
      }),
      invalidatesTags: ['Sales', 'Inventory'],
    }),
  }),
});

export const {
  useGetSalesQuery,
  useGetSaleByIdQuery,
  useCreateSaleMutation,
} = salesApi;
