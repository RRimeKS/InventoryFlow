import { baseApi } from '@/app/baseApi';
import type { InventoryLot, StockSummary } from '@/types';

export const inventoryApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getInventoryLots: builder.query<InventoryLot[], void>({
      query: () => '/api/inventory/lots',
      providesTags: ['Inventory'],
    }),
    getStockSummary: builder.query<StockSummary[], void>({
      query: () => '/api/inventory/summary',
      providesTags: ['Inventory'],
    }),
  }),
});

export const {
  useGetInventoryLotsQuery,
  useGetStockSummaryQuery,
} = inventoryApi;
