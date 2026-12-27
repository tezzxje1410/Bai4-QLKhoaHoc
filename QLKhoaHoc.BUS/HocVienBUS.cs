using QLKhoaHoc.DAO.Entities;
using QLKhoaHoc.DAO;
using QLKhoaHoc.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QLKhoaHoc.BUS
{
    public class HocVienBUS
    {
        private readonly HocVienDAO _dao = new();
        public List<HocVienDTO> GetAll() => _dao.GetAll().Select(ToDTO).ToList();
        public List<HocVienDTO> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
            return _dao.Search(keyword).Select(ToDTO).ToList();
        }
        public HocVienDTO? GetById(string maHV)
        {
            var hv = _dao.GetById(maHV);
            return hv == null ? null : ToDTO(hv);
        }
        public void Add(HocVienDTO dto)
        {
            Validate(dto, isNew: true);
            _dao.Add(ToEntity(dto));
        }
        public void Update(HocVienDTO dto)
        {
            Validate(dto, isNew: false);
            _dao.Update(ToEntity(dto));
        }
        public void Delete(string maHV)
        {
            if (string.IsNullOrWhiteSpace(maHV))
                throw new ArgumentException("Vui lòng chọn học viên cần xóa.");
            _dao.Delete(maHV.Trim());
        }
        private void Validate(HocVienDTO dto, bool isNew)
        {
            dto.MaHV = dto.MaHV.Trim();
            dto.HoTen = dto.HoTen.Trim();
            dto.Email = dto.Email.Trim();
            dto.Lop = string.IsNullOrWhiteSpace(dto.Lop) ? null : dto.Lop.Trim();
            if (string.IsNullOrEmpty(dto.MaHV) || dto.MaHV.Length > 10)
                throw new ArgumentException("Mã học viên không được trống và tối đa 10 ký tự.");
            if (isNew && _dao.ExistsMaHV(dto.MaHV))
                throw new InvalidOperationException($"Mã học viên '{dto.MaHV}' đã tồn tại.");
            if (string.IsNullOrEmpty(dto.HoTen))
                throw new ArgumentException("Họ tên học viên không được để trống.");
            if (!Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Email không đúng định dạng (ví dụ: ten@student.edu.vn).");
            if (_dao.ExistsEmail(dto.Email, isNew ? null : dto.MaHV))
                throw new InvalidOperationException($"Email '{dto.Email}' đã được sử dụng bởi học viên khác.");
            if (dto.NgaySinh.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không hợp lệ.");
        }
        private static HocVienDTO ToDTO(HocVien h) => new()
        {
            MaHV = h.MaHV,
            HoTen = h.HoTen,
            Email = h.Email,
            NgaySinh = h.NgaySinh,
            Lop = h.Lop
        };
        private static HocVien ToEntity(HocVienDTO d) => new()
        {
            MaHV = d.MaHV,
            HoTen = d.HoTen,
            Email = d.Email,
            NgaySinh = d.NgaySinh.Date,
            Lop = d.Lop
        };
    }
}
