namespace ParkingManagementSystem.Views
{
    partial class frmPhuongTien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhuongTien));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tlpMain = new TableLayoutPanel();
            pnlThongTin = new Panel();
            txtGhiChu = new TextBox();
            txtMauSac = new TextBox();
            cboLoaiXe = new ComboBox();
            txtBienSo = new TextBox();
            txtMaPT = new TextBox();
            lblGhiChu = new Label();
            lblMauSac = new Label();
            lblLoaiXe = new Label();
            lblBienSo = new Label();
            lblMaPT = new Label();
            pnlLineThongTin = new Panel();
            lblThongTin = new Label();
            pnlChucNang = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pnlTimKiem = new Panel();
            pnlLineTimKiem = new Panel();
            btnTimKiem = new Button();
            cboSapXep = new ComboBox();
            cboLocLoaiXe = new ComboBox();
            txtTimKiem = new TextBox();
            lblSapXep = new Label();
            lblLocLoaiXe = new Label();
            lblTimBienSo = new Label();
            lblTieuDeTimKiem = new Label();
            pnlDanhSach = new Panel();
            dgvPhuongTien = new DataGridView();
            colMaPT = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colMauSac = new DataGridViewTextBoxColumn();
            colGhiChu = new DataGridViewTextBoxColumn();
            lblDanhSach = new Label();
            tlpMain.SuspendLayout();
            pnlThongTin.SuspendLayout();
            pnlChucNang.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhuongTien).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlThongTin, 0, 0);
            tlpMain.Controls.Add(pnlChucNang, 0, 1);
            tlpMain.Controls.Add(pnlTimKiem, 0, 2);
            tlpMain.Controls.Add(pnlDanhSach, 0, 3);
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
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(txtGhiChu);
            pnlThongTin.Controls.Add(txtMauSac);
            pnlThongTin.Controls.Add(cboLoaiXe);
            pnlThongTin.Controls.Add(txtBienSo);
            pnlThongTin.Controls.Add(txtMaPT);
            pnlThongTin.Controls.Add(lblGhiChu);
            pnlThongTin.Controls.Add(lblMauSac);
            pnlThongTin.Controls.Add(lblLoaiXe);
            pnlThongTin.Controls.Add(lblBienSo);
            pnlThongTin.Controls.Add(lblMaPT);
            pnlThongTin.Controls.Add(pnlLineThongTin);
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Margin = new Padding(0, 0, 0, 16);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1000, 215);
            pnlThongTin.TabIndex = 0;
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
            // txtMauSac
            // 
            txtMauSac.BackColor = Color.White;
            txtMauSac.BorderStyle = BorderStyle.FixedSingle;
            txtMauSac.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMauSac.Location = new Point(20, 152);
            txtMauSac.MaxLength = 50;
            txtMauSac.Name = "txtMauSac";
            txtMauSac.Size = new Size(306, 29);
            txtMauSac.TabIndex = 2;
            // 
            // cboLoaiXe
            // 
            cboLoaiXe.BackColor = Color.White;
            cboLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLoaiXe.FormattingEnabled = true;
            cboLoaiXe.Location = new Point(672, 75);
            cboLoaiXe.Name = "cboLoaiXe";
            cboLoaiXe.Size = new Size(306, 29);
            cboLoaiXe.TabIndex = 1;
            // 
            // txtBienSo
            // 
            txtBienSo.BackColor = Color.White;
            txtBienSo.BorderStyle = BorderStyle.FixedSingle;
            txtBienSo.CharacterCasing = CharacterCasing.Upper;
            txtBienSo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBienSo.Location = new Point(346, 75);
            txtBienSo.MaxLength = 20;
            txtBienSo.Name = "txtBienSo";
            txtBienSo.Size = new Size(306, 29);
            txtBienSo.TabIndex = 0;
            // 
            // txtMaPT
            // 
            txtMaPT.BackColor = Color.FromArgb(245, 245, 247);
            txtMaPT.BorderStyle = BorderStyle.FixedSingle;
            txtMaPT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaPT.ForeColor = Color.FromArgb(0, 0, 102);
            txtMaPT.Location = new Point(20, 75);
            txtMaPT.Name = "txtMaPT";
            txtMaPT.ReadOnly = true;
            txtMaPT.Size = new Size(306, 29);
            txtMaPT.TabIndex = 7;
            txtMaPT.TabStop = false;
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
            // lblMauSac
            // 
            lblMauSac.AutoSize = true;
            lblMauSac.BackColor = Color.Transparent;
            lblMauSac.ForeColor = Color.FromArgb(0, 0, 102);
            lblMauSac.Location = new Point(20, 129);
            lblMauSac.Name = "lblMauSac";
            lblMauSac.Size = new Size(57, 17);
            lblMauSac.TabIndex = 5;
            lblMauSac.Text = "Màu sắc";
            // 
            // lblLoaiXe
            // 
            lblLoaiXe.AutoSize = true;
            lblLoaiXe.BackColor = Color.Transparent;
            lblLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLoaiXe.Location = new Point(672, 52);
            lblLoaiXe.Name = "lblLoaiXe";
            lblLoaiXe.Size = new Size(66, 17);
            lblLoaiXe.TabIndex = 4;
            lblLoaiXe.Text = "Loại xe (*)";
            // 
            // lblBienSo
            // 
            lblBienSo.AutoSize = true;
            lblBienSo.BackColor = Color.Transparent;
            lblBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            lblBienSo.Location = new Point(346, 52);
            lblBienSo.Name = "lblBienSo";
            lblBienSo.Size = new Size(84, 17);
            lblBienSo.TabIndex = 3;
            lblBienSo.Text = "Biển số xe (*)";
            // 
            // lblMaPT
            // 
            lblMaPT.AutoSize = true;
            lblMaPT.BackColor = Color.Transparent;
            lblMaPT.ForeColor = Color.FromArgb(0, 0, 102);
            lblMaPT.Location = new Point(20, 52);
            lblMaPT.Name = "lblMaPT";
            lblMaPT.Size = new Size(102, 17);
            lblMaPT.TabIndex = 2;
            lblMaPT.Text = "Mã phương tiện";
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
            lblThongTin.Size = new Size(215, 25);
            lblThongTin.TabIndex = 0;
            lblThongTin.Text = "Thông tin phương tiện";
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
            pnlChucNang.TabIndex = 1;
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
            pnlTimKiem.Controls.Add(lblTimBienSo);
            pnlTimKiem.Controls.Add(lblTieuDeTimKiem);
            pnlTimKiem.Dock = DockStyle.Fill;
            pnlTimKiem.Location = new Point(0, 287);
            pnlTimKiem.Margin = new Padding(0, 0, 0, 16);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1000, 112);
            pnlTimKiem.TabIndex = 2;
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
            cboSapXep.Items.AddRange(new object[] { "Biển số tăng dần", "", "Biển số giảm dần", "", "Mã phương tiện tăng dần", "", "Mã phương tiện giảm dần" });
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
            txtTimKiem.PlaceholderText = "Nhập biển số xe...";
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
            // lblTimBienSo
            // 
            lblTimBienSo.AutoSize = true;
            lblTimBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            lblTimBienSo.Location = new Point(20, 39);
            lblTimBienSo.Name = "lblTimBienSo";
            lblTimBienSo.Size = new Size(67, 17);
            lblTimBienSo.TabIndex = 1;
            lblTimBienSo.Text = "Biển số xe";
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
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvPhuongTien);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 415);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 12, 16, 16);
            pnlDanhSach.Size = new Size(1000, 225);
            pnlDanhSach.TabIndex = 3;
            // 
            // dgvPhuongTien
            // 
            dgvPhuongTien.AllowUserToAddRows = false;
            dgvPhuongTien.AllowUserToDeleteRows = false;
            dgvPhuongTien.AllowUserToResizeColumns = false;
            dgvPhuongTien.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 245, 247);
            dgvPhuongTien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvPhuongTien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhuongTien.BackgroundColor = Color.White;
            dgvPhuongTien.BorderStyle = BorderStyle.None;
            dgvPhuongTien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPhuongTien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvPhuongTien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvPhuongTien.ColumnHeadersHeight = 40;
            dgvPhuongTien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPhuongTien.Columns.AddRange(new DataGridViewColumn[] { colMaPT, colBienSo, colLoaiXe, colMauSac, colGhiChu });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvPhuongTien.DefaultCellStyle = dataGridViewCellStyle6;
            dgvPhuongTien.Dock = DockStyle.Fill;
            dgvPhuongTien.EnableHeadersVisualStyles = false;
            dgvPhuongTien.GridColor = Color.FromArgb(229, 231, 235);
            dgvPhuongTien.Location = new Point(16, 52);
            dgvPhuongTien.MultiSelect = false;
            dgvPhuongTien.Name = "dgvPhuongTien";
            dgvPhuongTien.ReadOnly = true;
            dgvPhuongTien.RowHeadersVisible = false;
            dgvPhuongTien.RowTemplate.Height = 38;
            dgvPhuongTien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhuongTien.Size = new Size(968, 157);
            dgvPhuongTien.TabIndex = 1;
            // 
            // colMaPT
            // 
            colMaPT.DataPropertyName = "MaPhuongTien";
            colMaPT.FillWeight = 90F;
            colMaPT.HeaderText = "Mã phương tiện";
            colMaPT.Name = "colMaPT";
            colMaPT.ReadOnly = true;
            // 
            // colBienSo
            // 
            colBienSo.DataPropertyName = "BienSoXe";
            colBienSo.FillWeight = 110F;
            colBienSo.HeaderText = "Biển số xe";
            colBienSo.Name = "colBienSo";
            colBienSo.ReadOnly = true;
            // 
            // colLoaiXe
            // 
            colLoaiXe.DataPropertyName = "TenLoaiXe";
            colLoaiXe.FillWeight = 90F;
            colLoaiXe.HeaderText = "Loại xe";
            colLoaiXe.Name = "colLoaiXe";
            colLoaiXe.ReadOnly = true;
            // 
            // colMauSac
            // 
            colMauSac.DataPropertyName = "MauSac";
            colMauSac.FillWeight = 70F;
            colMauSac.HeaderText = "Màu sắc";
            colMauSac.Name = "colMauSac";
            colMauSac.ReadOnly = true;
            // 
            // colGhiChu
            // 
            colGhiChu.DataPropertyName = "GhiChu";
            colGhiChu.FillWeight = 140F;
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
            lblDanhSach.Text = "Danh sách phương tiện";
            // 
            // frmPhuongTien
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 680);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmPhuongTien";
            Padding = new Padding(20);
            Text = "Quản lý phương tiện";
            tlpMain.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            pnlChucNang.ResumeLayout(false);
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhuongTien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlThongTin;
        private Label lblThongTin;
        private Panel pnlLineThongTin;
        private Label lblMaPT;
        private Label lblBienSo;
        private Label lblLoaiXe;
        private Label lblMauSac;
        private Label lblGhiChu;
        private TextBox txtBienSo;
        private TextBox txtMaPT;
        private ComboBox cboLoaiXe;
        private TextBox txtMauSac;
        private TextBox txtGhiChu;
        private Panel pnlChucNang;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlTimKiem;
        private Label lblTieuDeTimKiem;
        private Label lblTimBienSo;
        private Label lblLocLoaiXe;
        private Label lblSapXep;
        private TextBox txtTimKiem;
        private ComboBox cboLocLoaiXe;
        private ComboBox cboSapXep;
        private Button btnTimKiem;
        private Panel pnlDanhSach;
        private Label lblDanhSach;
        private DataGridView dgvPhuongTien;
        private DataGridViewTextBoxColumn colMaPT;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colMauSac;
        private DataGridViewTextBoxColumn colGhiChu;
        private Panel pnlLineTimKiem;
    }
}