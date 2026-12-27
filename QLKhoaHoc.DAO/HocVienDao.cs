using Microsoft.EntityFrameworkCore;
using QLKhoaHoc.DAO.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO
{
    public class HocVienDAO
    {
        public List<HocVien> GetAll()
        {
            using var db = new QLKhoaHocDbContext();
            return db.HocViens
                     .AsNoTracking()
                     .OrderBy(h => h.MaHV)
                     .ToList();
        }
        // Tìm kiếm theo mã, tên, lớp hoặc email
        public List<HocVien> Search(string keyword)
        {
            using var db = new QLKhoaHocDbContext();
            var kw = keyword.Trim();
            return db.HocViens
                     .AsNoTracking()
                     .Where(h => h.MaHV.Contains(kw)
                              || h.HoTen.Contains(kw)
                              || h.Email.Contains(kw)
                              || (h.Lop != null && h.Lop.Contains(kw)))
                     .OrderBy(h => h.MaHV)
                     .ToList();
        }
        public HocVien? GetById(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            return db.HocViens.AsNoTracking().FirstOrDefault(h => h.MaHV == maHV);
        }
        public bool ExistsMaHV(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            return db.HocViens.Any(h => h.MaHV == maHV);
        }
        public bool ExistsEmail(string email, string? excludeMaHV = null)
        {
            using var db = new QLKhoaHocDbContext();
            return db.HocViens.Any(h => h.Email == email && h.MaHV != excludeMaHV);
        }
        public void Add(HocVien hv)
        {
            using var db = new QLKhoaHocDbContext();
            db.HocViens.Add(hv);
            db.SaveChanges();
        }
        public void Update(HocVien hv)
        {
            using var db = new QLKhoaHocDbContext();
            var existing = db.HocViens.Find(hv.MaHV);
            if (existing == null) return;
            existing.HoTen = hv.HoTen;
            existing.Email = hv.Email;
            existing.NgaySinh = hv.NgaySinh;
            existing.Lop = hv.Lop;
            db.SaveChanges();
        }
        public void Delete(string maHV)
        {
            using var db = new QLKhoaHocDbContext();
            var existing = db.HocViens.Find(maHV);
            if (existing == null) return;
            db.HocViens.Remove(existing);
            db.SaveChanges();
        }
    }
}
