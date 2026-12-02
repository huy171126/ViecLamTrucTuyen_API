using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/ung-vien")]
    public class UngVienController : ControllerBase
    {
        // GET: api/ung-vien/thong-tin
        [HttpGet("thong-tin")]
        public IActionResult LayThongTinCaNhan()
        {
            return Ok(new { message = "API lấy thông tin ứng viên" });
        }

        // GET: api/ung-vien/5
        [HttpGet("{id}")]
        public IActionResult LayThongTinUngVien(int id)
        {
            return Ok(new
            {
                message = "API xem thông tin ứng viên",
                ungVienId = id
            });
        }

        // POST: api/ung-vien/cap-nhat
        [HttpPost("cap-nhat")]
        public IActionResult CapNhatThongTin()
        {
            return Ok(new { message = "API cập nhật thông tin ứng viên" });
        }
    }
}
