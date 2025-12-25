using MediatR;

namespace InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetStockSummary
{
    public record GetStockSummaryQuery() : IRequest<List<StockSummaryDto>>;

    public record StockSummaryDto(
        Guid ProductId,
        int TotalStock,
        decimal TotalValue
    );
}
