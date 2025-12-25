using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        string Sku,
        string Barcode,
        string Description
    ) : IRequest<bool>;
}
