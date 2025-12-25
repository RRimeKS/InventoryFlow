using MediatR;
using InventoryFlow.Procurement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Procurement.Api.Features.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDetailDto?>
    {
        private readonly ProcurementDbContext _context;

        public GetOrderByIdQueryHandler(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDetailDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _context.InboundOrders
                .Include(o => o.Supplier)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

            if (order == null)
                return null;

            return new OrderDetailDto(
                order.Id,
                order.DeclarationNumber,
                order.DeclarationDate,
                order.SupplierId,
                order.Supplier.Name,
                order.Status,
                order.Items?.Sum(i => i.Quantity * i.UnitCost) ?? 0,
                order.Items?.Select(i => new OrderItemDto(
                    i.Id,
                    i.ProductId,
                    i.Product?.Name ?? "",
                    i.Quantity,
                    i.UnitCost,
                    i.Quantity * i.UnitCost
                )).ToList() ?? new List<OrderItemDto>()
            );
        }
    }
}
