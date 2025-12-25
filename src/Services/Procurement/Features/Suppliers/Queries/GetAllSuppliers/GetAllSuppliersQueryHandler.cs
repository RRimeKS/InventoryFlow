using MediatR;
using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Procurement.Api.Features.Suppliers.Queries.GetAllSuppliers
{
    public class GetAllSuppliersQueryHandler : IRequestHandler<GetAllSuppliersQuery, List<SupplierDto>>
    {
        private readonly ProcurementDbContext _context;

        public GetAllSuppliersQueryHandler(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task<List<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Suppliers
                .Include(s => s.Orders)
                .Select(s => new SupplierDto(
                    s.Id,
                    s.Name,
                    s.TaxNumber,
                    s.ContactEmail,
                    s.Orders != null ? s.Orders.Count : 0,
                    s.CreatedDate
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
