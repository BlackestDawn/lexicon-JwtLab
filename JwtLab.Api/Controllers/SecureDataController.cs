using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtLab.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SecureDataControllerController : ControllerBase
{
    [HttpGet]
    public IActionResult GetSecureData()
    {
        var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        return Ok(new { Message = $"Congratulation {userName}, you've reached a secure endpoint!" });
    }
}
