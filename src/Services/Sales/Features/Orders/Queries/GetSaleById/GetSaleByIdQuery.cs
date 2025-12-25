using MediatR;

namespace InventoryFlow.Sales.Api.Features.Orders.Queries.GetSaleById
{
    public record GetSaleByIdQuery(Guid Id) : IRequest<SaleDetailDto?>;

    public record SaleDetailDto(
        Guid Id,
        string CustomerName,
        DateTime OrderDate,
        decimal Total,
        List<SaleItemDto> Items
    );

    public record SaleItemDto(
        Guid Id,
        Guid ProductId,
        int Quantity,
        decimal UnitPrice,
        decimal Total
    );
}
