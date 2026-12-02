using Microsoft.AspNetCore.Mvc;

namespace ViecLamTrucTuyen_API.Controllers
{
    [ApiController]
    [Route("api/viec-lam-da-luu")]
    public class ViecLamDaLuuController : ControllerBase
    {
        // GET: api/viec-lam-da-luu
        [HttpGet]
        public IActionResult LayDanhSachViecLamDaLuu()
        {
            return Ok(new { message = "API danh sách việc làm đã lưu" });
        }

        // GET: api/viec-lam-da-luu/kiem-tra/5
        [HttpGet("kiem-tra/{viecLamId}")]
        public IActionResult KiemTraDaLuu(int viecLamId)
        {
            return Ok(new { message = "API kiểm tra việc làm đã lưu", viecLamId });
        }

        // POST: api/viec-lam-da-luu/them/5
        [HttpPost("them/{viecLamId}")]
        public IActionResult LuuViecLam(int viecLamId)
        {
            return Ok(new { message = "API lưu việc làm", viecLamId });
        }

        // POST: api/viec-lam-da-luu/bo-luu/5
        [HttpPost("bo-luu/{viecLamId}")]
        public IActionResult BoLuuViecLam(int viecLamId)
        {
            return Ok(new { message = "API bỏ lưu việc làm", viecLamId });
        }
    }
}
