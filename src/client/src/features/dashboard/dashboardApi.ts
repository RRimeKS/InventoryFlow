import { baseApi } from '@/app/baseApi';
import type { Product, Sale, Order, StockSummary } from '@/types';

export interface DashboardData {
  totalProducts: number;
  totalStockValue: number;
  todaySales: number;
  pendingOrders: number;
  recentSales: Sale[];
  lowStockProducts: Array<{
    id: string;
    name: string;
    sku: string;
    stock: number;
  }>;
  weeklySales: Array<{
    name: string;
    sales: number;
  }>;
}

export const dashboardApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getDashboardData: builder.query<DashboardData, void>({
      async queryFn(_arg, _queryApi, _extraOptions, fetchWithBQ) {
        try {
          // Fetch all required data in parallel
          const [productsRes, inventoryRes, salesRes, ordersRes] = await Promise.all([
            fetchWithBQ('/api/products'),
            fetchWithBQ('/api/inventory/summary'),
            fetchWithBQ('/api/sales'),
            fetchWithBQ('/api/orders'),
          ]);

          if (productsRes.error) return { error: productsRes.error };
          if (inventoryRes.error) return { error: inventoryRes.error };
          if (salesRes.error) return { error: salesRes.error };
          if (ordersRes.error) return { error: ordersRes.error };

          const products = productsRes.data as Product[];
          const inventory = inventoryRes.data as StockSummary[];
          const sales = salesRes.data as Sale[];
          const orders = ordersRes.data as Order[];

          // Calculate total stock value
          const totalStockValue = inventory.reduce((sum, item) => sum + item.totalValue, 0);

          // Calculate today's sales
          const today = new Date().toISOString().split('T')[0];
          const todaySales = sales
            .filter(s => s.orderDate.startsWith(today))
            .reduce((sum, s) => sum + s.total, 0);

          // Count pending orders (status 0 = Draft)
          const pendingOrders = orders.filter(o => o.status === 0).length;

          // Get recent sales (last 5)
          const recentSales = sales.slice(0, 5);

          // Get low stock products (stock < 10)
          const stockMap = new Map(inventory.map(i => [i.productId, i.totalStock]));
          const lowStockProducts = products
            .map(p => ({
              id: p.id,
              name: p.name,
              sku: p.sku,
              stock: stockMap.get(p.id) || 0,
            }))
            .filter(p => p.stock < 10)
            .slice(0, 5);

          // Calculate weekly sales
          const weekDays = ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'];
          const last7Days = Array.from({ length: 7 }, (_, i) => {
            const date = new Date();
            date.setDate(date.getDate() - (6 - i));
            return {
              date: date.toISOString().split('T')[0],
              name: weekDays[date.getDay()],
            };
          });

          const weeklySales = last7Days.map(day => ({
            name: day.name,
            sales: sales
              .filter(s => s.orderDate.startsWith(day.date))
              .reduce((sum, s) => sum + s.total, 0),
          }));

          return {
            data: {
              totalProducts: products.length,
              totalStockValue,
              todaySales,
              pendingOrders,
              recentSales,
              lowStockProducts,
              weeklySales,
            },
          };
        } catch (error) {
          return { error: { status: 'CUSTOM_ERROR', error: String(error) } };
        }
      },
      providesTags: ['Products', 'Sales', 'Orders', 'Inventory'],
    }),
  }),
});

export const { useGetDashboardDataQuery } = dashboardApi;
