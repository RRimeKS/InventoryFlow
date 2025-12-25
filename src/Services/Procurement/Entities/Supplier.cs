namespace InventoryFlow.Procurement.Api.Entities
{
    public class Supplier : BaseEntity
    {
        public string Name { get; set; } // Örn: Apple Dağıtım A.Ş.
        public string TaxNumber { get; set; }
        public string ContactEmail { get; set; }
        public ICollection<InboundOrder> Orders { get; set; }
    }
}