using Microsoft.EntityFrameworkCore;
using QLKhoaHoc.DAO.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO
{
    public class KhoaHocDAO
    {
        public List<KhoaHoc> GetAll()
        {
            using var db = new QLKhoaHocDbContext();
            return db.KhoaHocs
                     .AsNoTracking()
                     .OrderBy(k => k.MaKH)
                     .ToList();
        }
        public List<KhoaHoc> Search(string keyword)
        {
            using var db = new QLKhoaHocDbContext();
            var kw = keyword.Trim();
            return db.KhoaHocs
                     .AsNoTracking()
                     .Where(k => k.MaKH.Contains(kw) || k.TenKH.Contains(kw))
                     .OrderBy(k => k.MaKH)
                     .ToList();
        }
        public bool ExistsMaKH(string maKH)
        {
            using var db = new QLKhoaHocDbContext();
            return db.KhoaHocs.Any(k => k.MaKH == maKH);
        }
        public bool HasRegistrations(string maKH)
        {
            using var db = new QLKhoaHocDbContext();
            return db.DangKys.Any(d => d.MaKH == maKH);
        }
        public void Add(KhoaHoc kh)
        {
            using var db = new QLKhoaHocDbContext();
            db.KhoaHocs.Add(kh);
            db.SaveChanges();
        }
        public void Update(KhoaHoc kh)
        {
            using var db = new QLKhoaHocDbContext();
            var existing = db.KhoaHocs.Find(kh.MaKH);
            if (existing == null) return;
            existing.TenKH = kh.TenKH;
            existing.SoTinChi = kh.SoTinChi;
            existing.HocPhi = kh.HocPhi;
            db.SaveChanges();
        }
        public void Delete(string maKH)
        {
            using var db = new QLKhoaHocDbContext();
            var existing = db.KhoaHocs.Find(maKH);
            if (existing == null) return;
            db.KhoaHocs.Remove(existing);
            db.SaveChanges(); // Nếu có đăng ký, SQL Server (Restrict) sẽ ném DbUpdateException
        }
    }
}
