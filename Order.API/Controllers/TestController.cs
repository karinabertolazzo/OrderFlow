using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.API.Application.Requests;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IMediator _mediator;

    public TestController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> Get(Guid userId)
    {
        var result = await _mediator.Send(new TestRequest
        {
            UserId = userId
        });

        return Ok(result);
    }
}