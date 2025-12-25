using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Commands.DeleteSupplier
{
    public record DeleteSupplierCommand(Guid Id) : IRequest<bool>;
}
