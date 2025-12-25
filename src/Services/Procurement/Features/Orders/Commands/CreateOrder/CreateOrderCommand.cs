using InventoryFlow.Procurement.Api.Dtos;
using MediatR;

namespace InventoryFlow.Procurement.Api.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommand: IRequest<Guid>
    {
        public Guid SupplierId { get; set; }
        public string DeclarationNumber { get; set; }
        public DateTime DeclarationDate { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}
