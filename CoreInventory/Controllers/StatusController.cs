using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreInventory.Controllers
{
    // 1. Decoradores de la clase
    [ApiController]
    [Route("api/[controller]")]

    // 2. Herencia de ControllerBase
    public class StatusController : ControllerBase
    {
        // 3. El Endpoint (El método que responde)
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            // Retorna un código HTTP 200 (OK) con la palabra "pong"
            return Ok("pong");
        }
    }

}
