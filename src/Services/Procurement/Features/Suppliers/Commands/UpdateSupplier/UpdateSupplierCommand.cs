using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Commands.UpdateSupplier
{
    public record UpdateSupplierCommand(
        Guid Id,
        string Name,
        string TaxNumber,
        string ContactEmail
    ) : IRequest<bool>;
}
