using MediatR;
using InventoryFlow.Procurement.Api.Entities;

namespace InventoryFlow.Procurement.Api.Features.Orders.Queries.GetAllOrders
{
    public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;

    public record OrderDto(
        Guid Id,
        string DeclarationNumber,
        DateTime DeclarationDate,
        Guid SupplierId,
        string SupplierName,
        OrderStatus Status,
        decimal Total,
        int ItemCount
    );
}
