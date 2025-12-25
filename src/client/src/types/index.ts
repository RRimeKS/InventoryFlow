// Auth Types
export interface User {
  id: string;
  email: string;
  fullName: string;
  role: 'Admin' | 'User';
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  fullName: string;
}

export interface AuthResponse {
  token: string;
  email: string;
  fullName: string;
  role: string;
}

// Product Types
export interface Product {
  id: string;
  name: string;
  sku: string;
  barcode: string;
  description: string;
  createdDate: string;
  updatedDate?: string;
}

export interface CreateProductRequest {
  name: string;
  sku: string;
  barcode: string;
  descriotion: string; // Note: typo in backend
}

export interface UpdateProductRequest {
  id: string;
  name: string;
  sku: string;
  barcode: string;
  description: string;
}

// Supplier Types
export interface Supplier {
  id: string;
  name: string;
  taxNumber: string;
  contactEmail: string;
  orderCount: number;
  createdDate: string;
}

export interface CreateSupplierRequest {
  name: string;
  taxNumber: string;
  contactEmail: string;
}

export interface UpdateSupplierRequest {
  id: string;
  name: string;
  taxNumber: string;
  contactEmail: string;
}

// Order Types (Inbound/Procurement)
export interface OrderItemDto {
  productId: string;
  quantity: number;
  unitCost: number;
}

export interface Order {
  id: string;
  declarationNumber: string;
  declarationDate: string;
  supplierId: string;
  supplierName: string;
  status: 0 | 1 | 2; // Draft, Completed, Cancelled
  total: number;
  itemCount: number;
}

export interface OrderDetail {
  id: string;
  declarationNumber: string;
  declarationDate: string;
  supplierId: string;
  supplierName: string;
  status: 0 | 1 | 2;
  total: number;
  items: OrderDetailItem[];
}

export interface OrderDetailItem {
  id: string;
  productId: string;
  productName: string;
  quantity: number;
  unitCost: number;
  total: number;
}

export interface CreateOrderRequest {
  supplierId: string;
  declarationNumber: string;
  declarationDate: string;
  items: OrderItemDto[];
}

// Sales Types
export interface SaleItemDto {
  productId: string;
  quantity: number;
  unitPrice: number;
}

export interface Sale {
  id: string;
  customerName: string;
  orderDate: string;
  itemCount: number;
  total: number;
}

export interface SaleDetail {
  id: string;
  customerName: string;
  orderDate: string;
  total: number;
  items: SaleDetailItem[];
}

export interface SaleDetailItem {
  id: string;
  productId: string;
  quantity: number;
  unitPrice: number;
  total: number;
}

export interface CreateSaleRequest {
  customerName: string;
  items: SaleItemDto[];
}

// Inventory Types
export interface InventoryLot {
  id: string;
  productId: string;
  declarationNumber: string;
  costPrice: number;
  originalQuantity: number;
  remainingQuantity: number;
  createdDate: string;
}

export interface StockSummary {
  productId: string;
  totalStock: number;
  totalValue: number;
}

// Dashboard Types
export interface DashboardStats {
  totalProducts: number;
  totalStockValue: number;
  todaySales: number;
  pendingOrders: number;
}

// API Response Types
export interface ApiResponse<T> {
  data?: T;
  message?: string;
  error?: string;
}

export interface CreateResponse {
  id: string;
  message?: string;
}

// Order Status Helper
export const OrderStatusLabels: Record<number, string> = {
  0: 'Taslak',
  1: 'Tamamlandı',
  2: 'İptal',
};

export const getOrderStatusLabel = (status: number): string => {
  return OrderStatusLabels[status] || 'Bilinmiyor';
};
