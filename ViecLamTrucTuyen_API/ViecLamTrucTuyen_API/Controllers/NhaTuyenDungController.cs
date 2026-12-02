using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/nha-tuyen-dung")]
    public class NhaTuyenDungController : ControllerBase
    {
        // GET: api/nha-tuyen-dung/thong-tin
        [HttpGet("thong-tin")]
        public IActionResult LayThongTinNhaTuyenDung()
        {
            return Ok(new { message = "API thông tin nhà tuyển dụng" });
        }

        // GET: api/nha-tuyen-dung/5
        [HttpGet("{id}")]
        public IActionResult LayChiTietNhaTuyenDung(int id)
        {
            return Ok(new { message = "API chi tiết nhà tuyển dụng", id });
        }

        // POST: api/nha-tuyen-dung/cap-nhat
        [HttpPost("cap-nhat")]
        public IActionResult CapNhatThongTin()
        {
            return Ok(new { message = "API cập nhật nhà tuyển dụng" });
        }
    }
}
