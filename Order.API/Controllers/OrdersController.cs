using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.API.Application.Requests;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}