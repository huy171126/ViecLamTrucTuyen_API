using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/ung-tuyen")]
    public class UngTuyenController : ControllerBase
    {
        // GET: api/ung-tuyen
        [HttpGet]
        public IActionResult LayDanhSachDaUngTuyen()
        {
            return Ok(new { message = "API danh sách việc làm đã ứng tuyển" });
        }

        // GET: api/ung-tuyen/5
        [HttpGet("{id}")]
        public IActionResult LayChiTietUngTuyen(int id)
        {
            return Ok(new { message = "API chi tiết hồ sơ ứng tuyển", id });
        }

        // POST: api/ung-tuyen/gui-ho-so
        [HttpPost("gui-ho-so")]
        public IActionResult GuiHoSoUngTuyen()
        {
            return Ok(new { message = "API gửi hồ sơ ứng tuyển" });
        }

        // POST: api/ung-tuyen/huy/5
        [HttpPost("huy/{id}")]
        public IActionResult HuyUngTuyen(int id)
        {
            return Ok(new { message = "API hủy ứng tuyển", id });
        }
    }
}
