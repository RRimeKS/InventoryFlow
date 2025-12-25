using System;
using System.Collections.Generic;

namespace InventoryFlow.Procurement.Api.Entities
{
    public class InboundOrder : BaseEntity
    {
        public string DeclarationNumber { get; set; } // Beyanname No (Örn: TR-2024-001)
        public DateTime DeclarationDate { get; set; }

        public Guid SupplierId { get; set; }
        public Supplier Supplier { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Draft; // Taslak, Onaylandı

        // Sipariş Kalemleri
        public ICollection<InboundOrderItem> Items { get; set; }
    }

    public class InboundOrderItem : BaseEntity
    {
        public Guid InboundOrderId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; } // Kaç adet geldi?
        public decimal UnitCost { get; set; } // Kaç paraya geldi? (Maliyet)
    }

    public enum OrderStatus
    {
        Draft = 0,     // Taslak (Henüz kesinleşmedi)
        Completed = 1, // Kesinleşti (Stoğa girdi)
        Cancelled = 2
    }
}