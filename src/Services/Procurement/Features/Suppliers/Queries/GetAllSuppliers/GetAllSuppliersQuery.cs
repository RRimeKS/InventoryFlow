using MediatR;
using InventoryFlow.Procurement.Api.Entities;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetAllSuppliers
{
    public record GetAllSuppliersQuery() : IRequest<List<SupplierDto>>;

    public record SupplierDto(
        Guid Id,
        string Name,
        string TaxNumber,
        string ContactEmail,
        int OrderCount,
        DateTime CreatedDate
    );
}
