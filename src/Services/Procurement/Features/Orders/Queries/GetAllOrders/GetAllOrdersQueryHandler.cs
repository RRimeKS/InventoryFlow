using MediatR;
using InventoryFlow.Procurement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Procurement.Api.Features.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
    {
        private readonly ProcurementDbContext _context;

        public GetAllOrdersQueryHandler(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            return await _context.InboundOrders
                .Include(o => o.Supplier)
                .Include(o => o.Items)
                .OrderByDescending(o => o.DeclarationDate)
                .Select(o => new OrderDto(
                    o.Id,
                    o.DeclarationNumber,
                    o.DeclarationDate,
                    o.SupplierId,
                    o.Supplier.Name,
                    o.Status,
                    o.Items.Sum(i => i.Quantity * i.UnitCost),
                    o.Items.Count
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
