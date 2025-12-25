import { useState } from 'react';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table';
import { Search, Package, Loader2 } from 'lucide-react';
import { useGetInventoryLotsQuery, useGetStockSummaryQuery } from '@/features/inventory/inventoryApi';
import { useGetProductsQuery } from '@/features/products/productsApi';
import type { InventoryLot, StockSummary, Product } from '@/types';

const formatCurrency = (value: number) => {
  return new Intl.NumberFormat('tr-TR', {
    style: 'currency',
    currency: 'TRY',
  }).format(value);
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('tr-TR');
};

export function InventoryPage() {
  const [searchTerm, setSearchTerm] = useState('');

  const { data: lots = [], isLoading: lotsLoading } = useGetInventoryLotsQuery();
  const { data: summary = [], isLoading: summaryLoading } = useGetStockSummaryQuery();
  const { data: products = [] } = useGetProductsQuery();

  const isLoading = lotsLoading || summaryLoading;

  // Create a map of productId to product name
  const productMap = products.reduce((acc: Record<string, Product>, product: Product) => {
    acc[product.id] = product;
    return acc;
  }, {});

  const getProductName = (productId: string) => {
    return productMap[productId]?.name || 'Bilinmeyen Urun';
  };

  const filteredLots = lots.filter(
    (lot: InventoryLot) =>
      getProductName(lot.productId).toLowerCase().includes(searchTerm.toLowerCase()) ||
      lot.declarationNumber.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const getStockBadge = (remaining: number, original: number) => {
    const percentage = (remaining / original) * 100;
    if (percentage <= 20) {
      return <Badge variant="destructive">Kritik</Badge>;
    } else if (percentage <= 50) {
      return <Badge variant="warning">Dusuk</Badge>;
    }
    return <Badge variant="success">Yeterli</Badge>;
  };

  // Create summary with product names
  const stockSummaryWithNames = summary.map((item: StockSummary) => ({
    ...item,
    name: getProductName(item.productId),
  }));

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Stok Yonetimi</h1>
        <p className="text-muted-foreground">
          FIFO bazli stok takibi ve lot yonetimi
        </p>
      </div>

      {/* Stock Summary Cards */}
      {!isLoading && stockSummaryWithNames.length > 0 && (
        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
          {stockSummaryWithNames.slice(0, 4).map((item) => (
            <Card key={item.productId}>
              <CardContent className="p-4">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className="p-2 rounded-lg bg-primary/10">
                      <Package className="h-5 w-5 text-primary" />
                    </div>
                    <div>
                      <p className="text-sm font-medium truncate max-w-[120px]">
                        {item.name}
                      </p>
                      <p className="text-2xl font-bold">{item.totalStock}</p>
                    </div>
                  </div>
                  <div className="text-right">
                    <p className="text-sm text-muted-foreground">
                      {formatCurrency(item.totalValue)}
                    </p>
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      )}

      {/* FIFO Lots Table */}
      <Card>
        <CardHeader>
          <CardTitle>Stok Lotlari (FIFO)</CardTitle>
          <CardDescription>
            Ilk giren ilk cikar mantigiyla stok partileri
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center gap-4 mb-6">
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Urun veya beyanname ara..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="pl-9"
              />
            </div>
          </div>

          {isLoading ? (
            <div className="flex items-center justify-center h-32">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Urun</TableHead>
                  <TableHead>Beyanname No</TableHead>
                  <TableHead>Maliyet</TableHead>
                  <TableHead>Giris Tarihi</TableHead>
                  <TableHead>Baslangic</TableHead>
                  <TableHead>Kalan</TableHead>
                  <TableHead>Durum</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredLots.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={7} className="text-center text-muted-foreground">
                      Stok lotu bulunamadi
                    </TableCell>
                  </TableRow>
                ) : (
                  filteredLots.map((lot: InventoryLot) => (
                    <TableRow key={lot.id}>
                      <TableCell className="font-medium">
                        {getProductName(lot.productId)}
                      </TableCell>
                      <TableCell className="font-mono text-sm">
                        {lot.declarationNumber}
                      </TableCell>
                      <TableCell>{formatCurrency(lot.costPrice)}</TableCell>
                      <TableCell>{formatDate(lot.createdDate)}</TableCell>
                      <TableCell>{lot.originalQuantity}</TableCell>
                      <TableCell className="font-semibold">{lot.remainingQuantity}</TableCell>
                      <TableCell>
                        {getStockBadge(lot.remainingQuantity, lot.originalQuantity)}
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
