using InventoryFlow.Inventory.Api.Data;
using InventoryFlow.Inventory.Api.Entities;
using InventoryFlow.Shared.Event;
using MassTransit;

namespace InventoryFlow.Inventory.Api.Consumers
{
    public class StockArrivedConsumer : IConsumer<IStockArrivedEvent>
    {
        private readonly InventoryDbContext _context;

        public StockArrivedConsumer(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task Consume(ConsumeContext<IStockArrivedEvent> context)
        {
            var message = context.Message;

            Console.WriteLine($"[Inventory] Mal kabul edildi! Beyanname: {message.DeclarationNumber}");

            foreach (var item in message.Items)
            {
                var lot = new InventoryLot
                {
                    ProductId = item.ProductId,
                    DeclarationNumber = message.DeclarationNumber,
                    CostPrice = item.CostPrice,
                    OriginalQuantity = item.Quantity,
                    RemainingQuantity = item.Quantity,
                    CreatedDate = message.ArrivedDate
                };

                _context.InventoryLots.Add(lot);
            }

            await _context.SaveChangesAsync();
            Console.WriteLine("[Inventory] Stoklar FIFO tablosuna işlendi.");
        }
    }
}
