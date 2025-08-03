using Microsoft.AspNetCore.Mvc;

namespace IntegrationAPI.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class IsAliveController : ControllerBase
    {
        [HttpGet]
        public IActionResult IsAlive()
        {
            return Ok(new { success = true, message = "API is alive" });
        }
    }
}
