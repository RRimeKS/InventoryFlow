using MediatR;
using InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetAllSuppliers;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetSupplierById
{
    public record GetSupplierByIdQuery(Guid Id) : IRequest<SupplierDto?>;
}
