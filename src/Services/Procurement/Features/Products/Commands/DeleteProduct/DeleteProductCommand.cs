using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : IRequest<bool>;
}
