using APIThue.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace APIThue.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ThongTinThueController : ControllerBase
    {
        private readonly IConfiguration _config;
        public ThongTinThueController(IConfiguration config) => _config = config;
        private string GetConnection() => _config.GetConnectionString("DefaultConnection") ?? "";

        private static string capcha = "";

        [HttpGet("/capcha")]
        public IActionResult GetCapcha()
        {
            var random = new Random();
            capcha = random.Next(100000, 999999).ToString(); // 6 số
            return Ok(capcha);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id, string cap_cha)
        {
            if(capcha == cap_cha)
            {
                thue thongTinThue = null;
                using (SqlConnection conn = new SqlConnection(GetConnection()))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT * FROM thong_tin WHERE ma_so_thue=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        thongTinThue = new thue
                        {
                            MaSoThue = reader.GetInt32(0),
                            TenNguoiNopThue = reader.GetString(1),
                            DiaChi = reader.GetString(2),
                            CoQuanThue = reader.GetString(3),
                            TrangThai = reader.GetBoolean(4)
                        };
                    }
                }
                return thongTinThue == null ? NotFound() : Ok(thongTinThue);
            }
            return BadRequest("Sai hoặc chưa có captcha");
        }
    }
}
