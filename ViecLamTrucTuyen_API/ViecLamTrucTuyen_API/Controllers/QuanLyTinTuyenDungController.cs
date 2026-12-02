using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/nha-tuyen-dung/tin-tuyen-dung")]
    public class QuanLyTinTuyenDungController : ControllerBase
    {
        // GET: api/nha-tuyen-dung/tin-tuyen-dung
        [HttpGet]
        public IActionResult LayDanhSachTin()
        {
            return Ok(new { message = "API danh sách tin tuyển dụng" });
        }

        // GET: api/nha-tuyen-dung/tin-tuyen-dung/5
        [HttpGet("{id}")]
        public IActionResult LayChiTietTin(int id)
        {
            return Ok(new { message = "API chi tiết tin tuyển dụng", id });
        }

        // POST: api/nha-tuyen-dung/tin-tuyen-dung/dang-tin
        [HttpPost("dang-tin")]
        public IActionResult DangTin()
        {
            return Ok(new { message = "API đăng tin tuyển dụng" });
        }

        // POST: api/nha-tuyen-dung/tin-tuyen-dung/cap-nhat/5
        [HttpPost("cap-nhat/{id}")]
        public IActionResult CapNhatTin(int id)
        {
            return Ok(new { message = "API cập nhật tin tuyển dụng", id });
        }

        // POST: api/nha-tuyen-dung/tin-tuyen-dung/xoa/5
        [HttpPost("xoa/{id}")]
        public IActionResult XoaTin(int id)
        {
            return Ok(new { message = "API xóa tin tuyển dụng", id });
        }
    }
}
