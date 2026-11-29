using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NST.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StylesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public StylesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("styles")]
        public IActionResult GetStyles()
        {
            var styles = _configuration
                .GetSection("Styles")
                .GetChildren()
                .Select(style => new
                {
                    Id = int.Parse(style["Id"]),
                    Name = style["Name"],
                    ImageUrl = style["FileName"]


                }).ToList();


            return Ok(styles);
        }


        
    }
}
