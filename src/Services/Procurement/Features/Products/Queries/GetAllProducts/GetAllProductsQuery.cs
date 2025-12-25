using InventoryFlow.Procurement.Api.Entities;
using MediatR;


namespace InventoryFlow.Procurement.Api.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQuery : IRequest<List<Product>>
    {

    }
}
