using System;
using System.Collections.Generic;

namespace InventoryFlow.Shared.Events
{
    public interface IOrderCreatedEvent
    {
        Guid OrderId { get; }
        string OrderNumber { get; } // Fiş/Fatura No
        DateTime OrderDate { get; }
        List<OrderItemDto> Items { get; }
    }

    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}