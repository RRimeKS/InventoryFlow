using MediatR;
using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IRepository<Product> _repository;

        public UpdateProductCommandHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);
            if (product == null)
                return false;

            product.Name = request.Name;
            product.Sku = request.Sku;
            product.Barcode = request.Barcode;
            product.Description = request.Description;
            product.UpdatedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(product);
            return true;
        }
    }
}
