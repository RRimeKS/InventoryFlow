using MediatR;
using InventoryFlow.Procurement.Api.Entities;

namespace InventoryFlow.Procurement.Api.Features.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDetailDto?>;

    public record OrderDetailDto(
        Guid Id,
        string DeclarationNumber,
        DateTime DeclarationDate,
        Guid SupplierId,
        string SupplierName,
        OrderStatus Status,
        decimal Total,
        List<OrderItemDto> Items
    );

    public record OrderItemDto(
        Guid Id,
        Guid ProductId,
        string ProductName,
        int Quantity,
        decimal UnitCost,
        decimal Total
    );
}
