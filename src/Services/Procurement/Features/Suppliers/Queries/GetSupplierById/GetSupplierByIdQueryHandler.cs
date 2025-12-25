using MediatR;
using InventoryFlow.Procurement.Api.Data;
using InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetAllSuppliers;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetSupplierById
{
    public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierDto?>
    {
        private readonly ProcurementDbContext _context;

        public GetSupplierByIdQueryHandler(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task<SupplierDto?> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Suppliers
                .Include(s => s.Orders)
                .Where(s => s.Id == request.Id)
                .Select(s => new SupplierDto(
                    s.Id,
                    s.Name,
                    s.TaxNumber,
                    s.ContactEmail,
                    s.Orders != null ? s.Orders.Count : 0,
                    s.CreatedDate
                ))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
