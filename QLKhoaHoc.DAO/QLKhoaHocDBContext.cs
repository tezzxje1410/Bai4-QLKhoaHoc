using Microsoft.EntityFrameworkCore;
using QLKhoaHoc.DAO.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.DAO
{
    public class QLKhoaHocDbContext : DbContext
    {
        public DbSet<HocVien> HocViens { get; set; }
        public DbSet<KhoaHoc> KhoaHocs { get; set; }
        public DbSet<DangKy> DangKys { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=.;Database=QLKhoaHoc_DB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Bảng HocVien
            modelBuilder.Entity<HocVien>(entity =>
            {
                entity.ToTable("HocVien");
                entity.HasKey(h => h.MaHV);
                entity.Property(h => h.MaHV).HasMaxLength(10).IsUnicode(false);
                entity.Property(h => h.HoTen).HasMaxLength(100).IsRequired();
                entity.Property(h => h.Email).HasMaxLength(100).IsUnicode(false).IsRequired();
                entity.Property(h => h.NgaySinh).HasColumnType("date");
                entity.HasIndex(h => h.Email).IsUnique();
                entity.Property(h => h.Lop).HasMaxLength(50);
            });
            // 2. Bảng KhoaHoc
            modelBuilder.Entity<KhoaHoc>(entity =>
            {
                entity.ToTable("KhoaHoc", t =>
                    t.HasCheckConstraint("CK_KhoaHoc_SoTinChi", "[SoTinChi] >= 1 AND [SoTinChi] <= 10"));
                entity.HasKey(k => k.MaKH);
                entity.Property(k => k.MaKH).HasMaxLength(10).IsUnicode(false);
                entity.Property(k => k.TenKH).HasMaxLength(100).IsRequired();
                entity.Property(k => k.SoTinChi).IsRequired();
                entity.Property(k => k.HocPhi).HasColumnType("decimal(18,0)");
            });
            // 3. Bảng DangKy (Khóa chính phức hợp + Restrict)
            modelBuilder.Entity<DangKy>(entity =>
            {
                entity.ToTable("DangKy", t =>
                    t.HasCheckConstraint("CK_DangKy_DiemTongKet",
                        "[DiemTongKet] IS NULL OR ([DiemTongKet] >= 0 AND [DiemTongKet] <= 10)"));
                entity.HasKey(d => new { d.MaHV, d.MaKH });
                entity.Property(d => d.MaHV).HasMaxLength(10).IsUnicode(false);
                entity.Property(d => d.MaKH).HasMaxLength(10).IsUnicode(false);
                entity.Property(d => d.NgayDangKy)
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(d => d.GhiChu).HasMaxLength(200);
                // thiet lap khoa ngoai 
                entity.Property(d => d.DiemTongKet).HasColumnType("decimal(4,2)");
                entity.HasOne(d => d.HocVien)
                      .WithMany(h => h.DangKys)
                      .HasForeignKey(d => d.MaHV)
                      .OnDelete(DeleteBehavior.Cascade);
                // Ngăn xóa khóa học đã có học viên đăng ký
                entity.HasOne(d => d.KhoaHoc)
                      .WithMany(k => k.DangKys)
                      .HasForeignKey(d => d.MaKH)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            // 4. Seeding dữ liệu mẫu (5 Học viên, 6 Khóa học, 5 Đăng ký)
            modelBuilder.Entity<HocVien>().HasData(
                new HocVien { MaHV = "HV001", HoTen = "Nguyễn Trần Minh Khôi", Email = "khointm@student.edu.vn", NgaySinh = new DateTime(2004, 8, 12), Lop = "CNTT-K22B" },
                new HocVien { MaHV = "HV002", HoTen = "Trần Thị Lan Anh", Email = "anhttl@student.edu.vn", NgaySinh = new DateTime(2004, 3, 25), Lop = "CNTT-K22A" },
                new HocVien { MaHV = "HV003", HoTen = "Lê Hoàng Nam", Email = "namlh@student.edu.vn", NgaySinh = new DateTime(2003, 11, 5), Lop = "KTPM-K21A" },
                new HocVien { MaHV = "HV004", HoTen = "Phạm Minh Đức", Email = "ducpm@student.edu.vn", NgaySinh = new DateTime(2004, 1, 19), Lop = "HTTT-K22A" },
                new HocVien { MaHV = "HV005", HoTen = "Võ Thị Thu Hà", Email = "havtt@student.edu.vn", NgaySinh = new DateTime(2005, 6, 30), Lop = "CNTT-K23A" }
);
            modelBuilder.Entity<KhoaHoc>().HasData(
                new KhoaHoc { MaKH = "KH001", TenKH = "Lập trình C# căn bản", SoTinChi = 3, HocPhi = 1800000m },
                new KhoaHoc { MaKH = "KH002", TenKH = "Cơ sở dữ liệu SQL Server", SoTinChi = 3, HocPhi = 1800000m },
                new KhoaHoc { MaKH = "KH003", TenKH = "Lập trình Cơ sở dữ liệu", SoTinChi = 3, HocPhi = 2100000m },
                new KhoaHoc { MaKH = "KH004", TenKH = "Lập trình Web nâng cao", SoTinChi = 3, HocPhi = 2200000m },
                new KhoaHoc { MaKH = "KH005", TenKH = "Trí tuệ nhân tạo cơ bản", SoTinChi = 4, HocPhi = 2800000m },
                new KhoaHoc { MaKH = "KH006", TenKH = "An toàn thông tin", SoTinChi = 2, HocPhi = 1500000m }
            );
            modelBuilder.Entity<DangKy>().HasData(
                new DangKy { MaHV = "HV001", MaKH = "KH001", NgayDangKy = new DateTime(2025, 9, 15), DiemTongKet = 8.5m, GhiChu = "Hoàn thành tốt" },
                new DangKy { MaHV = "HV001", MaKH = "KH002", NgayDangKy = new DateTime(2025, 9, 20), DiemTongKet = 7.8m },
                new DangKy { MaHV = "HV001", MaKH = "KH003", NgayDangKy = new DateTime(2026, 10, 12), DiemTongKet = 9.2m, GhiChu = "Xuất sắc" },
                new DangKy { MaHV = "HV002", MaKH = "KH001", NgayDangKy = new DateTime(2025, 9, 16), DiemTongKet = 8.0m },
                new DangKy { MaHV = "HV003", MaKH = "KH004", NgayDangKy = new DateTime(2026, 10, 15), DiemTongKet = null }
            );
        }
    }
}
