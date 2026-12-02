using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/dang-nhap")]
    public class DangNhapController : ControllerBase
    {
        // POST: api/dang-nhap/dang-ky
        [HttpPost("dang-ky")]
        public IActionResult DangKy()
        {
            return Ok(new { message = "API đăng ký tài khoản" });
        }

        // POST: api/dang-nhap/dang-nhap
        [HttpPost("dang-nhap")]
        public IActionResult DangNhap()
        {
            return Ok(new { message = "API đăng nhập" });
        }

        // POST: api/dang-nhap/dang-xuat
        [HttpPost("dang-xuat")]
        public IActionResult DangXuat()
        {
            return Ok(new { message = "API đăng xuất" });
        }

        // GET: api/dang-nhap/thong-tin
        [HttpGet("thong-tin")]
        public IActionResult LayThongTinTaiKhoan()
        {
            return Ok(new { message = "API lấy thông tin tài khoản" });
        }

        // POST: api/dang-nhap/doi-mat-khau
        [HttpPost("doi-mat-khau")]
        public IActionResult DoiMatKhau()
        {
            return Ok(new { message = "API đổi mật khẩu" });
        }
    }
}
