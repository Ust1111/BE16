using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoinBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestAuthController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() 
            => Ok(new { message = "Доступно всем" });

        [HttpGet("user")]
        [Authorize]
        public IActionResult UserOnly() 
            => Ok(new { message = "Доступно авторизованным" });

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly() 
            => Ok(new { message = "Доступно только админам" });
    }
}