using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/nha-tuyen-dung/ho-so-ung-tuyen")]
    public class QuanLyHoSoUngTuyenController : ControllerBase
    {
        // GET: api/nha-tuyen-dung/ho-so-ung-tuyen
        [HttpGet]
        public IActionResult LayDanhSachHoSo()
        {
            return Ok(new { message = "API danh sách hồ sơ ứng tuyển" });
        }

        // GET: api/nha-tuyen-dung/ho-so-ung-tuyen/5
        [HttpGet("{id}")]
        public IActionResult LayChiTietHoSo(int id)
        {
            return Ok(new { message = "API chi tiết hồ sơ ứng tuyển", id });
        }

        // GET: api/nha-tuyen-dung/ho-so-ung-tuyen/theo-tin/5
        [HttpGet("theo-tin/{viecLamId}")]
        public IActionResult LayHoSoTheoTin(int viecLamId)
        {
            return Ok(new
            {
                message = "API hồ sơ ứng tuyển theo tin tuyển dụng",
                viecLamId
            });
        }

        // POST: api/nha-tuyen-dung/ho-so-ung-tuyen/cap-nhat-trang-thai/5
        [HttpPost("cap-nhat-trang-thai/{id}")]
        public IActionResult CapNhatTrangThai(int id)
        {
            return Ok(new { message = "API cập nhật trạng thái hồ sơ", id });
        }
    }
}
