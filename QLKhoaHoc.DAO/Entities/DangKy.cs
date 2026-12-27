using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO.Entities
{
    public class DangKy
    {
        public string MaHV { get; set; } = string.Empty;
        public string MaKH { get; set; } = string.Empty;
        public DateTime NgayDangKy { get; set; }
        public decimal? DiemTongKet { get; set; }
        public string? GhiChu { get; set; }
        public HocVien HocVien { get; set; } = null!;
        public KhoaHoc KhoaHoc { get; set; } = null!;
    }
}
