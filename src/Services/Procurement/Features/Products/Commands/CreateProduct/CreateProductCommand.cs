using InventoryFlow.Procurement.Api.Entities;
using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Sku { get; set; }
        public string Barcode { get; set; }
        public string Descriotion { get; set; }
    }
}
