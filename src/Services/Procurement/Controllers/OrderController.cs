using MediatR;
using Microsoft.AspNetCore.Mvc;
using InventoryFlow.Procurement.Api.Features.Orders.Commands.CreateOrder;
using InventoryFlow.Procurement.Api.Features.Orders.Queries.GetAllOrders;
using InventoryFlow.Procurement.Api.Features.Orders.Queries.GetOrderById;

namespace InventoryFlow.Procurement.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllOrdersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetOrderByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new
            {
                Id = id,
                Message = "Siparis basariyla alindi ve stok giris islemi baslatildi."
            });
        }
    }
}
