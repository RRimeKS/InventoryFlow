using InventoryFlow.Sales.Api.Features.Orders.Commands.CreateSale;
using InventoryFlow.Sales.Api.Features.Orders.Queries.GetAllSales;
using InventoryFlow.Sales.Api.Features.Orders.Queries.GetSaleById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InventoryFlow.Sales.Api.Controllers
{
    [ApiController]
    [Route("api/sales")]
    public class SalesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SalesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllSalesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetSaleByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new
            {
                Id = id,
                Message = "Siparis alindi, stok dusum islemi baslatildi."
            });
        }
    }
}
