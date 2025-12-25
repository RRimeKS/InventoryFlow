using MediatR;
using InventoryFlow.Sales.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Sales.Api.Features.Orders.Queries.GetSaleById
{
    public class GetSaleByIdQueryHandler : IRequestHandler<GetSaleByIdQuery, SaleDetailDto?>
    {
        private readonly SalesDbContext _context;

        public GetSaleByIdQueryHandler(SalesDbContext context)
        {
            _context = context;
        }

        public async Task<SaleDetailDto?> Handle(GetSaleByIdQuery request, CancellationToken cancellationToken)
        {
            var sale = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

            if (sale == null)
                return null;

            return new SaleDetailDto(
                sale.Id,
                sale.CustomerName,
                sale.OrderDate,
                sale.Items?.Sum(i => i.Quantity * i.UnitPrice) ?? 0,
                sale.Items?.Select(i => new SaleItemDto(
                    i.Id,
                    i.ProductId,
                    i.Quantity,
                    i.UnitPrice,
                    i.Quantity * i.UnitPrice
                )).ToList() ?? new List<SaleItemDto>()
            );
        }
    }
}
