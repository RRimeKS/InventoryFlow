using System;

namespace InventoryFlow.Inventory.Api.Entities
{
    public class InventoryLot
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ProductId { get; set; }
        public string DeclarationNumber { get; set; } // Hangi beyanname ile geldi?
        public decimal CostPrice { get; set; }        // Kaça alındı?

        public int OriginalQuantity { get; set; }     // İlk geliş adedi
        public int RemainingQuantity { get; set; }    // Şu an kalan (Satıldıkça düşecek)

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}