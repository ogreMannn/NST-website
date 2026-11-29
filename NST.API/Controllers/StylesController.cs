using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NST.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StylesController : ControllerBase
    {
        [HttpGet("styles")]
        
        public IActionResult GetStyles()
        {
            return Ok();
        }


        
    }
}
