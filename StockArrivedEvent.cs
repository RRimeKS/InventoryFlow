using System;
using System.Collections.Generic;

namespace InventoryFlow.Shared.Events
{
    public interface IStockArrivedEvent
    {
        string DeclarationNumber { get; } // Beyanname No
        string SupplierName { get; }
        DateTime ArrivedDate { get; }
        List<StockItemDto> Items { get; }
    }

    public class StockItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal CostPrice { get; set; } // Birim Alış Maliyeti
    }
}