using MediatR;
using InventoryFlow.Inventory.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetAllLots
{
    public class GetAllLotsQueryHandler : IRequestHandler<GetAllLotsQuery, List<InventoryLotDto>>
    {
        private readonly InventoryDbContext _context;

        public GetAllLotsQueryHandler(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryLotDto>> Handle(GetAllLotsQuery request, CancellationToken cancellationToken)
        {
            return await _context.InventoryLots
                .Where(l => l.RemainingQuantity > 0)
                .OrderBy(l => l.CreatedDate) // FIFO
                .Select(l => new InventoryLotDto(
                    l.Id,
                    l.ProductId,
                    l.DeclarationNumber,
                    l.CostPrice,
                    l.OriginalQuantity,
                    l.RemainingQuantity,
                    l.CreatedDate
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
