using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ResourceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    // GET
    [HttpGet]
    [Authorize]
    public IActionResult Get()
    {
        return Ok(new
        {
            IsAuthenticated = User.Identity?.IsAuthenticated,
            Claims = User.Claims.Select(c => new
            {
                c.Type,
                c.Value
            })
        });
    }

    [HttpGet]
    [Route("/api/[controller]/[action]")]
    public IActionResult Details()
    {
        return Ok("This is an unprotected endpoint");
    }
}