using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;
using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<Product>>
    {
        private readonly IRepository<Product> _repository;

        public GetAllProductsQueryHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<List<Product>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
        {

            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new Product
            {
                Id = e.Id,
                Name = e.Name,
                Barcode = e.Barcode,
                CreatedDate = e.CreatedDate,
                Description = e.Description,
                Sku = e.Sku
            }).ToList();
        }
    }
}
