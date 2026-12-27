using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO.Entities
{
    public class KhoaHoc
    {
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public int SoTinChi { get; set; }
        public decimal HocPhi { get; set; }
        public ICollection<DangKy> DangKys { get; set; } = new List<DangKy>();
    }
}
