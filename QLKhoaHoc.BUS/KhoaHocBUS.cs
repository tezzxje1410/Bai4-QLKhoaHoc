using Microsoft.EntityFrameworkCore;
using QLKhoaHoc.DAO.Entities;
using QLKhoaHoc.DAO;
using QLKhoaHoc.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKhoaHoc.BUS
{
    public class KhoaHocBUS
    {
        private readonly KhoaHocDAO _dao = new();
        public List<KhoaHocDTO> GetAll() => _dao.GetAll().Select(ToDTO).ToList();
        public List<KhoaHocDTO> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
            return _dao.Search(keyword).Select(ToDTO).ToList();
        }
        public void Add(KhoaHocDTO dto)
        {
            Validate(dto, isNew: true);
            _dao.Add(ToEntity(dto));
        }
        public void Update(KhoaHocDTO dto)
        {
            Validate(dto, isNew: false);
            _dao.Update(ToEntity(dto));
        }
        public void Delete(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                throw new ArgumentException("Vui lòng chọn khóa học cần xóa.");
            maKH = maKH.Trim();
            if (_dao.HasRegistrations(maKH))
                throw new InvalidOperationException("Không thể xóa khóa học đã có học viên đăng ký!");
            try
            {
                _dao.Delete(maKH);
            }
            catch (DbUpdateException)
            {
                // Phòng trường hợp chạm DeleteBehavior.Restrict ở SQL Server
                throw new InvalidOperationException("Không thể xóa khóa học vì đang có học viên đăng ký.");
            }
        }
        private void Validate(KhoaHocDTO dto, bool isNew)
        {
            dto.MaKH = dto.MaKH.Trim();
            dto.TenKH = dto.TenKH.Trim();
            if (string.IsNullOrEmpty(dto.MaKH) || dto.MaKH.Length > 10)
                throw new ArgumentException("Mã khóa học không được trống và tối đa 10 ký tự.");
            if (isNew && _dao.ExistsMaKH(dto.MaKH))
                throw new InvalidOperationException($"Mã khóa học '{dto.MaKH}' đã tồn tại.");
            if (string.IsNullOrEmpty(dto.TenKH))
                throw new ArgumentException("Tên khóa học không được để trống.");
            if (dto.SoTinChi < 1 || dto.SoTinChi > 10)
                throw new ArgumentException("Số tín chỉ phải nằm trong khoảng từ 1 đến 10.");
            if (dto.HocPhi < 0)
                throw new ArgumentException("Học phí không được nhỏ hơn 0.");
        }
        private static KhoaHocDTO ToDTO(KhoaHoc k) => new()
        {
            MaKH = k.MaKH,
            TenKH = k.TenKH,
            SoTinChi = k.SoTinChi,
            HocPhi = k.HocPhi
        };
        private static KhoaHoc ToEntity(KhoaHocDTO d) => new()
        {
            MaKH = d.MaKH,
            TenKH = d.TenKH,
            SoTinChi = d.SoTinChi,
            HocPhi = d.HocPhi
        };
    }
}
