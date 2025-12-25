using InventoryFlow.Procurement.Api.Entities;
using InventoryFlow.Procurement.Api.Repositories;
using MassTransit;
using MediatR;
using InventoryFlow.Shared.Event;

namespace InventoryFlow.Procurement.Api.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IRepository<InboundOrder> _repository;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateOrderCommandHandler(IRepository<InboundOrder> repository, IPublishEndpoint publishEndpoint)
        {
            _repository = repository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new InboundOrder
            {
                SupplierId = request.SupplierId,
                DeclarationNumber = request.DeclarationNumber,
                DeclarationDate = request.DeclarationDate,
                Status = OrderStatus.Completed,
                Items = request.Items.Select(i => new InboundOrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitCost = i.UnitCost
                }).ToList()
            };

            await _repository.AddAsync(order);

            await _publishEndpoint.Publish<IStockArrivedEvent>(new
            {
                DeclarationNumber = order.DeclarationNumber,
                SupplierName = "Bilinmiyor",
                ArrivedDate = DateTime.UtcNow,
                Items = order.Items.Select(i => new
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    CostPrice = i.UnitCost
                }).ToList()
            }, cancellationToken);

            return order.Id;
        }
    }
}
