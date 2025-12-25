using MediatR;
using InventoryFlow.Sales.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Sales.Api.Features.Orders.Queries.GetAllSales
{
    public class GetAllSalesQueryHandler : IRequestHandler<GetAllSalesQuery, List<SalesDto>>
    {
        private readonly SalesDbContext _context;

        public GetAllSalesQueryHandler(SalesDbContext context)
        {
            _context = context;
        }

        public async Task<List<SalesDto>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new SalesDto(
                    o.Id,
                    o.CustomerName,
                    o.OrderDate,
                    o.Items.Count,
                    o.Items.Sum(i => i.Quantity * i.UnitPrice)
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
