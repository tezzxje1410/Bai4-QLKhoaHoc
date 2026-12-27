using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DTO
{
    public class DangKyDTO
    {
        public string MaHV { get; set; } = string.Empty;
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public int SoTinChi { get; set; }
        public DateTime NgayDangKy { get; set; }
        public decimal? DiemTongKet { get; set; }
        public string? GhiChu { get; set; }
        public string TrangThai => DiemTongKet.HasValue ? "Hoàn thành" : "Mới đăng ký";
    }
}
