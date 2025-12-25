namespace InventoryFlow.Procurement.Api.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Sku { get; set; } // Stok Kodu 
        public string Barcode { get; set; }
        public string Description { get; set; }
    }
}