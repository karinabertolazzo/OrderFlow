using Microsoft.AspNetCore.Mvc;
using Order.API.Services;

namespace Order.API.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    private readonly UserService _userService;

    public TestController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> Test(Guid userId)
    {
        var exists = await _userService.UserExists(userId);

        if (!exists)
            return NotFound("Usuário não existe");

        return Ok("Usuário existe");
    }
}