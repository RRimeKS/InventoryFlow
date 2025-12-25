using MediatR;
using InventoryFlow.Procurement.Api.Entities;

namespace InventoryFlow.Procurement.Api.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;
}
