namespace ParkingManagementSystem.Views
{
    partial class frmBangGia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangGia));
            tlpMain = new TableLayoutPanel();
            pnlDanhSach = new Panel();
            dgvBangGia = new DataGridView();
            colMaBangGia = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colNgayApDung = new DataGridViewTextBoxColumn();
            colGhiChu = new DataGridViewTextBoxColumn();
            lblDanhSach = new Label();
            pnlTimKiem = new Panel();
            pnlLineTimKiem = new Panel();
            btnTimKiem = new Button();
            cboSapXep = new ComboBox();
            cboLocLoaiXe = new ComboBox();
            txtTimKiem = new TextBox();
            lblSapXep = new Label();
            lblLocLoaiXe = new Label();
            lblTimMaBangGia = new Label();
            lblTieuDeTimKiem = new Label();
            pnlChucNang = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pnlThongTin = new Panel();
            dtpNgayApDung = new DateTimePicker();
            nudDonGia = new NumericUpDown();
            txtGhiChu = new TextBox();
            cboLoaiXe = new ComboBox();
            txtMaBangGia = new TextBox();
            lblGhiChu = new Label();
            lblNgayApDung = new Label();
            lblDonGia = new Label();
            lblLoaiXe = new Label();
            lblMaBangGia = new Label();
            pnlLineThongTin = new Panel();
            lblThongTin = new Label();
            tlpMain.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangGia).BeginInit();
            pnlTimKiem.SuspendLayout();
            pnlChucNang.SuspendLayout();
            pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlDanhSach, 0, 3);
            tlpMain.Controls.Add(pnlTimKiem, 0, 2);
            tlpMain.Controls.Add(pnlChucNang, 0, 1);
            tlpMain.Controls.Add(pnlThongTin, 0, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 20);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 231F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1000, 640);
            tlpMain.TabIndex = 0;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvBangGia);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 415);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 12, 16, 16);
            pnlDanhSach.Size = new Size(1000, 225);
            pnlDanhSach.TabIndex = 5;
            // 
            // dgvBangGia
            // 
            dgvBangGia.AllowUserToAddRows = false;
            dgvBangGia.AllowUserToDeleteRows = false;
            dgvBangGia.AllowUserToResizeColumns = false;
            dgvBangGia.AllowUserToResizeRows = false;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(245, 245, 247);
            dgvBangGia.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvBangGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangGia.BackgroundColor = Color.White;
            dgvBangGia.BorderStyle = BorderStyle.None;
            dgvBangGia.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBangGia.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.White;
            dataGridViewCellStyle12.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle12.SelectionForeColor = Color.White;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvBangGia.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvBangGia.ColumnHeadersHeight = 40;
            dgvBangGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBangGia.Columns.AddRange(new DataGridViewColumn[] { colMaBangGia, colLoaiXe, colDonGia, colNgayApDung, colGhiChu });
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle15.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle15.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            dgvBangGia.DefaultCellStyle = dataGridViewCellStyle15;
            dgvBangGia.Dock = DockStyle.Fill;
            dgvBangGia.EnableHeadersVisualStyles = false;
            dgvBangGia.GridColor = Color.FromArgb(229, 231, 235);
            dgvBangGia.Location = new Point(16, 52);
            dgvBangGia.MultiSelect = false;
            dgvBangGia.Name = "dgvBangGia";
            dgvBangGia.ReadOnly = true;
            dgvBangGia.RowHeadersVisible = false;
            dgvBangGia.RowTemplate.Height = 38;
            dgvBangGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangGia.Size = new Size(968, 157);
            dgvBangGia.TabIndex = 1;
            // 
            // colMaBangGia
            // 
            colMaBangGia.DataPropertyName = "MaBangGia";
            colMaBangGia.FillWeight = 80F;
            colMaBangGia.HeaderText = "Mã bảng giá";
            colMaBangGia.Name = "colMaBangGia";
            colMaBangGia.ReadOnly = true;
            // 
            // colLoaiXe
            // 
            colLoaiXe.DataPropertyName = "TenLoaiXe";
            colLoaiXe.FillWeight = 85F;
            colLoaiXe.HeaderText = "Loại xe";
            colLoaiXe.Name = "colLoaiXe";
            colLoaiXe.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGiaGio";
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "#,##0' VNĐ'";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle13;
            colDonGia.HeaderText = "Đơn giá / giờ";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colNgayApDung
            // 
            colNgayApDung.DataPropertyName = "NgayApDung";
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.Format = "dd/MM/yyyy";
            colNgayApDung.DefaultCellStyle = dataGridViewCellStyle14;
            colNgayApDung.HeaderText = "Ngày áp dụng";
            colNgayApDung.Name = "colNgayApDung";
            colNgayApDung.ReadOnly = true;
            // 
            // colGhiChu
            // 
            colGhiChu.DataPropertyName = "GhiChu";
            colGhiChu.FillWeight = 135F;
            colGhiChu.HeaderText = "Ghi chú";
            colGhiChu.Name = "colGhiChu";
            colGhiChu.ReadOnly = true;
            // 
            // lblDanhSach
            // 
            lblDanhSach.Dock = DockStyle.Top;
            lblDanhSach.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDanhSach.ForeColor = Color.FromArgb(0, 0, 102);
            lblDanhSach.Location = new Point(16, 12);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(968, 40);
            lblDanhSach.TabIndex = 0;
            lblDanhSach.Text = "Danh sách bảng giá";
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.BackColor = Color.White;
            pnlTimKiem.Controls.Add(pnlLineTimKiem);
            pnlTimKiem.Controls.Add(btnTimKiem);
            pnlTimKiem.Controls.Add(cboSapXep);
            pnlTimKiem.Controls.Add(cboLocLoaiXe);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(lblSapXep);
            pnlTimKiem.Controls.Add(lblLocLoaiXe);
            pnlTimKiem.Controls.Add(lblTimMaBangGia);
            pnlTimKiem.Controls.Add(lblTieuDeTimKiem);
            pnlTimKiem.Dock = DockStyle.Fill;
            pnlTimKiem.Location = new Point(0, 287);
            pnlTimKiem.Margin = new Padding(0, 0, 0, 16);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1000, 112);
            pnlTimKiem.TabIndex = 4;
            // 
            // pnlLineTimKiem
            // 
            pnlLineTimKiem.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineTimKiem.Location = new Point(0, 0);
            pnlLineTimKiem.Name = "pnlLineTimKiem";
            pnlLineTimKiem.Size = new Size(4, 36);
            pnlLineTimKiem.TabIndex = 8;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(0, 0, 102);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Image = Properties.Resources.magnifying_glass;
            btnTimKiem.Location = new Point(848, 64);
            btnTimKiem.Margin = new Padding(0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(15, 0, 0, 0);
            btnTimKiem.Size = new Size(130, 34);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // cboSapXep
            // 
            cboSapXep.BackColor = Color.White;
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Items.AddRange(new object[] { "Ngày áp dụng mới nhất", "", "Ngày áp dụng cũ nhất", "", "Đơn giá tăng dần", "", "Đơn giá giảm dần", "", "Mã bảng giá tăng dần", "", "Mã bảng giá giảm dần" });
            cboSapXep.Location = new Point(562, 64);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(270, 29);
            cboSapXep.TabIndex = 6;
            // 
            // cboLocLoaiXe
            // 
            cboLocLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLocLoaiXe.FormattingEnabled = true;
            cboLocLoaiXe.Location = new Point(336, 64);
            cboLocLoaiXe.Name = "cboLocLoaiXe";
            cboLocLoaiXe.Size = new Size(210, 29);
            cboLocLoaiXe.TabIndex = 5;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.CharacterCasing = CharacterCasing.Upper;
            txtTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(20, 64);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã bảng giá...";
            txtTimKiem.Size = new Size(300, 29);
            txtTimKiem.TabIndex = 4;
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.ForeColor = Color.FromArgb(0, 0, 102);
            lblSapXep.Location = new Point(562, 39);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(55, 17);
            lblSapXep.TabIndex = 3;
            lblSapXep.Text = "Sắp xếp";
            // 
            // lblLocLoaiXe
            // 
            lblLocLoaiXe.AutoSize = true;
            lblLocLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLocLoaiXe.Location = new Point(336, 39);
            lblLocLoaiXe.Name = "lblLocLoaiXe";
            lblLocLoaiXe.Size = new Size(49, 17);
            lblLocLoaiXe.TabIndex = 2;
            lblLocLoaiXe.Text = "Loại xe";
            // 
            // lblTimMaBangGia
            // 
            lblTimMaBangGia.AutoSize = true;
            lblTimMaBangGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblTimMaBangGia.Location = new Point(20, 39);
            lblTimMaBangGia.Name = "lblTimMaBangGia";
            lblTimMaBangGia.Size = new Size(83, 17);
            lblTimMaBangGia.TabIndex = 1;
            lblTimMaBangGia.Text = "Mã bảng giá";
            // 
            // lblTieuDeTimKiem
            // 
            lblTieuDeTimKiem.AutoSize = true;
            lblTieuDeTimKiem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeTimKiem.Location = new Point(20, 10);
            lblTieuDeTimKiem.Name = "lblTieuDeTimKiem";
            lblTieuDeTimKiem.Size = new Size(191, 25);
            lblTieuDeTimKiem.TabIndex = 0;
            lblTieuDeTimKiem.Text = "Tìm kiếm và sắp xếp";
            // 
            // pnlChucNang
            // 
            pnlChucNang.Controls.Add(btnLamMoi);
            pnlChucNang.Controls.Add(btnXoa);
            pnlChucNang.Controls.Add(btnSua);
            pnlChucNang.Controls.Add(btnThem);
            pnlChucNang.Dock = DockStyle.Fill;
            pnlChucNang.Location = new Point(0, 231);
            pnlChucNang.Margin = new Padding(0, 0, 0, 16);
            pnlChucNang.Name = "pnlChucNang";
            pnlChucNang.Size = new Size(1000, 40);
            pnlChucNang.TabIndex = 3;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Image = (Image)resources.GetObject("btnLamMoi.Image");
            btnLamMoi.Location = new Point(408, 0);
            btnLamMoi.Margin = new Padding(0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Padding = new Padding(10, 0, 0, 0);
            btnLamMoi.Size = new Size(124, 40);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new Point(272, 0);
            btnXoa.Margin = new Padding(0);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(20, 0, 0, 0);
            btnXoa.Size = new Size(124, 40);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(217, 119, 6);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.Location = new Point(136, 0);
            btnSua.Margin = new Padding(0);
            btnSua.Name = "btnSua";
            btnSua.Padding = new Padding(10, 0, 0, 0);
            btnSua.Size = new Size(124, 40);
            btnSua.TabIndex = 1;
            btnSua.Text = "Cập nhật";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(6, 35, 164);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.Location = new Point(0, 0);
            btnThem.Margin = new Padding(0);
            btnThem.Name = "btnThem";
            btnThem.Padding = new Padding(10, 0, 0, 0);
            btnThem.Size = new Size(124, 40);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm mới";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = false;
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(dtpNgayApDung);
            pnlThongTin.Controls.Add(nudDonGia);
            pnlThongTin.Controls.Add(txtGhiChu);
            pnlThongTin.Controls.Add(cboLoaiXe);
            pnlThongTin.Controls.Add(txtMaBangGia);
            pnlThongTin.Controls.Add(lblGhiChu);
            pnlThongTin.Controls.Add(lblNgayApDung);
            pnlThongTin.Controls.Add(lblDonGia);
            pnlThongTin.Controls.Add(lblLoaiXe);
            pnlThongTin.Controls.Add(lblMaBangGia);
            pnlThongTin.Controls.Add(pnlLineThongTin);
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Margin = new Padding(0, 0, 0, 16);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1000, 215);
            pnlThongTin.TabIndex = 1;
            // 
            // dtpNgayApDung
            // 
            dtpNgayApDung.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayApDung.CustomFormat = "dd/MM/yyyy";
            dtpNgayApDung.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayApDung.Format = DateTimePickerFormat.Custom;
            dtpNgayApDung.Location = new Point(20, 152);
            dtpNgayApDung.Name = "dtpNgayApDung";
            dtpNgayApDung.Size = new Size(306, 29);
            dtpNgayApDung.TabIndex = 2;
            // 
            // nudDonGia
            // 
            nudDonGia.BackColor = Color.White;
            nudDonGia.BorderStyle = BorderStyle.FixedSingle;
            nudDonGia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudDonGia.ForeColor = Color.FromArgb(0, 0, 102);
            nudDonGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDonGia.Location = new Point(672, 76);
            nudDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudDonGia.Name = "nudDonGia";
            nudDonGia.Size = new Size(306, 29);
            nudDonGia.TabIndex = 1;
            nudDonGia.ThousandsSeparator = true;
            // 
            // txtGhiChu
            // 
            txtGhiChu.BackColor = Color.White;
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGhiChu.Location = new Point(346, 152);
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(632, 42);
            txtGhiChu.TabIndex = 3;
            // 
            // cboLoaiXe
            // 
            cboLoaiXe.BackColor = Color.White;
            cboLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLoaiXe.FormattingEnabled = true;
            cboLoaiXe.Location = new Point(346, 75);
            cboLoaiXe.Name = "cboLoaiXe";
            cboLoaiXe.Size = new Size(306, 29);
            cboLoaiXe.TabIndex = 0;
            // 
            // txtMaBangGia
            // 
            txtMaBangGia.BackColor = Color.FromArgb(245, 245, 247);
            txtMaBangGia.BorderStyle = BorderStyle.FixedSingle;
            txtMaBangGia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaBangGia.ForeColor = Color.FromArgb(0, 0, 102);
            txtMaBangGia.Location = new Point(20, 75);
            txtMaBangGia.Name = "txtMaBangGia";
            txtMaBangGia.ReadOnly = true;
            txtMaBangGia.Size = new Size(306, 29);
            txtMaBangGia.TabIndex = 7;
            txtMaBangGia.TabStop = false;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.BackColor = Color.Transparent;
            lblGhiChu.ForeColor = Color.FromArgb(0, 0, 102);
            lblGhiChu.Location = new Point(346, 129);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(51, 17);
            lblGhiChu.TabIndex = 6;
            lblGhiChu.Text = "Ghi chú";
            // 
            // lblNgayApDung
            // 
            lblNgayApDung.AutoSize = true;
            lblNgayApDung.BackColor = Color.Transparent;
            lblNgayApDung.ForeColor = Color.FromArgb(0, 0, 102);
            lblNgayApDung.Location = new Point(20, 129);
            lblNgayApDung.Name = "lblNgayApDung";
            lblNgayApDung.Size = new Size(109, 17);
            lblNgayApDung.TabIndex = 5;
            lblNgayApDung.Text = "Ngày áp dụng (*)";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.BackColor = Color.Transparent;
            lblDonGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblDonGia.Location = new Point(672, 52);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(142, 17);
            lblDonGia.TabIndex = 4;
            lblDonGia.Text = "Đơn giá / giờ (VNĐ) (*)";
            // 
            // lblLoaiXe
            // 
            lblLoaiXe.AutoSize = true;
            lblLoaiXe.BackColor = Color.Transparent;
            lblLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLoaiXe.Location = new Point(346, 52);
            lblLoaiXe.Name = "lblLoaiXe";
            lblLoaiXe.Size = new Size(66, 17);
            lblLoaiXe.TabIndex = 3;
            lblLoaiXe.Text = "Loại xe (*)";
            // 
            // lblMaBangGia
            // 
            lblMaBangGia.AutoSize = true;
            lblMaBangGia.BackColor = Color.Transparent;
            lblMaBangGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblMaBangGia.Location = new Point(20, 52);
            lblMaBangGia.Name = "lblMaBangGia";
            lblMaBangGia.Size = new Size(83, 17);
            lblMaBangGia.TabIndex = 2;
            lblMaBangGia.Text = "Mã bảng giá";
            // 
            // pnlLineThongTin
            // 
            pnlLineThongTin.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineThongTin.Location = new Point(0, 0);
            pnlLineThongTin.Name = "pnlLineThongTin";
            pnlLineThongTin.Size = new Size(4, 36);
            pnlLineThongTin.TabIndex = 1;
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.BackColor = Color.Transparent;
            lblThongTin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTin.ForeColor = Color.FromArgb(0, 0, 102);
            lblThongTin.Location = new Point(20, 10);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(182, 25);
            lblThongTin.TabIndex = 0;
            lblThongTin.Text = "Thông tin bảng giá";
            // 
            // frmBangGia
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 680);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmBangGia";
            Padding = new Padding(20);
            Text = "Quản lý bảng giá";
            tlpMain.ResumeLayout(false);
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBangGia).EndInit();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            pnlChucNang.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlThongTin;
        private TextBox txtGhiChu;
        private ComboBox cboLoaiXe;
        private TextBox txtMaBangGia;
        private Label lblGhiChu;
        private Label lblNgayApDung;
        private Label lblDonGia;
        private Label lblLoaiXe;
        private Label lblMaBangGia;
        private Panel pnlLineThongTin;
        private Label lblThongTin;
        private NumericUpDown nudDonGia;
        private DateTimePicker dtpNgayApDung;
        private Panel pnlChucNang;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel pnlTimKiem;
        private Panel pnlLineTimKiem;
        private Button btnTimKiem;
        private ComboBox cboSapXep;
        private ComboBox cboLocLoaiXe;
        private TextBox txtTimKiem;
        private Label lblSapXep;
        private Label lblLocLoaiXe;
        private Label lblTimMaBangGia;
        private Label lblTieuDeTimKiem;
        private Panel pnlDanhSach;
        private DataGridView dgvBangGia;
        private Label lblDanhSach;
        private DataGridViewTextBoxColumn colMaBangGia;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colNgayApDung;
        private DataGridViewTextBoxColumn colGhiChu;
    }
}