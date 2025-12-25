using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;
using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IRepository<Product> _repository;

        public CreateProductCommandHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateProductCommand requrest, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = requrest.Name,
                Description = requrest.Descriotion,
                Barcode = requrest.Barcode,
                Sku = requrest.Sku,
            };

            var res = await _repository.AddAsync(product);

            return res.Id;
        }
    }
}
