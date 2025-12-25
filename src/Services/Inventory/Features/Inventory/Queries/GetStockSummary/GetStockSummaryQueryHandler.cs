using MediatR;
using InventoryFlow.Inventory.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetStockSummary
{
    public class GetStockSummaryQueryHandler : IRequestHandler<GetStockSummaryQuery, List<StockSummaryDto>>
    {
        private readonly InventoryDbContext _context;

        public GetStockSummaryQueryHandler(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<List<StockSummaryDto>> Handle(GetStockSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _context.InventoryLots
                .Where(l => l.RemainingQuantity > 0)
                .GroupBy(l => l.ProductId)
                .Select(g => new StockSummaryDto(
                    g.Key,
                    g.Sum(l => l.RemainingQuantity),
                    g.Sum(l => l.RemainingQuantity * l.CostPrice)
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
