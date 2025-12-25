import { useState } from 'react';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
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
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/components/ui/dialog';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Search, Eye, Receipt, Loader2, Plus, Trash2 } from 'lucide-react';
import { useGetSalesQuery, useCreateSaleMutation } from '@/features/sales/salesApi';
import { useGetProductsQuery } from '@/features/products/productsApi';
import { useGetStockSummaryQuery } from '@/features/inventory/inventoryApi';
import { useToast } from '@/hooks/use-toast';
import type { Sale, SaleItemDto } from '@/types';

const formatCurrency = (value: number) => {
  return new Intl.NumberFormat('tr-TR', {
    style: 'currency',
    currency: 'TRY',
  }).format(value);
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('tr-TR');
};

interface SaleItem {
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: number;
  availableStock: number;
}

export function SalesPage() {
  const [searchTerm, setSearchTerm] = useState('');
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [customerName, setCustomerName] = useState('');
  const [saleItems, setSaleItems] = useState<SaleItem[]>([]);
  const [selectedProductId, setSelectedProductId] = useState('');
  const [itemQuantity, setItemQuantity] = useState(1);
  const [itemUnitPrice, setItemUnitPrice] = useState(0);

  const { toast } = useToast();
  const { data: sales = [], isLoading, error } = useGetSalesQuery();
  const { data: products = [] } = useGetProductsQuery();
  const { data: stockSummary = [] } = useGetStockSummaryQuery();
  const [createSale, { isLoading: isCreating }] = useCreateSaleMutation();

  // Create a map of product stock
  const stockMap = new Map(stockSummary.map(s => [s.productId, s.totalStock]));

  const filteredSales = sales.filter(
    (sale: Sale) =>
      sale.id.toLowerCase().includes(searchTerm.toLowerCase()) ||
      sale.customerName.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const handleAddItem = () => {
    if (!selectedProductId || itemQuantity <= 0 || itemUnitPrice <= 0) return;

    const product = products.find(p => p.id === selectedProductId);
    if (!product) return;

    const availableStock = stockMap.get(selectedProductId) || 0;

    // Check if we already have this product in the list
    const existingItem = saleItems.find(item => item.productId === selectedProductId);
    const currentQuantity = existingItem ? existingItem.quantity : 0;

    if (currentQuantity + itemQuantity > availableStock) {
      toast({
        title: 'Yetersiz Stok',
        description: `${product.name} icin yeterli stok yok. Mevcut: ${availableStock}`,
        variant: 'destructive',
      });
      return;
    }

    if (existingItem) {
      const updated = saleItems.map(item =>
        item.productId === selectedProductId
          ? { ...item, quantity: item.quantity + itemQuantity }
          : item
      );
      setSaleItems(updated);
    } else {
      setSaleItems([...saleItems, {
        productId: selectedProductId,
        productName: product.name,
        quantity: itemQuantity,
        unitPrice: itemUnitPrice,
        availableStock,
      }]);
    }

    setSelectedProductId('');
    setItemQuantity(1);
    setItemUnitPrice(0);
  };

  const handleRemoveItem = (productId: string) => {
    setSaleItems(saleItems.filter(item => item.productId !== productId));
  };

  const handleSubmit = async () => {
    if (!customerName || saleItems.length === 0) {
      toast({
        title: 'Hata',
        description: 'Lutfen musteri adini girin ve en az bir urun ekleyin.',
        variant: 'destructive',
      });
      return;
    }

    try {
      const items: SaleItemDto[] = saleItems.map(item => ({
        productId: item.productId,
        quantity: item.quantity,
        unitPrice: item.unitPrice,
      }));

      await createSale({
        customerName,
        items,
      }).unwrap();

      toast({
        title: 'Basarili',
        description: 'Satis olusturuldu.',
      });

      // Reset form
      setCustomerName('');
      setSaleItems([]);
      setIsDialogOpen(false);
    } catch {
      toast({
        title: 'Hata',
        description: 'Satis olusturulurken bir hata olustu.',
        variant: 'destructive',
      });
    }
  };

  const saleTotal = saleItems.reduce((sum, item) => sum + (item.quantity * item.unitPrice), 0);

  // Filter products that have stock
  const availableProducts = products.filter(p => (stockMap.get(p.id) || 0) > 0);

  if (error) {
    return (
      <div className="flex items-center justify-center h-64">
        <p className="text-destructive">Satislar yuklenirken hata olustu.</p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Satislar</h1>
          <p className="text-muted-foreground">
            Satis siparislerini yonetin
          </p>
        </div>
        <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
          <DialogTrigger asChild>
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Yeni Satis
            </Button>
          </DialogTrigger>
          <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
            <DialogHeader>
              <DialogTitle>Yeni Satis Olustur</DialogTitle>
              <DialogDescription>
                Musteri bilgilerini ve urunleri girin
              </DialogDescription>
            </DialogHeader>
            <div className="grid gap-4 py-4">
              <div className="space-y-2">
                <Label htmlFor="customerName">Musteri Adi</Label>
                <Input
                  id="customerName"
                  value={customerName}
                  onChange={(e) => setCustomerName(e.target.value)}
                  placeholder="Musteri adi girin"
                />
              </div>

              {/* Add Product Section */}
              <div className="border rounded-lg p-4 space-y-4">
                <h4 className="font-medium">Urun Ekle</h4>
                <div className="grid grid-cols-4 gap-2">
                  <Select value={selectedProductId} onValueChange={setSelectedProductId}>
                    <SelectTrigger>
                      <SelectValue placeholder="Urun secin" />
                    </SelectTrigger>
                    <SelectContent>
                      {availableProducts.map(product => (
                        <SelectItem key={product.id} value={product.id}>
                          {product.name} ({stockMap.get(product.id) || 0} adet)
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                  <Input
                    type="number"
                    min="1"
                    placeholder="Adet"
                    value={itemQuantity}
                    onChange={(e) => setItemQuantity(parseInt(e.target.value) || 0)}
                  />
                  <Input
                    type="number"
                    min="0"
                    step="0.01"
                    placeholder="Satis Fiyati"
                    value={itemUnitPrice}
                    onChange={(e) => setItemUnitPrice(parseFloat(e.target.value) || 0)}
                  />
                  <Button type="button" onClick={handleAddItem} variant="secondary">
                    <Plus className="h-4 w-4" />
                  </Button>
                </div>
              </div>

              {/* Sale Items Table */}
              {saleItems.length > 0 && (
                <div className="border rounded-lg">
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead>Urun</TableHead>
                        <TableHead className="text-right">Adet</TableHead>
                        <TableHead className="text-right">Birim Fiyat</TableHead>
                        <TableHead className="text-right">Toplam</TableHead>
                        <TableHead className="w-[50px]"></TableHead>
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      {saleItems.map((item) => (
                        <TableRow key={item.productId}>
                          <TableCell>{item.productName}</TableCell>
                          <TableCell className="text-right">{item.quantity}</TableCell>
                          <TableCell className="text-right">{formatCurrency(item.unitPrice)}</TableCell>
                          <TableCell className="text-right">{formatCurrency(item.quantity * item.unitPrice)}</TableCell>
                          <TableCell>
                            <Button
                              variant="ghost"
                              size="icon"
                              onClick={() => handleRemoveItem(item.productId)}
                            >
                              <Trash2 className="h-4 w-4 text-destructive" />
                            </Button>
                          </TableCell>
                        </TableRow>
                      ))}
                      <TableRow>
                        <TableCell colSpan={3} className="font-bold text-right">Genel Toplam:</TableCell>
                        <TableCell className="font-bold text-right">{formatCurrency(saleTotal)}</TableCell>
                        <TableCell></TableCell>
                      </TableRow>
                    </TableBody>
                  </Table>
                </div>
              )}
            </div>
            <DialogFooter>
              <Button variant="outline" onClick={() => setIsDialogOpen(false)}>
                Iptal
              </Button>
              <Button onClick={handleSubmit} disabled={isCreating}>
                {isCreating && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                Satis Olustur
              </Button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      </div>

      {/* Table */}
      <Card>
        <CardHeader>
          <CardTitle>Satis Listesi</CardTitle>
          <CardDescription>
            Toplam {filteredSales.length} satis bulundu
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center gap-4 mb-6">
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Siparis no veya musteri..."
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
                  <TableHead>Siparis No</TableHead>
                  <TableHead>Musteri</TableHead>
                  <TableHead>Tarih</TableHead>
                  <TableHead>Urun Adedi</TableHead>
                  <TableHead>Tutar</TableHead>
                  <TableHead className="w-[100px]">Islemler</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredSales.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={6} className="text-center text-muted-foreground">
                      Satis bulunamadi
                    </TableCell>
                  </TableRow>
                ) : (
                  filteredSales.map((sale: Sale) => (
                    <TableRow key={sale.id}>
                      <TableCell>
                        <div className="flex items-center gap-2">
                          <Receipt className="h-4 w-4 text-muted-foreground" />
                          <span className="font-medium font-mono text-xs">
                            {sale.id.substring(0, 8)}...
                          </span>
                        </div>
                      </TableCell>
                      <TableCell>{sale.customerName}</TableCell>
                      <TableCell>{formatDate(sale.orderDate)}</TableCell>
                      <TableCell>{sale.itemCount}</TableCell>
                      <TableCell className="font-medium">
                        {formatCurrency(sale.total)}
                      </TableCell>
                      <TableCell>
                        <Button variant="ghost" size="icon">
                          <Eye className="h-4 w-4" />
                        </Button>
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
