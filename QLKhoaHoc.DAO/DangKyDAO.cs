using Microsoft.EntityFrameworkCore;
using QLKhoaHoc.DAO.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO
{
    public class DangKyDAO
    {
        // Dùng .Include(d => d.KhoaHoc) để lấy kèm TenKH, SoTinChi
        public List<DangKy> GetByHocVien(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            return db.DangKys
                     .AsNoTracking()
                     .Include(d => d.KhoaHoc)
                     .Where(d => d.MaHV == maHV)
                     .OrderBy(d => d.NgayDangKy)
                     .ToList();
        }
        public List<string> GetRegisteredCourseIds(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            return db.DangKys
                     .AsNoTracking()
                     .Where(d => d.MaHV == maHV)
                     .Select(d => d.MaKH)
                     .ToList();
        }
        public int GetTotalCredits(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            return db.DangKys
                     .Where(d => d.MaHV == maHV)
                     .Sum(d => (int?)d.KhoaHoc.SoTinChi) ?? 0;
        }
        public void AddRange(List<DangKy> list)
        {
            using var db = new QLKhoaHocDbContext();
            db.DangKys.AddRange(list);
            db.SaveChanges();
        }
        public void UpdateGrades(string maHV, List<(string MaKH, decimal? DiemTongKet, string? GhiChu)> updates)
        {
            using var db = new QLKhoaHocDbContext();
            var existingList = db.DangKys.Where(d => d.MaHV == maHV).ToList();
            foreach (var item in updates)
            {
                var record = existingList.FirstOrDefault(d => d.MaKH == item.MaKH);
                if (record != null)
                {
                    record.DiemTongKet = item.DiemTongKet;
                    record.GhiChu = item.GhiChu;
                }
            }
            db.SaveChanges();
        }
    }
}
