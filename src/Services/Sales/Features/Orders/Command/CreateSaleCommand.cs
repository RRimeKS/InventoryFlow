using InventoryFlow.Sales.Api.Data;
using InventoryFlow.Sales.Api.Entities;
using InventoryFlow.Shared.Events;
using MassTransit;
using MassTransit.Mediator;
using MediatR;

namespace InventoryFlow.Sales.Api.Features.Orders.Commands.CreateSale
{
    // 1. DTO (İstek Modeli)
    public class SaleItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // 2. Command
    public class CreateSaleCommand : IRequest<Guid>
    {
        public string CustomerName { get; set; }
        public List<SaleItemDto> Items { get; set; }
    }

    // 3. Handler
    
}