using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DTO
{
    public class ThongKeHocTapDTO
    {
        public int SoMonDaDangKy { get; set; }
        public int TongSoTinChi { get; set; }
        public decimal? GPA { get; set; }
        public string XepLoai { get; set; } = "Chưa có điểm";
    }
}
