using InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetAllLots;
using InventoryFlow.Inventory.Api.Features.Inventory.Queries.GetStockSummary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InventoryFlow.Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("lots")]
        public async Task<IActionResult> GetAllLots()
        {
            var query = new GetAllLotsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetStockSummary()
        {
            var query = new GetStockSummaryQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
