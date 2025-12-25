using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string TaxNumber { get; set; }
        public string ContactEmail { get; set; }
    }
}
