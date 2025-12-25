using InventoryFlow.Shared.Dtos;

namespace InventoryFlow.Shared.Event
{
    public interface IStockArrivedEvent
    {
        string DeclarationNumber { get; } // Beyanname No
        string SupplierName { get; }
        DateTime ArrivedDate { get; }
        List<StockItemDto> Items { get; }
    }
}