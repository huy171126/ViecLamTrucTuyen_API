using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                success = true,
                message = "API đang hoạt động!",
                data = "Hello JobPortalAPI"
            });
        }

        [HttpGet("hello")]
        public IActionResult Hello()
        {
            return Ok("Xin chào! API hoạt động bình thường.");
        }
    }
}
