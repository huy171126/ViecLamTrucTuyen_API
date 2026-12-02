using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/viec-lam")]
    public class ViecLamController : ControllerBase
    {
        // GET: api/viec-lam
        [HttpGet]
        public IActionResult LayDanhSachViecLam()
        {
            return Ok(new { message = "API danh sách việc làm" });
        }

        // GET: api/viec-lam/5
        [HttpGet("{id}")]
        public IActionResult LayChiTietViecLam(int id)
        {
            return Ok(new { message = "API chi tiết việc làm", viecLamId = id });
        }

        // GET: api/viec-lam/tim-kiem?tuKhoa=nhan vien
        [HttpGet("tim-kiem")]
        public IActionResult TimKiemViecLam(string? tuKhoa)
        {
            return Ok(new { message = "API tìm kiếm việc làm", tuKhoa });
        }

        // GET: api/viec-lam/loc?diaDiem=Ha Noi
        [HttpGet("loc")]
        public IActionResult LocViecLam(string? diaDiem, decimal? luongToiThieu)
        {
            return Ok(new
            {
                message = "API lọc việc làm",
                diaDiem,
                luongToiThieu
            });
        }
    }
}
