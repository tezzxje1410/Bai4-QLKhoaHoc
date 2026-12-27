using ClosedXML.Excel;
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
    public class DangKyBUS
    {
        public const int MAX_TIN_CHI = 20;
        private readonly DangKyDAO _dangKyDao = new();
        private readonly KhoaHocDAO _khoaHocDao = new();
        public List<DangKyDTO> GetByHocVien(string maHV)
        {
            return _dangKyDao.GetByHocVien(maHV)
                .Select(d => new DangKyDTO
                {
                    MaHV = d.MaHV,
                    MaKH = d.MaKH,
                    TenKH = d.KhoaHoc.TenKH,
                    SoTinChi = d.KhoaHoc.SoTinChi,
                    NgayDangKy = d.NgayDangKy,
                    DiemTongKet = d.DiemTongKet,
                    GhiChu = d.GhiChu
                })
                .ToList();
        }
        public HashSet<string> GetRegisteredCourseIds(string maHV)
        {
            return _dangKyDao.GetRegisteredCourseIds(maHV).ToHashSet();
        }
        public void DangKyNhieuMon(string maHV, List<string> danhSachMaKH)
        {
            if (string.IsNullOrWhiteSpace(maHV))
                throw new ArgumentException("Vui lòng chọn học viên.");
            var dsChon = danhSachMaKH.Distinct().ToList();
            if (dsChon.Count == 0)
                throw new ArgumentException("Vui lòng chọn ít nhất 1 khóa học để đăng ký.");
            // 1. Kiểm tra không đăng ký trùng môn đã học/đã đăng ký
            var daDangKy = _dangKyDao.GetRegisteredCourseIds(maHV).ToHashSet();
            var monTrung = dsChon.Where(ma => daDangKy.Contains(ma)).ToList();
            if (monTrung.Count > 0)
                throw new InvalidOperationException($"Học viên đã đăng ký môn: {string.Join(", ", monTrung)}.");
            // 2. Kiểm tra tổng số tín chỉ không vượt quá 20
            int tinChiHienTai = _dangKyDao.GetTotalCredits(maHV);
            var tatCaKhoaHoc = _khoaHocDao.GetAll();
            int tinChiMoi = tatCaKhoaHoc
                .Where(k => dsChon.Contains(k.MaKH))
                .Sum(k => k.SoTinChi);
            if (tinChiHienTai + tinChiMoi > MAX_TIN_CHI)
            {
                throw new InvalidOperationException(
                    $"Tổng số tín chỉ vượt quá quy định ({MAX_TIN_CHI} tín chỉ)!\n" +
                    $"Hiện tại: {tinChiHienTai} TC + Đăng ký thêm: {tinChiMoi} TC = {tinChiHienTai + tinChiMoi} TC.");
            }
            // 3. Lưu các đăng ký mới (không gán NgayDangKy để SQL Server tự dùng DEFAULT GETDATE())
            var danhSachMoi = dsChon.Select(maKH => new DangKy
            {
                MaHV = maHV,
                MaKH = maKH
            }).ToList();
            _dangKyDao.AddRange(danhSachMoi);
        }
        public void LuuDiem(string maHV, List<DangKyDTO> danhSach)
        {
            var updates = new List<(string MaKH, decimal? DiemTongKet, string? GhiChu)>();
            foreach (var item in danhSach)
            {
                if (item.DiemTongKet.HasValue && (item.DiemTongKet.Value < 0 || item.DiemTongKet.Value > 10))
                {
                    throw new ArgumentException(
                        $"Điểm của môn '{item.MaKH} - {item.TenKH}' phải nằm trong khoảng từ 0 đến 10.");
                }
                updates.Add((
                    item.MaKH,
                    item.DiemTongKet.HasValue ? Math.Round(item.DiemTongKet.Value, 2) : null,
                    string.IsNullOrWhiteSpace(item.GhiChu) ? null : item.GhiChu.Trim()
                ));
            }
            _dangKyDao.UpdateGrades(maHV, updates);
        }
        // Tính Tổng tín chỉ, GPA có trọng số tín chỉ và Xếp loại học lực
        public ThongKeHocTapDTO TinhThongKe(List<DangKyDTO> danhSach)
        {
            var kq = new ThongKeHocTapDTO
            {
                SoMonDaDangKy = danhSach.Count,
                TongSoTinChi = danhSach.Sum(x => x.SoTinChi)
            };
            var monCoDiem = danhSach.Where(x => x.DiemTongKet.HasValue).ToList();
            int tongTinChiCoDiem = monCoDiem.Sum(x => x.SoTinChi);
            if (tongTinChiCoDiem == 0)
            {
                kq.GPA = null;
                kq.XepLoai = "Chưa có điểm";
                return kq;
            }
            decimal tongDiemTrongSo = monCoDiem.Sum(x => x.DiemTongKet!.Value * x.SoTinChi);
            decimal gpa = Math.Round(tongDiemTrongSo / tongTinChiCoDiem, 2);
            kq.GPA = gpa;
            kq.XepLoai = gpa switch
            {
                >= 9.0m => "Xuất sắc",
                >= 8.0m => "Giỏi",
                >= 6.5m => "Khá",
                >= 5.0m => "Trung bình",
                _ => "Yếu"
            };
            return kq;
        }
        // Xuất bảng điểm của học viên đang chọn ra file Excel (.xlsx)
        public void XuatBangDiemExcel(HocVienDTO hv, List<DangKyDTO> danhSach, ThongKeHocTapDTO thongKe, string filePath)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("BangDiem");
            // Tiêu đề
            ws.Cell("A1").Value = "BẢNG ĐIỂM HỌC VIÊN";
            ws.Range("A1:H1").Merge().Style
                .Font.SetBold(true)
                .Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            // Thông tin học viên
            ws.Cell("A3").Value = "Mã học viên:"; ws.Cell("B3").Value = hv.MaHV;
            ws.Cell("D3").Value = "Họ và tên:"; ws.Cell("E3").Value = hv.HoTen;
            ws.Cell("A4").Value = "Lớp:"; ws.Cell("B4").Value = hv.Lop ?? "";
            ws.Cell("D4").Value = "Email:"; ws.Cell("E4").Value = hv.Email;
            ws.Cell("A5").Value = "Ngày sinh:"; ws.Cell("B5").Value = hv.NgaySinh.ToString("dd/MM/yyyy");
            ws.Range("A3:A5").Style.Font.SetBold(true);
            ws.Range("D3:D4").Style.Font.SetBold(true);
            // Header bảng điểm
            int headerRow = 7;
            string[] headers = { "STT", "Mã KH", "Tên Khóa Học", "Số Tín Chỉ", "Ngày Đăng Ký", "Điểm Tổng Kết", "Trạng Thái", "Ghi Chú" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(headerRow, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.SetBold(true);
                cell.Style.Fill.SetBackgroundColor(XLColor.LightSteelBlue);
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }
            // Dữ liệu từng môn
            int row = headerRow + 1;
            for (int i = 0; i < danhSach.Count; i++)
            {
                var item = danhSach[i];
                ws.Cell(row, 1).Value = i + 1;
                ws.Cell(row, 2).Value = item.MaKH;
                ws.Cell(row, 3).Value = item.TenKH;
                ws.Cell(row, 4).Value = item.SoTinChi;
                ws.Cell(row, 5).Value = item.NgayDangKy.ToString("dd/MM/yyyy");
                if (item.DiemTongKet.HasValue)
                    ws.Cell(row, 6).Value = item.DiemTongKet.Value;
                else
                    ws.Cell(row, 6).Value = "-";
                ws.Cell(row, 7).Value = item.TrangThai;
                ws.Cell(row, 8).Value = item.GhiChu ?? "";
                row++;
            }
            // Kẻ khung bảng
            var tableRange = ws.Range(headerRow, 1, Math.Max(headerRow, row - 1), 8);
            tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            // Tổng kết
            int sumRow = row + 1;
            ws.Cell(sumRow, 1).Value = $"Tổng số môn: {thongKe.SoMonDaDangKy}";
            ws.Cell(sumRow, 3).Value = $"Tổng số tín chỉ: {thongKe.TongSoTinChi}";
            ws.Cell(sumRow, 5).Value = $"GPA tích lũy: {(thongKe.GPA.HasValue ? thongKe.GPA.Value.ToString("0.00") : "Chưa có")}";
            ws.Cell(sumRow, 7).Value = $"Xếp loại: {thongKe.XepLoai}";
            ws.Range(sumRow, 1, sumRow, 8).Style.Font.SetBold(true);
            ws.Columns().AdjustToContents();
            wb.SaveAs(filePath);
        }
    }
}
