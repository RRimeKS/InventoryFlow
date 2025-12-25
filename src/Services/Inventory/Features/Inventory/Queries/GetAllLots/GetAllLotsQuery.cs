using MediatR;

namespace InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetAllLots
{
    public record GetAllLotsQuery() : IRequest<List<InventoryLotDto>>;

    public record InventoryLotDto(
        Guid Id,
        Guid ProductId,
        string DeclarationNumber,
        decimal CostPrice,
        int OriginalQuantity,
        int RemainingQuantity,
        DateTime CreatedDate
    );
}
