using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;
using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Guid>
    {
        private readonly IRepository<Supplier> _repository;

        public CreateSupplierCommandHandler(IRepository<Supplier> repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = new Supplier
            {
                Name = request.Name,
                TaxNumber = request.TaxNumber,
                ContactEmail = request.ContactEmail,
            };

            await _repository.AddAsync(supplier);

            return supplier.Id;
        }
    }
}
