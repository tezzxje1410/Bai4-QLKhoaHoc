using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DTO
{
    public class HocVienDTO
    {
        public string MaHV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string? Lop { get; set; }
        // Dùng để hiển thị đẹp trên ComboBox: "HV001 - Nguyễn Trần Minh Khôi"
        public string HienThi => $"{MaHV} - {HoTen}";
    }
}
