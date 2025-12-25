using MediatR;
using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;

namespace InventoryFlow.Procurement.Api.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IRepository<Product> _repository;

        public DeleteProductCommandHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);
            if (product == null)
                return false;

            await _repository.DeleteAsync(product);
            return true;
        }
    }
}
