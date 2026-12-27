namespace QLKhoaHoc.GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colCenterStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colDateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colMoneyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colDiemStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colGhiChuStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatusMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabHocVien = new System.Windows.Forms.TabPage();
            this.dgvHocVien = new System.Windows.Forms.DataGridView();
            this.colHvMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHvTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHvLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHvEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHvNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSearchHV = new System.Windows.Forms.Panel();
            this.btnResetTimHV = new System.Windows.Forms.Button();
            this.txtTimHV = new System.Windows.Forms.TextBox();
            this.lblTimHV = new System.Windows.Forms.Label();
            this.grpHocVien = new System.Windows.Forms.GroupBox();
            this.btnLamMoiHV = new System.Windows.Forms.Button();
            this.btnXoaHV = new System.Windows.Forms.Button();
            this.btnSuaHV = new System.Windows.Forms.Button();
            this.btnThemHV = new System.Windows.Forms.Button();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtLop = new System.Windows.Forms.TextBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtMaHV = new System.Windows.Forms.TextBox();
            this.lblMaHV = new System.Windows.Forms.Label();

            this.tabKhoaHoc = new System.Windows.Forms.TabPage();
            this.dgvKhoaHoc = new System.Windows.Forms.DataGridView();
            this.colKhMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhTinChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhHocPhi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSearchKH = new System.Windows.Forms.Panel();
            this.btnResetTimKH = new System.Windows.Forms.Button();
            this.txtTimKH = new System.Windows.Forms.TextBox();
            this.lblTimKH = new System.Windows.Forms.Label();
            this.grpKhoaHoc = new System.Windows.Forms.GroupBox();
            this.btnLamMoiKH = new System.Windows.Forms.Button();
            this.btnXoaKH = new System.Windows.Forms.Button();
            this.btnSuaKH = new System.Windows.Forms.Button();
            this.btnThemKH = new System.Windows.Forms.Button();
            this.nudHocPhi = new System.Windows.Forms.NumericUpDown();
            this.lblHocPhi = new System.Windows.Forms.Label();
            this.nudSoTinChi = new System.Windows.Forms.NumericUpDown();
            this.lblSoTinChi = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.lblMaKH = new System.Windows.Forms.Label();

            this.tabDangKy = new System.Windows.Forms.TabPage();
            this.splitDangKy = new System.Windows.Forms.SplitContainer();
            this.grpKhoaHocMo = new System.Windows.Forms.GroupBox();
            this.clbKhoaHoc = new System.Windows.Forms.CheckedListBox();
            this.lblDaChon = new System.Windows.Forms.Label();
            this.txtTimKHDangMo = new System.Windows.Forms.TextBox();
            this.grpDaDangKy = new System.Windows.Forms.GroupBox();
            this.dgvDangKy = new System.Windows.Forms.DataGridView();
            this.colDkMaKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkTenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkTinChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDkGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpChonHV = new System.Windows.Forms.GroupBox();
            this.lblInfoNgaySinh = new System.Windows.Forms.Label();
            this.lblInfoEmail = new System.Windows.Forms.Label();
            this.lblInfoLop = new System.Windows.Forms.Label();
            this.btnTaiLaiTab3 = new System.Windows.Forms.Button();
            this.cboHocVien = new System.Windows.Forms.ComboBox();
            this.lblChonHV = new System.Windows.Forms.Label();
            this.grpThongKe = new System.Windows.Forms.GroupBox();
            this.btnLamMoiDK = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.btnXacNhanDK = new System.Windows.Forms.Button();
            this.lblXepLoai = new System.Windows.Forms.Label();
            this.lblGPA = new System.Windows.Forms.Label();
            this.lblTongTinChi = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabHocVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocVien)).BeginInit();
            this.pnlSearchHV.SuspendLayout();
            this.grpHocVien.SuspendLayout();
            this.tabKhoaHoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoaHoc)).BeginInit();
            this.pnlSearchKH.SuspendLayout();
            this.grpKhoaHoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHocPhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTinChi)).BeginInit();
            this.tabDangKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDangKy)).BeginInit();
            this.splitDangKy.Panel1.SuspendLayout();
            this.splitDangKy.Panel2.SuspendLayout();
            this.splitDangKy.SuspendLayout();
            this.grpKhoaHocMo.SuspendLayout();
            this.grpDaDangKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).BeginInit();
            this.grpChonHV.SuspendLayout();
            this.grpThongKe.SuspendLayout();
            this.SuspendLayout();

            // Shared DataGridView styles
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            dgvHeaderStyle.Padding = new System.Windows.Forms.Padding(4);

            dgvDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);

            dgvAltStyle.BackColor = System.Drawing.Color.FromArgb(250, 251, 253);

            colCenterStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            colDateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colDateStyle.Format = "dd/MM/yyyy";

            colMoneyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colMoneyStyle.Format = "N0";

            colDiemStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colDiemStyle.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            colDiemStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            colDiemStyle.Format = "0.##";
            colDiemStyle.NullValue = "";

            colGhiChuStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 56);
            this.pnlHeader.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(392, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ ĐĂNG KÝ KHÓA HỌC";

            //
            // lblSubtitle
            //
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(780, 19);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(382, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Mô hình 3-Layer  |  EF Core Code First  |  Học kỳ 1 (2026-2027)";

            //
            // statusStrip1
            //
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatusMode,
                this.lblStatusDb,
                this.lblStatusCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 677);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1184, 24);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 1;

            this.lblStatusMode.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusMode.Name = "lblStatusMode";
            this.lblStatusMode.Text = "Mô hình 3 Layer";

            this.lblStatusDb.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblStatusDb.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblStatusDb.Name = "lblStatusDb";
            this.lblStatusDb.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatusDb.Text = "Connected: QLKhoaHoc_DB";

            this.lblStatusCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblStatusCount.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblStatusCount.Name = "lblStatusCount";
            this.lblStatusCount.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatusCount.Text = "Tổng số 0 môn đã đăng ký";

            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabHocVien);
            this.tabMain.Controls.Add(this.tabKhoaHoc);
            this.tabMain.Controls.Add(this.tabDangKy);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.Location = new System.Drawing.Point(0, 56);
            this.tabMain.Name = "tabMain";
            this.tabMain.Padding = new System.Drawing.Point(16, 8);
            this.tabMain.SelectedIndex = 2;
            this.tabMain.Size = new System.Drawing.Size(1184, 621);
            this.tabMain.TabIndex = 2;

            // =========================================================
            // TAB 1: QUẢN LÝ HỌC VIÊN
            // =========================================================
            this.tabHocVien.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.tabHocVien.Controls.Add(this.dgvHocVien);
            this.tabHocVien.Controls.Add(this.pnlSearchHV);
            this.tabHocVien.Controls.Add(this.grpHocVien);
            this.tabHocVien.Location = new System.Drawing.Point(4, 34);
            this.tabHocVien.Name = "tabHocVien";
            this.tabHocVien.Padding = new System.Windows.Forms.Padding(12);
            this.tabHocVien.Size = new System.Drawing.Size(1176, 583);
            this.tabHocVien.TabIndex = 0;
            this.tabHocVien.Text = "Quản lý Học viên";

            // grpHocVien
            this.grpHocVien.BackColor = System.Drawing.Color.White;
            this.grpHocVien.Controls.Add(this.btnLamMoiHV);
            this.grpHocVien.Controls.Add(this.btnXoaHV);
            this.grpHocVien.Controls.Add(this.btnSuaHV);
            this.grpHocVien.Controls.Add(this.btnThemHV);
            this.grpHocVien.Controls.Add(this.dtpNgaySinh);
            this.grpHocVien.Controls.Add(this.lblNgaySinh);
            this.grpHocVien.Controls.Add(this.txtEmail);
            this.grpHocVien.Controls.Add(this.lblEmail);
            this.grpHocVien.Controls.Add(this.txtLop);
            this.grpHocVien.Controls.Add(this.lblLop);
            this.grpHocVien.Controls.Add(this.txtHoTen);
            this.grpHocVien.Controls.Add(this.lblHoTen);
            this.grpHocVien.Controls.Add(this.txtMaHV);
            this.grpHocVien.Controls.Add(this.lblMaHV);
            this.grpHocVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpHocVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpHocVien.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpHocVien.Location = new System.Drawing.Point(12, 12);
            this.grpHocVien.Name = "grpHocVien";
            this.grpHocVien.Size = new System.Drawing.Size(1152, 150);
            this.grpHocVien.TabIndex = 0;
            this.grpHocVien.TabStop = false;
            this.grpHocVien.Text = "THÔNG TIN HỌC VIÊN";

            this.lblMaHV.AutoSize = true;
            this.lblMaHV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaHV.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblMaHV.Location = new System.Drawing.Point(18, 32);
            this.lblMaHV.Name = "lblMaHV";
            this.lblMaHV.Text = "Mã HV:";

            this.txtMaHV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaHV.Location = new System.Drawing.Point(95, 29);
            this.txtMaHV.Name = "txtMaHV";
            this.txtMaHV.PlaceholderText = "VD: HV006";
            this.txtMaHV.Size = new System.Drawing.Size(210, 24);
            this.txtMaHV.TabIndex = 0;

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHoTen.Location = new System.Drawing.Point(340, 32);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Text = "Họ và tên:";

            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHoTen.Location = new System.Drawing.Point(425, 29);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.PlaceholderText = "Nhập họ và tên...";
            this.txtHoTen.Size = new System.Drawing.Size(310, 24);
            this.txtHoTen.TabIndex = 1;

            this.lblLop.AutoSize = true;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLop.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblLop.Location = new System.Drawing.Point(775, 32);
            this.lblLop.Name = "lblLop";
            this.lblLop.Text = "Lớp:";

            this.txtLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLop.Location = new System.Drawing.Point(860, 29);
            this.txtLop.Name = "txtLop";
            this.txtLop.PlaceholderText = "VD: CNTT-K22B";
            this.txtLop.Size = new System.Drawing.Size(260, 24);
            this.txtLop.TabIndex = 2;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblEmail.Location = new System.Drawing.Point(18, 69);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email:";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(95, 66);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "VD: ten@student.edu.vn";
            this.txtEmail.Size = new System.Drawing.Size(640, 24);
            this.txtEmail.TabIndex = 3;

            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblNgaySinh.Location = new System.Drawing.Point(775, 69);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Text = "Ngày sinh:";

            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(860, 66);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(260, 24);
            this.dtpNgaySinh.TabIndex = 4;
            this.dtpNgaySinh.Value = new System.DateTime(2004, 1, 1, 0, 0, 0, 0);

            this.btnThemHV.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThemHV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemHV.FlatAppearance.BorderSize = 0;
            this.btnThemHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemHV.ForeColor = System.Drawing.Color.White;
            this.btnThemHV.Location = new System.Drawing.Point(18, 104);
            this.btnThemHV.Name = "btnThemHV";
            this.btnThemHV.Size = new System.Drawing.Size(110, 34);
            this.btnThemHV.TabIndex = 5;
            this.btnThemHV.Text = "Thêm mới";
            this.btnThemHV.UseVisualStyleBackColor = false;
            this.btnThemHV.Click += new System.EventHandler(this.BtnThemHV_Click);

            this.btnSuaHV.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSuaHV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaHV.FlatAppearance.BorderSize = 0;
            this.btnSuaHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaHV.ForeColor = System.Drawing.Color.White;
            this.btnSuaHV.Location = new System.Drawing.Point(138, 104);
            this.btnSuaHV.Name = "btnSuaHV";
            this.btnSuaHV.Size = new System.Drawing.Size(110, 34);
            this.btnSuaHV.TabIndex = 6;
            this.btnSuaHV.Text = "Cập nhật";
            this.btnSuaHV.UseVisualStyleBackColor = false;
            this.btnSuaHV.Click += new System.EventHandler(this.BtnSuaHV_Click);

            this.btnXoaHV.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaHV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaHV.FlatAppearance.BorderSize = 0;
            this.btnXoaHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaHV.ForeColor = System.Drawing.Color.White;
            this.btnXoaHV.Location = new System.Drawing.Point(258, 104);
            this.btnXoaHV.Name = "btnXoaHV";
            this.btnXoaHV.Size = new System.Drawing.Size(92, 34);
            this.btnXoaHV.TabIndex = 7;
            this.btnXoaHV.Text = "Xóa";
            this.btnXoaHV.UseVisualStyleBackColor = false;
            this.btnXoaHV.Click += new System.EventHandler(this.BtnXoaHV_Click);

            this.btnLamMoiHV.BackColor = System.Drawing.Color.White;
            this.btnLamMoiHV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiHV.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiHV.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiHV.Location = new System.Drawing.Point(360, 104);
            this.btnLamMoiHV.Name = "btnLamMoiHV";
            this.btnLamMoiHV.Size = new System.Drawing.Size(102, 34);
            this.btnLamMoiHV.TabIndex = 8;
            this.btnLamMoiHV.Text = "Làm mới";
            this.btnLamMoiHV.UseVisualStyleBackColor = false;
            this.btnLamMoiHV.Click += new System.EventHandler(this.BtnLamMoiHV_Click);

            // pnlSearchHV
            this.pnlSearchHV.Controls.Add(this.btnResetTimHV);
            this.pnlSearchHV.Controls.Add(this.txtTimHV);
            this.pnlSearchHV.Controls.Add(this.lblTimHV);
            this.pnlSearchHV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchHV.Location = new System.Drawing.Point(12, 162);
            this.pnlSearchHV.Name = "pnlSearchHV";
            this.pnlSearchHV.Size = new System.Drawing.Size(1152, 48);
            this.pnlSearchHV.TabIndex = 1;

            this.lblTimHV.AutoSize = true;
            this.lblTimHV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTimHV.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTimHV.Location = new System.Drawing.Point(4, 15);
            this.lblTimHV.Name = "lblTimHV";
            this.lblTimHV.Text = "Tìm kiếm:";

            this.txtTimHV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimHV.Location = new System.Drawing.Point(80, 11);
            this.txtTimHV.Name = "txtTimHV";
            this.txtTimHV.PlaceholderText = "Tìm theo mã, họ tên, lớp hoặc email...";
            this.txtTimHV.Size = new System.Drawing.Size(370, 24);
            this.txtTimHV.TabIndex = 0;
            this.txtTimHV.TextChanged += new System.EventHandler(this.TxtTimHV_TextChanged);

            this.btnResetTimHV.BackColor = System.Drawing.Color.White;
            this.btnResetTimHV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetTimHV.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnResetTimHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetTimHV.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetTimHV.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnResetTimHV.Location = new System.Drawing.Point(460, 8);
            this.btnResetTimHV.Name = "btnResetTimHV";
            this.btnResetTimHV.Size = new System.Drawing.Size(102, 30);
            this.btnResetTimHV.TabIndex = 1;
            this.btnResetTimHV.Text = "Hiện tất cả";
            this.btnResetTimHV.UseVisualStyleBackColor = false;
            this.btnResetTimHV.Click += new System.EventHandler(this.BtnResetTimHV_Click);

            // dgvHocVien
            this.dgvHocVien.AllowUserToAddRows = false;
            this.dgvHocVien.AllowUserToDeleteRows = false;
            this.dgvHocVien.AllowUserToResizeRows = false;
            this.dgvHocVien.AlternatingRowsDefaultCellStyle = dgvAltStyle;
            this.dgvHocVien.AutoGenerateColumns = false;
            this.dgvHocVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvHocVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHocVien.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvHocVien.ColumnHeadersHeight = 36;
            this.dgvHocVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHvMa,
                this.colHvTen,
                this.colHvLop,
                this.colHvEmail,
                this.colHvNgaySinh});
            this.dgvHocVien.DefaultCellStyle = dgvDefaultStyle;
            this.dgvHocVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHocVien.EnableHeadersVisualStyles = false;
            this.dgvHocVien.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvHocVien.Location = new System.Drawing.Point(12, 210);
            this.dgvHocVien.MultiSelect = false;
            this.dgvHocVien.Name = "dgvHocVien";
            this.dgvHocVien.ReadOnly = true;
            this.dgvHocVien.RowHeadersVisible = false;
            this.dgvHocVien.RowTemplate.Height = 32;
            this.dgvHocVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHocVien.Size = new System.Drawing.Size(1152, 361);
            this.dgvHocVien.TabIndex = 2;
            this.dgvHocVien.SelectionChanged += new System.EventHandler(this.DgvHocVien_SelectionChanged);

            this.colHvMa.DataPropertyName = "MaHV";
            this.colHvMa.HeaderText = "Mã HV";
            this.colHvMa.Name = "colHvMa";
            this.colHvMa.ReadOnly = true;
            this.colHvMa.Width = 110;

            this.colHvTen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colHvTen.DataPropertyName = "HoTen";
            this.colHvTen.HeaderText = "Họ và Tên";
            this.colHvTen.Name = "colHvTen";
            this.colHvTen.ReadOnly = true;

            this.colHvLop.DataPropertyName = "Lop";
            this.colHvLop.HeaderText = "Lớp";
            this.colHvLop.Name = "colHvLop";
            this.colHvLop.ReadOnly = true;
            this.colHvLop.Width = 140;

            this.colHvEmail.DataPropertyName = "Email";
            this.colHvEmail.HeaderText = "Email";
            this.colHvEmail.Name = "colHvEmail";
            this.colHvEmail.ReadOnly = true;
            this.colHvEmail.Width = 250;

            this.colHvNgaySinh.DataPropertyName = "NgaySinh";
            this.colHvNgaySinh.DefaultCellStyle = colDateStyle;
            this.colHvNgaySinh.HeaderText = "Ngày Sinh";
            this.colHvNgaySinh.Name = "colHvNgaySinh";
            this.colHvNgaySinh.ReadOnly = true;
            this.colHvNgaySinh.Width = 120;

            // =========================================================
            // TAB 2: QUẢN LÝ KHÓA HỌC
            // =========================================================
            this.tabKhoaHoc.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.tabKhoaHoc.Controls.Add(this.dgvKhoaHoc);
            this.tabKhoaHoc.Controls.Add(this.pnlSearchKH);
            this.tabKhoaHoc.Controls.Add(this.grpKhoaHoc);
            this.tabKhoaHoc.Location = new System.Drawing.Point(4, 34);
            this.tabKhoaHoc.Name = "tabKhoaHoc";
            this.tabKhoaHoc.Padding = new System.Windows.Forms.Padding(12);
            this.tabKhoaHoc.Size = new System.Drawing.Size(1176, 583);
            this.tabKhoaHoc.TabIndex = 1;
            this.tabKhoaHoc.Text = "Quản lý Khóa học";

            // grpKhoaHoc
            this.grpKhoaHoc.BackColor = System.Drawing.Color.White;
            this.grpKhoaHoc.Controls.Add(this.btnLamMoiKH);
            this.grpKhoaHoc.Controls.Add(this.btnXoaKH);
            this.grpKhoaHoc.Controls.Add(this.btnSuaKH);
            this.grpKhoaHoc.Controls.Add(this.btnThemKH);
            this.grpKhoaHoc.Controls.Add(this.nudHocPhi);
            this.grpKhoaHoc.Controls.Add(this.lblHocPhi);
            this.grpKhoaHoc.Controls.Add(this.nudSoTinChi);
            this.grpKhoaHoc.Controls.Add(this.lblSoTinChi);
            this.grpKhoaHoc.Controls.Add(this.txtTenKH);
            this.grpKhoaHoc.Controls.Add(this.lblTenKH);
            this.grpKhoaHoc.Controls.Add(this.txtMaKH);
            this.grpKhoaHoc.Controls.Add(this.lblMaKH);
            this.grpKhoaHoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpKhoaHoc.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpKhoaHoc.Location = new System.Drawing.Point(12, 12);
            this.grpKhoaHoc.Name = "grpKhoaHoc";
            this.grpKhoaHoc.Size = new System.Drawing.Size(1152, 150);
            this.grpKhoaHoc.TabIndex = 0;
            this.grpKhoaHoc.TabStop = false;
            this.grpKhoaHoc.Text = "THÔNG TIN KHÓA HỌC";

            this.lblMaKH.AutoSize = true;
            this.lblMaKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaKH.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblMaKH.Location = new System.Drawing.Point(18, 32);
            this.lblMaKH.Name = "lblMaKH";
            this.lblMaKH.Text = "Mã khóa học:";

            this.txtMaKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaKH.Location = new System.Drawing.Point(130, 29);
            this.txtMaKH.Name = "txtMaKH";
            this.txtMaKH.PlaceholderText = "VD: KH007";
            this.txtMaKH.Size = new System.Drawing.Size(260, 24);
            this.txtMaKH.TabIndex = 0;

            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenKH.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTenKH.Location = new System.Drawing.Point(430, 32);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Text = "Tên khóa học:";

            this.txtTenKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenKH.Location = new System.Drawing.Point(545, 29);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.PlaceholderText = "Nhập tên khóa học...";
            this.txtTenKH.Size = new System.Drawing.Size(575, 24);
            this.txtTenKH.TabIndex = 1;

            this.lblSoTinChi.AutoSize = true;
            this.lblSoTinChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoTinChi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSoTinChi.Location = new System.Drawing.Point(18, 69);
            this.lblSoTinChi.Name = "lblSoTinChi";
            this.lblSoTinChi.Text = "Số tín chỉ (1-10):";

            this.nudSoTinChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudSoTinChi.Location = new System.Drawing.Point(130, 66);
            this.nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoTinChi.Name = "nudSoTinChi";
            this.nudSoTinChi.Size = new System.Drawing.Size(260, 24);
            this.nudSoTinChi.TabIndex = 2;
            this.nudSoTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });

            this.lblHocPhi.AutoSize = true;
            this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHocPhi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHocPhi.Location = new System.Drawing.Point(430, 69);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Text = "Học phí (VNĐ):";

            this.nudHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudHocPhi.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudHocPhi.Location = new System.Drawing.Point(545, 66);
            this.nudHocPhi.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudHocPhi.Name = "nudHocPhi";
            this.nudHocPhi.Size = new System.Drawing.Size(260, 24);
            this.nudHocPhi.TabIndex = 3;
            this.nudHocPhi.ThousandsSeparator = true;
            this.nudHocPhi.Value = new decimal(new int[] { 1800000, 0, 0, 0 });

            this.btnThemKH.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThemKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemKH.FlatAppearance.BorderSize = 0;
            this.btnThemKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemKH.ForeColor = System.Drawing.Color.White;
            this.btnThemKH.Location = new System.Drawing.Point(18, 104);
            this.btnThemKH.Name = "btnThemKH";
            this.btnThemKH.Size = new System.Drawing.Size(110, 34);
            this.btnThemKH.TabIndex = 4;
            this.btnThemKH.Text = "Thêm mới";
            this.btnThemKH.UseVisualStyleBackColor = false;
            this.btnThemKH.Click += new System.EventHandler(this.BtnThemKH_Click);

            this.btnSuaKH.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSuaKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaKH.FlatAppearance.BorderSize = 0;
            this.btnSuaKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaKH.ForeColor = System.Drawing.Color.White;
            this.btnSuaKH.Location = new System.Drawing.Point(138, 104);
            this.btnSuaKH.Name = "btnSuaKH";
            this.btnSuaKH.Size = new System.Drawing.Size(110, 34);
            this.btnSuaKH.TabIndex = 5;
            this.btnSuaKH.Text = "Cập nhật";
            this.btnSuaKH.UseVisualStyleBackColor = false;
            this.btnSuaKH.Click += new System.EventHandler(this.BtnSuaKH_Click);

            this.btnXoaKH.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaKH.FlatAppearance.BorderSize = 0;
            this.btnXoaKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaKH.ForeColor = System.Drawing.Color.White;
            this.btnXoaKH.Location = new System.Drawing.Point(258, 104);
            this.btnXoaKH.Name = "btnXoaKH";
            this.btnXoaKH.Size = new System.Drawing.Size(92, 34);
            this.btnXoaKH.TabIndex = 6;
            this.btnXoaKH.Text = "Xóa";
            this.btnXoaKH.UseVisualStyleBackColor = false;
            this.btnXoaKH.Click += new System.EventHandler(this.BtnXoaKH_Click);

            this.btnLamMoiKH.BackColor = System.Drawing.Color.White;
            this.btnLamMoiKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiKH.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiKH.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiKH.Location = new System.Drawing.Point(360, 104);
            this.btnLamMoiKH.Name = "btnLamMoiKH";
            this.btnLamMoiKH.Size = new System.Drawing.Size(102, 34);
            this.btnLamMoiKH.TabIndex = 7;
            this.btnLamMoiKH.Text = "Làm mới";
            this.btnLamMoiKH.UseVisualStyleBackColor = false;
            this.btnLamMoiKH.Click += new System.EventHandler(this.BtnLamMoiKH_Click);

            // pnlSearchKH
            this.pnlSearchKH.Controls.Add(this.btnResetTimKH);
            this.pnlSearchKH.Controls.Add(this.txtTimKH);
            this.pnlSearchKH.Controls.Add(this.lblTimKH);
            this.pnlSearchKH.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchKH.Location = new System.Drawing.Point(12, 162);
            this.pnlSearchKH.Name = "pnlSearchKH";
            this.pnlSearchKH.Size = new System.Drawing.Size(1152, 48);
            this.pnlSearchKH.TabIndex = 1;

            this.lblTimKH.AutoSize = true;
            this.lblTimKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTimKH.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTimKH.Location = new System.Drawing.Point(4, 15);
            this.lblTimKH.Name = "lblTimKH";
            this.lblTimKH.Text = "Tìm kiếm:";

            this.txtTimKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKH.Location = new System.Drawing.Point(80, 11);
            this.txtTimKH.Name = "txtTimKH";
            this.txtTimKH.PlaceholderText = "Tìm theo mã hoặc tên khóa học...";
            this.txtTimKH.Size = new System.Drawing.Size(370, 24);
            this.txtTimKH.TabIndex = 0;
            this.txtTimKH.TextChanged += new System.EventHandler(this.TxtTimKH_TextChanged);

            this.btnResetTimKH.BackColor = System.Drawing.Color.White;
            this.btnResetTimKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetTimKH.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnResetTimKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetTimKH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetTimKH.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnResetTimKH.Location = new System.Drawing.Point(460, 8);
            this.btnResetTimKH.Name = "btnResetTimKH";
            this.btnResetTimKH.Size = new System.Drawing.Size(102, 30);
            this.btnResetTimKH.TabIndex = 1;
            this.btnResetTimKH.Text = "Hiện tất cả";
            this.btnResetTimKH.UseVisualStyleBackColor = false;
            this.btnResetTimKH.Click += new System.EventHandler(this.BtnResetTimKH_Click);

            // dgvKhoaHoc
            this.dgvKhoaHoc.AllowUserToAddRows = false;
            this.dgvKhoaHoc.AllowUserToDeleteRows = false;
            this.dgvKhoaHoc.AllowUserToResizeRows = false;
            this.dgvKhoaHoc.AlternatingRowsDefaultCellStyle = dgvAltStyle;
            this.dgvKhoaHoc.AutoGenerateColumns = false;
            this.dgvKhoaHoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhoaHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvKhoaHoc.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvKhoaHoc.ColumnHeadersHeight = 36;
            this.dgvKhoaHoc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colKhMa,
                this.colKhTen,
                this.colKhTinChi,
                this.colKhHocPhi});
            this.dgvKhoaHoc.DefaultCellStyle = dgvDefaultStyle;
            this.dgvKhoaHoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhoaHoc.EnableHeadersVisualStyles = false;
            this.dgvKhoaHoc.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvKhoaHoc.Location = new System.Drawing.Point(12, 210);
            this.dgvKhoaHoc.MultiSelect = false;
            this.dgvKhoaHoc.Name = "dgvKhoaHoc";
            this.dgvKhoaHoc.ReadOnly = true;
            this.dgvKhoaHoc.RowHeadersVisible = false;
            this.dgvKhoaHoc.RowTemplate.Height = 32;
            this.dgvKhoaHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhoaHoc.Size = new System.Drawing.Size(1152, 361);
            this.dgvKhoaHoc.TabIndex = 2;
            this.dgvKhoaHoc.SelectionChanged += new System.EventHandler(this.DgvKhoaHoc_SelectionChanged);

            this.colKhMa.DataPropertyName = "MaKH";
            this.colKhMa.HeaderText = "Mã KH";
            this.colKhMa.Name = "colKhMa";
            this.colKhMa.ReadOnly = true;
            this.colKhMa.Width = 120;

            this.colKhTen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKhTen.DataPropertyName = "TenKH";
            this.colKhTen.HeaderText = "Tên Khóa Học";
            this.colKhTen.Name = "colKhTen";
            this.colKhTen.ReadOnly = true;

            this.colKhTinChi.DataPropertyName = "SoTinChi";
            this.colKhTinChi.DefaultCellStyle = colCenterStyle;
            this.colKhTinChi.HeaderText = "Số Tín Chỉ";
            this.colKhTinChi.Name = "colKhTinChi";
            this.colKhTinChi.ReadOnly = true;
            this.colKhTinChi.Width = 120;

            this.colKhHocPhi.DataPropertyName = "HocPhi";
            this.colKhHocPhi.DefaultCellStyle = colMoneyStyle;
            this.colKhHocPhi.HeaderText = "Học Phí (VNĐ)";
            this.colKhHocPhi.Name = "colKhHocPhi";
            this.colKhHocPhi.ReadOnly = true;
            this.colKhHocPhi.Width = 160;

            // =========================================================
            // TAB 3: ĐĂNG KÝ & ĐIỂM
            // =========================================================
            this.tabDangKy.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.tabDangKy.Controls.Add(this.splitDangKy);
            this.tabDangKy.Controls.Add(this.grpThongKe);
            this.tabDangKy.Controls.Add(this.grpChonHV);
            this.tabDangKy.Location = new System.Drawing.Point(4, 34);
            this.tabDangKy.Name = "tabDangKy";
            this.tabDangKy.Padding = new System.Windows.Forms.Padding(12);
            this.tabDangKy.Size = new System.Drawing.Size(1176, 583);
            this.tabDangKy.TabIndex = 2;
            this.tabDangKy.Text = "Đăng ký & Điểm";

            // grpChonHV (Top)
            this.grpChonHV.BackColor = System.Drawing.Color.White;
            this.grpChonHV.Controls.Add(this.lblInfoNgaySinh);
            this.grpChonHV.Controls.Add(this.lblInfoEmail);
            this.grpChonHV.Controls.Add(this.lblInfoLop);
            this.grpChonHV.Controls.Add(this.btnTaiLaiTab3);
            this.grpChonHV.Controls.Add(this.cboHocVien);
            this.grpChonHV.Controls.Add(this.lblChonHV);
            this.grpChonHV.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpChonHV.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpChonHV.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpChonHV.Location = new System.Drawing.Point(12, 12);
            this.grpChonHV.Name = "grpChonHV";
            this.grpChonHV.Size = new System.Drawing.Size(1152, 96);
            this.grpChonHV.TabIndex = 0;
            this.grpChonHV.TabStop = false;
            this.grpChonHV.Text = "LỰA CHỌN HỌC VIÊN";

            this.lblChonHV.AutoSize = true;
            this.lblChonHV.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChonHV.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblChonHV.Location = new System.Drawing.Point(18, 30);
            this.lblChonHV.Name = "lblChonHV";
            this.lblChonHV.Text = "Chọn học viên:";

            this.cboHocVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboHocVien.FormattingEnabled = true;
            this.cboHocVien.Location = new System.Drawing.Point(128, 26);
            this.cboHocVien.Name = "cboHocVien";
            this.cboHocVien.Size = new System.Drawing.Size(340, 24);
            this.cboHocVien.TabIndex = 0;
            this.cboHocVien.SelectedIndexChanged += new System.EventHandler(this.CboHocVien_SelectedIndexChanged);

            this.btnTaiLaiTab3.BackColor = System.Drawing.Color.White;
            this.btnTaiLaiTab3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiLaiTab3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTaiLaiTab3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiLaiTab3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTaiLaiTab3.Location = new System.Drawing.Point(478, 24);
            this.btnTaiLaiTab3.Name = "btnTaiLaiTab3";
            this.btnTaiLaiTab3.Size = new System.Drawing.Size(92, 29);
            this.btnTaiLaiTab3.TabIndex = 1;
            this.btnTaiLaiTab3.Text = "↻ Tải lại";
            this.btnTaiLaiTab3.UseVisualStyleBackColor = false;
            this.btnTaiLaiTab3.Click += new System.EventHandler(this.BtnTaiLaiTab3_Click);

            this.lblInfoLop.AutoSize = true;
            this.lblInfoLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoLop.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoLop.Location = new System.Drawing.Point(18, 64);
            this.lblInfoLop.Name = "lblInfoLop";
            this.lblInfoLop.Text = "Lớp: --";

            this.lblInfoEmail.AutoSize = true;
            this.lblInfoEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoEmail.Location = new System.Drawing.Point(220, 64);
            this.lblInfoEmail.Name = "lblInfoEmail";
            this.lblInfoEmail.Text = "Email: --";

            this.lblInfoNgaySinh.AutoSize = true;
            this.lblInfoNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoNgaySinh.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoNgaySinh.Location = new System.Drawing.Point(520, 64);
            this.lblInfoNgaySinh.Name = "lblInfoNgaySinh";
            this.lblInfoNgaySinh.Text = "Ngày sinh: --";

            // grpThongKe (Bottom)
            this.grpThongKe.BackColor = System.Drawing.Color.White;
            this.grpThongKe.Controls.Add(this.btnLamMoiDK);
            this.grpThongKe.Controls.Add(this.btnXuatExcel);
            this.grpThongKe.Controls.Add(this.btnLuuDiem);
            this.grpThongKe.Controls.Add(this.btnXacNhanDK);
            this.grpThongKe.Controls.Add(this.lblXepLoai);
            this.grpThongKe.Controls.Add(this.lblGPA);
            this.grpThongKe.Controls.Add(this.lblTongTinChi);
            this.grpThongKe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpThongKe.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpThongKe.Location = new System.Drawing.Point(12, 479);
            this.grpThongKe.Name = "grpThongKe";
            this.grpThongKe.Size = new System.Drawing.Size(1152, 92);
            this.grpThongKe.TabIndex = 2;
            this.grpThongKe.TabStop = false;
            this.grpThongKe.Text = "THỐNG KÊ & THAO TÁC";

            this.lblTongTinChi.AutoSize = true;
            this.lblTongTinChi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongTinChi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTongTinChi.Location = new System.Drawing.Point(18, 28);
            this.lblTongTinChi.Name = "lblTongTinChi";
            this.lblTongTinChi.Text = "Tổng số tín chỉ: 0 / 20";

            this.lblGPA.AutoSize = true;
            this.lblGPA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGPA.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblGPA.Location = new System.Drawing.Point(18, 56);
            this.lblGPA.Name = "lblGPA";
            this.lblGPA.Text = "Điểm trung bình tích lũy (GPA): --";

            this.lblXepLoai.AutoSize = true;
            this.lblXepLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblXepLoai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblXepLoai.Location = new System.Drawing.Point(310, 56);
            this.lblXepLoai.Name = "lblXepLoai";
            this.lblXepLoai.Text = "Học lực: Chưa có điểm";

            this.btnXacNhanDK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXacNhanDK.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.btnXacNhanDK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhanDK.FlatAppearance.BorderSize = 0;
            this.btnXacNhanDK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhanDK.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanDK.Location = new System.Drawing.Point(565, 36);
            this.btnXacNhanDK.Name = "btnXacNhanDK";
            this.btnXacNhanDK.Size = new System.Drawing.Size(165, 36);
            this.btnXacNhanDK.TabIndex = 0;
            this.btnXacNhanDK.Text = "✓ Xác nhận đăng ký";
            this.btnXacNhanDK.UseVisualStyleBackColor = false;
            this.btnXacNhanDK.Click += new System.EventHandler(this.BtnXacNhanDK_Click);

            this.btnLuuDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuDiem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLuuDiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuDiem.FlatAppearance.BorderSize = 0;
            this.btnLuuDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuDiem.ForeColor = System.Drawing.Color.White;
            this.btnLuuDiem.Location = new System.Drawing.Point(740, 36);
            this.btnLuuDiem.Name = "btnLuuDiem";
            this.btnLuuDiem.Size = new System.Drawing.Size(110, 36);
            this.btnLuuDiem.TabIndex = 1;
            this.btnLuuDiem.Text = "Lưu điểm";
            this.btnLuuDiem.UseVisualStyleBackColor = false;
            this.btnLuuDiem.Click += new System.EventHandler(this.BtnLuuDiem_Click);

            this.btnXuatExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcel.BackColor = System.Drawing.Color.White;
            this.btnXuatExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnXuatExcel.Location = new System.Drawing.Point(860, 36);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(175, 36);
            this.btnXuatExcel.TabIndex = 2;
            this.btnXuatExcel.Text = "Xuất bảng điểm (Excel)";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.BtnXuatExcel_Click);

            this.btnLamMoiDK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoiDK.BackColor = System.Drawing.Color.White;
            this.btnLamMoiDK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiDK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiDK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiDK.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiDK.Location = new System.Drawing.Point(1045, 36);
            this.btnLamMoiDK.Name = "btnLamMoiDK";
            this.btnLamMoiDK.Size = new System.Drawing.Size(92, 36);
            this.btnLamMoiDK.TabIndex = 3;
            this.btnLamMoiDK.Text = "Làm mới";
            this.btnLamMoiDK.UseVisualStyleBackColor = false;
            this.btnLamMoiDK.Click += new System.EventHandler(this.BtnLamMoiDK_Click);

            // splitDangKy (Middle)
            this.splitDangKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDangKy.Location = new System.Drawing.Point(12, 108);
            this.splitDangKy.Name = "splitDangKy";
            this.splitDangKy.Panel1.Controls.Add(this.grpKhoaHocMo);
            this.splitDangKy.Panel1.Padding = new System.Windows.Forms.Padding(0, 8, 4, 8);
            this.splitDangKy.Panel2.Controls.Add(this.grpDaDangKy);
            this.splitDangKy.Panel2.Padding = new System.Windows.Forms.Padding(4, 8, 0, 8);
            this.splitDangKy.Size = new System.Drawing.Size(1152, 371);
            this.splitDangKy.SplitterDistance = 430;
            this.splitDangKy.SplitterWidth = 6;
            this.splitDangKy.TabIndex = 1;

            // grpKhoaHocMo (Left)
            this.grpKhoaHocMo.BackColor = System.Drawing.Color.White;
            this.grpKhoaHocMo.Controls.Add(this.clbKhoaHoc);
            this.grpKhoaHocMo.Controls.Add(this.lblDaChon);
            this.grpKhoaHocMo.Controls.Add(this.txtTimKHDangMo);
            this.grpKhoaHocMo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKhoaHocMo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpKhoaHocMo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpKhoaHocMo.Location = new System.Drawing.Point(0, 8);
            this.grpKhoaHocMo.Name = "grpKhoaHocMo";
            this.grpKhoaHocMo.Padding = new System.Windows.Forms.Padding(10);
            this.grpKhoaHocMo.Size = new System.Drawing.Size(426, 355);
            this.grpKhoaHocMo.TabIndex = 0;
            this.grpKhoaHocMo.TabStop = false;
            this.grpKhoaHocMo.Text = "DANH SÁCH KHÓA HỌC ĐANG MỞ";

            this.txtTimKHDangMo.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTimKHDangMo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKHDangMo.Location = new System.Drawing.Point(10, 27);
            this.txtTimKHDangMo.Name = "txtTimKHDangMo";
            this.txtTimKHDangMo.PlaceholderText = "Tìm kiếm khóa học...";
            this.txtTimKHDangMo.Size = new System.Drawing.Size(406, 24);
            this.txtTimKHDangMo.TabIndex = 0;
            this.txtTimKHDangMo.TextChanged += new System.EventHandler(this.TxtTimKHDangMo_TextChanged);

            this.lblDaChon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDaChon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDaChon.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblDaChon.Location = new System.Drawing.Point(10, 319);
            this.lblDaChon.Name = "lblDaChon";
            this.lblDaChon.Size = new System.Drawing.Size(406, 26);
            this.lblDaChon.TabIndex = 2;
            this.lblDaChon.Text = "Đã chọn: 0 khóa học (0 tín chỉ)";
            this.lblDaChon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.clbKhoaHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbKhoaHoc.CheckOnClick = true;
            this.clbKhoaHoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.clbKhoaHoc.FormattingEnabled = true;
            this.clbKhoaHoc.IntegralHeight = false;
            this.clbKhoaHoc.Location = new System.Drawing.Point(10, 51);
            this.clbKhoaHoc.Name = "clbKhoaHoc";
            this.clbKhoaHoc.Size = new System.Drawing.Size(406, 268);
            this.clbKhoaHoc.TabIndex = 1;
            this.clbKhoaHoc.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.ClbKhoaHoc_ItemCheck);

            // grpDaDangKy (Right)
            this.grpDaDangKy.BackColor = System.Drawing.Color.White;
            this.grpDaDangKy.Controls.Add(this.dgvDangKy);
            this.grpDaDangKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDaDangKy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDaDangKy.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpDaDangKy.Location = new System.Drawing.Point(4, 8);
            this.grpDaDangKy.Name = "grpDaDangKy";
            this.grpDaDangKy.Padding = new System.Windows.Forms.Padding(10);
            this.grpDaDangKy.Size = new System.Drawing.Size(712, 355);
            this.grpDaDangKy.TabIndex = 0;
            this.grpDaDangKy.TabStop = false;
            this.grpDaDangKy.Text = "KHÓA HỌC ĐÃ ĐĂNG KÝ & KẾT QUẢ (Sửa điểm trực tiếp trên lưới)";

            this.dgvDangKy.AllowUserToAddRows = false;
            this.dgvDangKy.AllowUserToDeleteRows = false;
            this.dgvDangKy.AllowUserToResizeRows = false;
            this.dgvDangKy.AlternatingRowsDefaultCellStyle = dgvAltStyle;
            this.dgvDangKy.AutoGenerateColumns = false;
            this.dgvDangKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDangKy.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvDangKy.ColumnHeadersHeight = 36;
            this.dgvDangKy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDkMaKH,
                this.colDkTenKH,
                this.colDkTinChi,
                this.colDkNgay,
                this.colDkDiem,
                this.colDkTrangThai,
                this.colDkGhiChu});
            this.dgvDangKy.DefaultCellStyle = dgvDefaultStyle;
            this.dgvDangKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDangKy.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvDangKy.EnableHeadersVisualStyles = false;
            this.dgvDangKy.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvDangKy.Location = new System.Drawing.Point(10, 27);
            this.dgvDangKy.MultiSelect = false;
            this.dgvDangKy.Name = "dgvDangKy";
            this.dgvDangKy.RowHeadersVisible = false;
            this.dgvDangKy.RowTemplate.Height = 32;
            this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvDangKy.Size = new System.Drawing.Size(692, 318);
            this.dgvDangKy.TabIndex = 0;
            this.dgvDangKy.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDangKy_CellEndEdit);
            this.dgvDangKy.CellParsing += new System.Windows.Forms.DataGridViewCellParsingEventHandler(this.DgvDangKy_CellParsing);
            this.dgvDangKy.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.DgvDangKy_DataError);

            this.colDkMaKH.DataPropertyName = "MaKH";
            this.colDkMaKH.HeaderText = "Mã KH";
            this.colDkMaKH.Name = "colDkMaKH";
            this.colDkMaKH.ReadOnly = true;
            this.colDkMaKH.Width = 75;

            this.colDkTenKH.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDkTenKH.DataPropertyName = "TenKH";
            this.colDkTenKH.HeaderText = "Tên Khóa Học";
            this.colDkTenKH.Name = "colDkTenKH";
            this.colDkTenKH.ReadOnly = true;

            this.colDkTinChi.DataPropertyName = "SoTinChi";
            this.colDkTinChi.DefaultCellStyle = colCenterStyle;
            this.colDkTinChi.HeaderText = "Số TC";
            this.colDkTinChi.Name = "colDkTinChi";
            this.colDkTinChi.ReadOnly = true;
            this.colDkTinChi.Width = 65;

            this.colDkNgay.DataPropertyName = "NgayDangKy";
            this.colDkNgay.DefaultCellStyle = colDateStyle;
            this.colDkNgay.HeaderText = "Ngày Đăng Ký";
            this.colDkNgay.Name = "colDkNgay";
            this.colDkNgay.ReadOnly = true;
            this.colDkNgay.Width = 105;

            this.colDkDiem.DataPropertyName = "DiemTongKet";
            this.colDkDiem.DefaultCellStyle = colDiemStyle;
            this.colDkDiem.HeaderText = "Điểm Tổng Kết";
            this.colDkDiem.Name = "DiemTongKet";
            this.colDkDiem.Width = 110;

            this.colDkTrangThai.DataPropertyName = "TrangThai";
            this.colDkTrangThai.HeaderText = "Trạng Thái";
            this.colDkTrangThai.Name = "colDkTrangThai";
            this.colDkTrangThai.ReadOnly = true;
            this.colDkTrangThai.Width = 100;

            this.colDkGhiChu.DataPropertyName = "GhiChu";
            this.colDkGhiChu.DefaultCellStyle = colGhiChuStyle;
            this.colDkGhiChu.HeaderText = "Ghi Chú";
            this.colDkGhiChu.Name = "GhiChu";
            this.colDkGhiChu.Width = 135;

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(1184, 701);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1040, 660);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Đăng Ký Khóa Học & Điểm";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabHocVien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocVien)).EndInit();
            this.pnlSearchHV.ResumeLayout(false);
            this.pnlSearchHV.PerformLayout();
            this.grpHocVien.ResumeLayout(false);
            this.grpHocVien.PerformLayout();
            this.tabKhoaHoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoaHoc)).EndInit();
            this.pnlSearchKH.ResumeLayout(false);
            this.pnlSearchKH.PerformLayout();
            this.grpKhoaHoc.ResumeLayout(false);
            this.grpKhoaHoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHocPhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTinChi)).EndInit();
            this.tabDangKy.ResumeLayout(false);
            this.splitDangKy.Panel1.ResumeLayout(false);
            this.splitDangKy.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDangKy)).EndInit();
            this.splitDangKy.ResumeLayout(false);
            this.grpKhoaHocMo.ResumeLayout(false);
            this.grpKhoaHocMo.PerformLayout();
            this.grpDaDangKy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).EndInit();
            this.grpChonHV.ResumeLayout(false);
            this.grpChonHV.PerformLayout();
            this.grpThongKe.ResumeLayout(false);
            this.grpThongKe.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusMode;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDb;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusCount;
        private System.Windows.Forms.TabControl tabMain;

        // Tab 1
        private System.Windows.Forms.TabPage tabHocVien;
        private System.Windows.Forms.GroupBox grpHocVien;
        private System.Windows.Forms.Label lblMaHV;
        private System.Windows.Forms.TextBox txtMaHV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.TextBox txtLop;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Button btnThemHV;
        private System.Windows.Forms.Button btnSuaHV;
        private System.Windows.Forms.Button btnXoaHV;
        private System.Windows.Forms.Button btnLamMoiHV;
        private System.Windows.Forms.Panel pnlSearchHV;
        private System.Windows.Forms.Label lblTimHV;
        private System.Windows.Forms.TextBox txtTimHV;
        private System.Windows.Forms.Button btnResetTimHV;
        private System.Windows.Forms.DataGridView dgvHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHvMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHvTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHvLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHvEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHvNgaySinh;

        // Tab 2
        private System.Windows.Forms.TabPage tabKhoaHoc;
        private System.Windows.Forms.GroupBox grpKhoaHoc;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label lblSoTinChi;
        private System.Windows.Forms.NumericUpDown nudSoTinChi;
        private System.Windows.Forms.Label lblHocPhi;
        private System.Windows.Forms.NumericUpDown nudHocPhi;
        private System.Windows.Forms.Button btnThemKH;
        private System.Windows.Forms.Button btnSuaKH;
        private System.Windows.Forms.Button btnXoaKH;
        private System.Windows.Forms.Button btnLamMoiKH;
        private System.Windows.Forms.Panel pnlSearchKH;
        private System.Windows.Forms.Label lblTimKH;
        private System.Windows.Forms.TextBox txtTimKH;
        private System.Windows.Forms.Button btnResetTimKH;
        private System.Windows.Forms.DataGridView dgvKhoaHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhTinChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhHocPhi;

        // Tab 3
        private System.Windows.Forms.TabPage tabDangKy;
        private System.Windows.Forms.GroupBox grpChonHV;
        private System.Windows.Forms.Label lblChonHV;
        private System.Windows.Forms.ComboBox cboHocVien;
        private System.Windows.Forms.Button btnTaiLaiTab3;
        private System.Windows.Forms.Label lblInfoLop;
        private System.Windows.Forms.Label lblInfoEmail;
        private System.Windows.Forms.Label lblInfoNgaySinh;
        private System.Windows.Forms.SplitContainer splitDangKy;
        private System.Windows.Forms.GroupBox grpKhoaHocMo;
        private System.Windows.Forms.TextBox txtTimKHDangMo;
        private System.Windows.Forms.CheckedListBox clbKhoaHoc;
        private System.Windows.Forms.Label lblDaChon;
        private System.Windows.Forms.GroupBox grpDaDangKy;
        private System.Windows.Forms.DataGridView dgvDangKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkMaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkTenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkTinChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkDiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDkGhiChu;
        private System.Windows.Forms.GroupBox grpThongKe;
        private System.Windows.Forms.Label lblTongTinChi;
        private System.Windows.Forms.Label lblGPA;
        private System.Windows.Forms.Label lblXepLoai;
        private System.Windows.Forms.Button btnXacNhanDK;
        private System.Windows.Forms.Button btnLuuDiem;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLamMoiDK;
    }
}
