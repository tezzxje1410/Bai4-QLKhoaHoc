using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO.Entities
{
    public class HocVien
    {
        public string MaHV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string? Lop { get; set; }
        public ICollection<DangKy> DangKys { get; set; } = new List<DangKy>();
    }
}
