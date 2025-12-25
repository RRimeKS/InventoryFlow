using MediatR;
using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Commands.UpdateSupplier
{
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, bool>
    {
        private readonly IRepository<Supplier> _repository;

        public UpdateSupplierCommandHandler(IRepository<Supplier> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _repository.GetByIdAsync(request.Id);
            if (supplier == null)
                return false;

            supplier.Name = request.Name;
            supplier.TaxNumber = request.TaxNumber;
            supplier.ContactEmail = request.ContactEmail;
            supplier.UpdatedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(supplier);
            return true;
        }
    }
}
