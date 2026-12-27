using System.ComponentModel;
using System.Globalization;
using QLKhoaHoc.BUS;
using QLKhoaHoc.DTO;

namespace QLKhoaHoc.GUI
{
    public partial class Form1 : Form
    {
        private readonly HocVienBUS _hocVienBus = new();
        private readonly KhoaHocBUS _khoaHocBus = new();
        private readonly DangKyBUS _dangKyBus = new();

        // Cache dữ liệu cho Tab 3
        private List<HocVienDTO> _dsHocVien = new();
        private List<KhoaHocDTO> _dsKhoaHoc = new();
        private BindingList<DangKyDTO> _dsDangKyHienTai = new();
        private HashSet<string> _maKHDaDangKy = new();
        private readonly HashSet<string> _maKHDangChon = new();
        private bool _dangTaiCheckList = false;

        // Màu trạng thái Học lực
        private static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);
        private static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadHocVienGrid();
                LoadKhoaHocGrid();
                LoadTab3Data();
                lblStatusDb.Text = "Connected: QLKhoaHoc_DB";
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = "Lỗi kết nối CSDL";
                MessageBox.Show($"Không thể tải dữ liệu từ CSDL:\n{ex.Message}",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Tab 1: Quản lý Học viên

        private void LoadHocVienGrid(string keyword = "")
        {
            var data = string.IsNullOrWhiteSpace(keyword)
                ? _hocVienBus.GetAll()
                : _hocVienBus.Search(keyword);
            dgvHocVien.DataSource = data;
        }

        private void DgvHocVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvHocVien.CurrentRow?.DataBoundItem is not HocVienDTO hv) return;
            txtMaHV.Text = hv.MaHV;
            txtMaHV.ReadOnly = true;
            txtHoTen.Text = hv.HoTen;
            txtEmail.Text = hv.Email;
            txtLop.Text = hv.Lop ?? "";
            dtpNgaySinh.Value = hv.NgaySinh < dtpNgaySinh.MinDate ? DateTime.Today : hv.NgaySinh;
        }

        private void ClearHocVienForm()
        {
            txtMaHV.Clear();
            txtMaHV.ReadOnly = false;
            txtHoTen.Clear();
            txtEmail.Clear();
            txtLop.Clear();
            dtpNgaySinh.Value = new DateTime(2004, 1, 1);
            dgvHocVien.ClearSelection();
            txtMaHV.Focus();
        }

        private HocVienDTO ReadHocVienFromForm() => new()
        {
            MaHV = txtMaHV.Text,
            HoTen = txtHoTen.Text,
            Email = txtEmail.Text,
            Lop = txtLop.Text,
            NgaySinh = dtpNgaySinh.Value.Date
        };

        private void BtnThemHV_Click(object? sender, EventArgs e)
        {
            try
            {
                _hocVienBus.Add(ReadHocVienFromForm());
                MessageBox.Show("Thêm học viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHocVienGrid(txtTimHV.Text);
                LoadTab3Data();
                ClearHocVienForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSuaHV_Click(object? sender, EventArgs e)
        {
            try
            {
                _hocVienBus.Update(ReadHocVienFromForm());
                MessageBox.Show("Cập nhật học viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHocVienGrid(txtTimHV.Text);
                LoadTab3Data();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaHV_Click(object? sender, EventArgs e)
        {
            string maHV = txtMaHV.Text.Trim();
            if (string.IsNullOrEmpty(maHV))
            {
                MessageBox.Show("Vui lòng chọn học viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa học viên '{maHV}'?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _hocVienBus.Delete(maHV);
                MessageBox.Show("Xóa học viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHocVienGrid(txtTimHV.Text);
                LoadTab3Data();
                ClearHocVienForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa học viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLamMoiHV_Click(object? sender, EventArgs e) => ClearHocVienForm();

        private void TxtTimHV_TextChanged(object? sender, EventArgs e) => LoadHocVienGrid(txtTimHV.Text);

        private void BtnResetTimHV_Click(object? sender, EventArgs e)
        {
            txtTimHV.Clear();
            LoadHocVienGrid();
        }

        #endregion

        #region Tab 2: Quản lý Khóa học

        private void LoadKhoaHocGrid(string keyword = "")
        {
            var data = string.IsNullOrWhiteSpace(keyword)
                ? _khoaHocBus.GetAll()
                : _khoaHocBus.Search(keyword);
            dgvKhoaHoc.DataSource = data;
        }

        private void DgvKhoaHoc_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvKhoaHoc.CurrentRow?.DataBoundItem is not KhoaHocDTO kh) return;
            txtMaKH.Text = kh.MaKH;
            txtMaKH.ReadOnly = true;
            txtTenKH.Text = kh.TenKH;
            nudSoTinChi.Value = Math.Clamp(kh.SoTinChi, (int)nudSoTinChi.Minimum, (int)nudSoTinChi.Maximum);
            nudHocPhi.Value = Math.Clamp(kh.HocPhi, nudHocPhi.Minimum, nudHocPhi.Maximum);
        }

        private void ClearKhoaHocForm()
        {
            txtMaKH.Clear();
            txtMaKH.ReadOnly = false;
            txtTenKH.Clear();
            nudSoTinChi.Value = 3;
            nudHocPhi.Value = 1800000;
            dgvKhoaHoc.ClearSelection();
            txtMaKH.Focus();
        }

        private KhoaHocDTO ReadKhoaHocFromForm() => new()
        {
            MaKH = txtMaKH.Text,
            TenKH = txtTenKH.Text,
            SoTinChi = (int)nudSoTinChi.Value,
            HocPhi = nudHocPhi.Value
        };

        private void BtnThemKH_Click(object? sender, EventArgs e)
        {
            try
            {
                _khoaHocBus.Add(ReadKhoaHocFromForm());
                MessageBox.Show("Thêm khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhoaHocGrid(txtTimKH.Text);
                LoadTab3Data();
                ClearKhoaHocForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSuaKH_Click(object? sender, EventArgs e)
        {
            try
            {
                _khoaHocBus.Update(ReadKhoaHocFromForm());
                MessageBox.Show("Cập nhật khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhoaHocGrid(txtTimKH.Text);
                LoadTab3Data();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaKH_Click(object? sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng chọn khóa học cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khóa học '{maKH}'?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _khoaHocBus.Delete(maKH);
                MessageBox.Show("Xóa khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhoaHocGrid(txtTimKH.Text);
                LoadTab3Data();
                ClearKhoaHocForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa khóa học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLamMoiKH_Click(object? sender, EventArgs e) => ClearKhoaHocForm();

        private void TxtTimKH_TextChanged(object? sender, EventArgs e) => LoadKhoaHocGrid(txtTimKH.Text);

        private void BtnResetTimKH_Click(object? sender, EventArgs e)
        {
            txtTimKH.Clear();
            LoadKhoaHocGrid();
        }

        #endregion

        #region Tab 3: Đăng ký & Điểm

        private sealed class CourseCheckItem
        {
            public KhoaHocDTO Course { get; }
            public bool DaDangKy { get; }

            public CourseCheckItem(KhoaHocDTO course, bool daDangKy)
            {
                Course = course;
                DaDangKy = daDangKy;
            }

            public override string ToString()
            {
                var suffix = DaDangKy ? " - Đã đăng ký" : "";
                return $"{Course.MaKH} - {Course.TenKH} ({Course.SoTinChi} Tín chỉ){suffix}";
            }
        }

        private void LoadTab3Data()
        {
            string? currentMaHV = (cboHocVien.SelectedItem as HocVienDTO)?.MaHV;

            _dsHocVien = _hocVienBus.GetAll();
            _dsKhoaHoc = _khoaHocBus.GetAll();

            cboHocVien.SelectedIndexChanged -= CboHocVien_SelectedIndexChanged;
            cboHocVien.DataSource = null;
            cboHocVien.DisplayMember = "HienThi";
            cboHocVien.ValueMember = "MaHV";
            cboHocVien.DataSource = _dsHocVien;

            if (currentMaHV != null)
            {
                int idx = _dsHocVien.FindIndex(h => h.MaHV == currentMaHV);
                if (idx >= 0) cboHocVien.SelectedIndex = idx;
            }
            cboHocVien.SelectedIndexChanged += CboHocVien_SelectedIndexChanged;

            RefreshSelectedStudent();
        }

        private void BtnTaiLaiTab3_Click(object? sender, EventArgs e) => LoadTab3Data();

        private void CboHocVien_SelectedIndexChanged(object? sender, EventArgs e) => RefreshSelectedStudent();

        private void BtnLamMoiDK_Click(object? sender, EventArgs e) => RefreshSelectedStudent();

        private void RefreshSelectedStudent()
        {
            _maKHDangChon.Clear();

            if (cboHocVien.SelectedItem is not HocVienDTO hv)
            {
                lblInfoLop.Text = "Lớp: --";
                lblInfoEmail.Text = "Email: --";
                lblInfoNgaySinh.Text = "Ngày sinh: --";
                dgvDangKy.DataSource = null;
                clbKhoaHoc.Items.Clear();
                UpdateDaChonLabel();
                return;
            }

            lblInfoLop.Text = $"Lớp: {hv.Lop ?? "(Chưa có)"}";
            lblInfoEmail.Text = $"Email: {hv.Email}";
            lblInfoNgaySinh.Text = $"Ngày sinh: {hv.NgaySinh:dd/MM/yyyy}";

            _maKHDaDangKy = _dangKyBus.GetRegisteredCourseIds(hv.MaHV);
            _dsDangKyHienTai = new BindingList<DangKyDTO>(_dangKyBus.GetByHocVien(hv.MaHV));
            dgvDangKy.DataSource = _dsDangKyHienTai;

            RenderOpenCoursesCheckList(txtTimKHDangMo.Text);
            UpdateDaChonLabel();
            UpdateThongKeUI();
        }

        private void TxtTimKHDangMo_TextChanged(object? sender, EventArgs e) => RenderOpenCoursesCheckList(txtTimKHDangMo.Text);

        private void RenderOpenCoursesCheckList(string keyword = "")
        {
            _dangTaiCheckList = true;
            clbKhoaHoc.Items.Clear();

            var kw = keyword.Trim();
            var filtered = string.IsNullOrEmpty(kw)
                ? _dsKhoaHoc
                : _dsKhoaHoc.Where(k =>
                    k.MaKH.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    k.TenKH.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var kh in filtered)
            {
                bool daDK = _maKHDaDangKy.Contains(kh.MaKH);
                int idx = clbKhoaHoc.Items.Add(new CourseCheckItem(kh, daDK));
                if (!daDK && _maKHDangChon.Contains(kh.MaKH))
                {
                    clbKhoaHoc.SetItemChecked(idx, true);
                }
            }
            _dangTaiCheckList = false;
        }

        private void ClbKhoaHoc_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (_dangTaiCheckList) return;
            if (clbKhoaHoc.Items[e.Index] is not CourseCheckItem item) return;

            if (item.DaDangKy)
            {
                e.NewValue = CheckState.Unchecked;
                MessageBox.Show($"Học viên đã đăng ký môn '{item.Course.MaKH} - {item.Course.TenKH}' rồi!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (e.NewValue == CheckState.Checked)
                _maKHDangChon.Add(item.Course.MaKH);
            else
                _maKHDangChon.Remove(item.Course.MaKH);

            UpdateDaChonLabel();
        }

        private void UpdateDaChonLabel()
        {
            int soMon = _maKHDangChon.Count;
            int soTinChi = _dsKhoaHoc.Where(k => _maKHDangChon.Contains(k.MaKH)).Sum(k => k.SoTinChi);
            lblDaChon.Text = $"Đã chọn: {soMon} khóa học ({soTinChi} tín chỉ)";
        }

        private void UpdateThongKeUI()
        {
            var thongKe = _dangKyBus.TinhThongKe(_dsDangKyHienTai.ToList());
            lblTongTinChi.Text = $"Tổng số tín chỉ: {thongKe.TongSoTinChi} / {DangKyBUS.MAX_TIN_CHI}";
            lblGPA.Text = $"Điểm trung bình tích lũy (GPA): {(thongKe.GPA.HasValue ? thongKe.GPA.Value.ToString("0.00") : "--")}";
            lblXepLoai.Text = $"Học lực: {thongKe.XepLoai}";
            lblXepLoai.ForeColor = thongKe.XepLoai switch
            {
                "Xuất sắc" or "Giỏi" => SuccessGreen,
                "Khá" => PrimaryBlue,
                "Trung bình" => WarningAmber,
                "Yếu" => DangerRed,
                _ => TextMuted
            };
            lblStatusCount.Text = $"Tổng số {thongKe.SoMonDaDangKy} môn đã đăng ký";
        }

        private void BtnXacNhanDK_Click(object? sender, EventArgs e)
        {
            if (cboHocVien.SelectedItem is not HocVienDTO hv)
            {
                MessageBox.Show("Vui lòng chọn học viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dangKyBus.DangKyNhieuMon(hv.MaHV, _maKHDangChon.ToList());
                MessageBox.Show("Đăng ký khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshSelectedStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLuuDiem_Click(object? sender, EventArgs e)
        {
            if (cboHocVien.SelectedItem is not HocVienDTO hv) return;

            dgvDangKy.EndEdit();

            try
            {
                _dangKyBus.LuuDiem(hv.MaHV, _dsDangKyHienTai.ToList());
                MessageBox.Show("Lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshSelectedStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi lưu điểm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (cboHocVien.SelectedItem is not HocVienDTO hv)
            {
                MessageBox.Show("Vui lòng chọn học viên cần xuất bảng điểm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvDangKy.EndEdit();

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"BangDiem_{hv.MaHV}_{DateTime.Now:yyyyMMdd}.xlsx",
                Title = "Xuất bảng điểm học viên ra Excel"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var ds = _dsDangKyHienTai.ToList();
                var thongKe = _dangKyBus.TinhThongKe(ds);
                _dangKyBus.XuatBangDiemExcel(hv, ds, thongKe, sfd.FileName);

                MessageBox.Show($"Xuất bảng điểm thành công!\nFile: {sfd.FileName}",
                    "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất Excel:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDangKy_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            dgvDangKy.Refresh();
            UpdateThongKeUI();
        }

        private void DgvDangKy_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
        {
            if (dgvDangKy.Columns[e.ColumnIndex].Name != "DiemTongKet") return;

            var raw = e.Value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                e.Value = null;
                e.ParsingApplied = true;
                return;
            }

            var normalized = raw.Replace(',', '.');
            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal diem))
            {
                e.Value = diem;
                e.ParsingApplied = true;
            }
        }

        private void DgvDangKy_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Điểm tổng kết phải là số hợp lệ từ 0 đến 10 (hoặc để trống).",
                "Sai định dạng điểm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        }

        #endregion
    }
}
