import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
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
import { Search, Eye, FileText, Loader2, Plus, Trash2 } from 'lucide-react';
import { useGetOrdersQuery, useCreateOrderMutation } from '@/features/orders/ordersApi';
import { useGetSuppliersQuery } from '@/features/suppliers/suppliersApi';
import { useGetProductsQuery } from '@/features/products/productsApi';
import { useToast } from '@/hooks/use-toast';
import type { Order, OrderItemDto } from '@/types';

const formatCurrency = (value: number) => {
  return new Intl.NumberFormat('tr-TR', {
    style: 'currency',
    currency: 'TRY',
  }).format(value);
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('tr-TR');
};

interface OrderItem {
  productId: string;
  productName: string;
  quantity: number;
  unitCost: number;
}

export function OrdersPage() {
  const [searchTerm, setSearchTerm] = useState('');
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [supplierId, setSupplierId] = useState('');
  const [declarationNumber, setDeclarationNumber] = useState('');
  const [declarationDate, setDeclarationDate] = useState(new Date().toISOString().split('T')[0]);
  const [orderItems, setOrderItems] = useState<OrderItem[]>([]);
  const [selectedProductId, setSelectedProductId] = useState('');
  const [itemQuantity, setItemQuantity] = useState(1);
  const [itemUnitCost, setItemUnitCost] = useState(0);

  const { toast } = useToast();
  const { data: orders = [], isLoading, error } = useGetOrdersQuery();
  const { data: suppliers = [] } = useGetSuppliersQuery();
  const { data: products = [] } = useGetProductsQuery();
  const [createOrder, { isLoading: isCreating }] = useCreateOrderMutation();

  const getStatusBadge = (status: number) => {
    switch (status) {
      case 1:
        return <Badge variant="success">Tamamlandi</Badge>;
      case 0:
        return <Badge variant="secondary">Taslak</Badge>;
      case 2:
        return <Badge variant="destructive">Iptal</Badge>;
      default:
        return <Badge>{status}</Badge>;
    }
  };

  const filteredOrders = orders.filter(
    (order: Order) =>
      order.declarationNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
      order.supplierName.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const handleAddItem = () => {
    if (!selectedProductId || itemQuantity <= 0 || itemUnitCost <= 0) return;

    const product = products.find(p => p.id === selectedProductId);
    if (!product) return;

    // Check if product already exists
    const existingIndex = orderItems.findIndex(item => item.productId === selectedProductId);
    if (existingIndex >= 0) {
      const updated = [...orderItems];
      updated[existingIndex].quantity += itemQuantity;
      setOrderItems(updated);
    } else {
      setOrderItems([...orderItems, {
        productId: selectedProductId,
        productName: product.name,
        quantity: itemQuantity,
        unitCost: itemUnitCost,
      }]);
    }

    setSelectedProductId('');
    setItemQuantity(1);
    setItemUnitCost(0);
  };

  const handleRemoveItem = (productId: string) => {
    setOrderItems(orderItems.filter(item => item.productId !== productId));
  };

  const handleSubmit = async () => {
    if (!supplierId || !declarationNumber || orderItems.length === 0) {
      toast({
        title: 'Hata',
        description: 'Lutfen tum alanlari doldurun ve en az bir urun ekleyin.',
        variant: 'destructive',
      });
      return;
    }

    try {
      const items: OrderItemDto[] = orderItems.map(item => ({
        productId: item.productId,
        quantity: item.quantity,
        unitCost: item.unitCost,
      }));

      await createOrder({
        supplierId,
        declarationNumber,
        declarationDate,
        items,
      }).unwrap();

      toast({
        title: 'Basarili',
        description: 'Siparis olusturuldu.',
      });

      // Reset form
      setSupplierId('');
      setDeclarationNumber('');
      setDeclarationDate(new Date().toISOString().split('T')[0]);
      setOrderItems([]);
      setIsDialogOpen(false);
    } catch {
      toast({
        title: 'Hata',
        description: 'Siparis olusturulurken bir hata olustu.',
        variant: 'destructive',
      });
    }
  };

  const orderTotal = orderItems.reduce((sum, item) => sum + (item.quantity * item.unitCost), 0);

  if (error) {
    return (
      <div className="flex items-center justify-center h-64">
        <p className="text-destructive">Siparisler yuklenirken hata olustu.</p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Mal Kabul Siparisleri</h1>
          <p className="text-muted-foreground">
            Tedarikcilerden gelen siparisleri yonetin
          </p>
        </div>
        <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
          <DialogTrigger asChild>
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Yeni Siparis
            </Button>
          </DialogTrigger>
          <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
            <DialogHeader>
              <DialogTitle>Yeni Siparis Olustur</DialogTitle>
              <DialogDescription>
                Tedarikci siparisi icin bilgileri girin
              </DialogDescription>
            </DialogHeader>
            <div className="grid gap-4 py-4">
              <div className="grid grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label htmlFor="supplier">Tedarikci</Label>
                  <Select value={supplierId} onValueChange={setSupplierId}>
                    <SelectTrigger>
                      <SelectValue placeholder="Tedarikci secin" />
                    </SelectTrigger>
                    <SelectContent>
                      {suppliers.map(supplier => (
                        <SelectItem key={supplier.id} value={supplier.id}>
                          {supplier.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="declarationNumber">Beyanname No</Label>
                  <Input
                    id="declarationNumber"
                    value={declarationNumber}
                    onChange={(e) => setDeclarationNumber(e.target.value)}
                    placeholder="BYN-2024-001"
                  />
                </div>
              </div>
              <div className="space-y-2">
                <Label htmlFor="declarationDate">Beyanname Tarihi</Label>
                <Input
                  id="declarationDate"
                  type="date"
                  value={declarationDate}
                  onChange={(e) => setDeclarationDate(e.target.value)}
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
                      {products.map(product => (
                        <SelectItem key={product.id} value={product.id}>
                          {product.name}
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
                    placeholder="Birim Fiyat"
                    value={itemUnitCost}
                    onChange={(e) => setItemUnitCost(parseFloat(e.target.value) || 0)}
                  />
                  <Button type="button" onClick={handleAddItem} variant="secondary">
                    <Plus className="h-4 w-4" />
                  </Button>
                </div>
              </div>

              {/* Order Items Table */}
              {orderItems.length > 0 && (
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
                      {orderItems.map((item) => (
                        <TableRow key={item.productId}>
                          <TableCell>{item.productName}</TableCell>
                          <TableCell className="text-right">{item.quantity}</TableCell>
                          <TableCell className="text-right">{formatCurrency(item.unitCost)}</TableCell>
                          <TableCell className="text-right">{formatCurrency(item.quantity * item.unitCost)}</TableCell>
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
                        <TableCell className="font-bold text-right">{formatCurrency(orderTotal)}</TableCell>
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
                Siparis Olustur
              </Button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      </div>

      {/* Table */}
      <Card>
        <CardHeader>
          <CardTitle>Siparis Listesi</CardTitle>
          <CardDescription>
            Toplam {filteredOrders.length} siparis bulundu
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center gap-4 mb-6">
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Beyanname no veya tedarikci..."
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
                  <TableHead>Beyanname No</TableHead>
                  <TableHead>Tedarikci</TableHead>
                  <TableHead>Tarih</TableHead>
                  <TableHead>Tutar</TableHead>
                  <TableHead>Durum</TableHead>
                  <TableHead className="w-[100px]">Islemler</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredOrders.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={6} className="text-center text-muted-foreground">
                      Siparis bulunamadi
                    </TableCell>
                  </TableRow>
                ) : (
                  filteredOrders.map((order: Order) => (
                    <TableRow key={order.id}>
                      <TableCell>
                        <div className="flex items-center gap-2">
                          <FileText className="h-4 w-4 text-muted-foreground" />
                          <span className="font-medium">{order.declarationNumber}</span>
                        </div>
                      </TableCell>
                      <TableCell>{order.supplierName}</TableCell>
                      <TableCell>{formatDate(order.declarationDate)}</TableCell>
                      <TableCell className="font-medium">
                        {formatCurrency(order.total)}
                      </TableCell>
                      <TableCell>{getStatusBadge(order.status)}</TableCell>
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
