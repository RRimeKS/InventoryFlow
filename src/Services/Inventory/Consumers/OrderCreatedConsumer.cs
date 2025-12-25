using InventoryFlow.Inventory.Api.Data;
using InventoryFlow.Shared.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Inventory.Api.Consumers
{
    public class OrderCreatedConsumer : IConsumer<IOrderCreatedEvent>
    {
        private readonly InventoryDbContext _context;

        public OrderCreatedConsumer(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task Consume(ConsumeContext<IOrderCreatedEvent> context)
        {
            var message = context.Message;
            Console.WriteLine($"[Inventory] Satış yakalandı! Sipariş ID: {message.OrderId}");

            foreach (var item in message.Items)
            {
                // 1. Ürünün stoklarını çek (Eskiden yeniye sırala -> FIFO Mantığı)
                var lots = await _context.InventoryLots
                    .Where(l => l.ProductId == item.ProductId && l.RemainingQuantity > 0)
                    .OrderBy(l => l.CreatedDate) // KRİTİK NOKTA: En eski tarihli olandan başla
                    .ToListAsync();

                int quantityNeeded = item.Quantity;

                // 2. Stokları düş
                foreach (var lot in lots)
                {
                    if (quantityNeeded <= 0) break; // İhtiyaç bittiyse dur

                    if (lot.RemainingQuantity >= quantityNeeded)
                    {
                        // Bu partide yeterli stok var, hepsini buradan düş
                        lot.RemainingQuantity -= quantityNeeded;
                        Console.WriteLine($"   -> Parti {lot.DeclarationNumber}: {quantityNeeded} adet düşüldü. (Kalan: {lot.RemainingQuantity})");
                        quantityNeeded = 0;
                    }
                    else
                    {
                        // Bu partideki mal yetmiyor, hepsini al ve sonraki partiye geç
                        int taking = lot.RemainingQuantity;
                        lot.RemainingQuantity = 0;
                        quantityNeeded -= taking;
                        Console.WriteLine($"   -> Parti {lot.DeclarationNumber}: {taking} adet düşüldü. (Parti Tükendi!)");
                    }
                }

                if (quantityNeeded > 0)
                {
                    Console.WriteLine($"   UYARI: Ürün {item.ProductId} için {quantityNeeded} adet stok yetersiz!");
                    // Gerçek hayatta burada "Sipariş İptal" eventi fırlatılır veya admin uyarılır.
                }
            }

            await _context.SaveChangesAsync();
            Console.WriteLine("[Inventory] Stok düşüm işlemi tamamlandı.");
        }

    }
}
