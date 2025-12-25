using InventoryFlow.Sales.Api.Data;
using InventoryFlow.Sales.Api.Entities;
using InventoryFlow.Sales.Api.Features.Orders.Commands.CreateSale;
using InventoryFlow.Shared.Events;
using MassTransit;
using MediatR;

namespace InventoryFlow.Sales.Api.Features.Orders.Command
{
    public class CreateSaleCommandHandler : IRequestHandler<CreateSaleCommand, Guid>
    {
        private readonly SalesDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateSaleCommandHandler(SalesDbContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Guid> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
        {
            // A. Siparişi Sales DB'ye kaydet
            var order = new SalesOrder
            {
                CustomerName = request.CustomerName,
                Items = request.Items.Select(i => new SalesOrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);

            // B. RabbitMQ'ya "Sipariş Oluştu, Stoktan Düşün" diye bağır
            await _publishEndpoint.Publish<IOrderCreatedEvent>(new
            {
                OrderId = order.Id,
                OrderDate = order.OrderDate,
                Items = order.Items.Select(i => new
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            }, cancellationToken);

            return order.Id;
        }
    }
}
