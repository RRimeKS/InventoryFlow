using MediatR;

namespace InventoryFlow.Sales.Api.Features.Orders.Queries.GetAllSales
{
    public record GetAllSalesQuery() : IRequest<List<SalesDto>>;

    public record SalesDto(
        Guid Id,
        string CustomerName,
        DateTime OrderDate,
        int ItemCount,
        decimal Total
    );
}
