using Microsoft.AspNetCore.Mvc;


namespace VP_lab_11_MVP_WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController: ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Getto Pakistan");
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok($"You requested data for ID: {id}");
        }
    }
}
