namespace ParkingManagementSystem.Views
{
    partial class frmXeVao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmXeVao));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            tlpMain = new TableLayoutPanel();
            tlpTiepNhan = new TableLayoutPanel();
            pnlThongTin = new Panel();
            pnlLineThongTin = new Panel();
            lblThongTin = new Label();
            txtBienSo = new TextBox();
            lblBienSo = new Label();
            cboLoaiXe = new ComboBox();
            lblLoaiXe = new Label();
            dtpNgayApDung = new DateTimePicker();
            lblThoiGianVao = new Label();
            lblDonGia = new Label();
            txtMaVe = new TextBox();
            lblMaVe = new Label();
            txtThoiGianVao = new TextBox();
            txtDonGia = new TextBox();
            btnXacNhanXeVao = new Button();
            btnLamMoi = new Button();
            pnlVeXe = new Panel();
            lblThongTinVe = new Label();
            pnlLineVe = new Panel();
            pnlChiTietVe = new Panel();
            pnlLogo = new Panel();
            lblMoTaUngDung = new Label();
            lblTenUngDung = new Label();
            ptbLogo = new PictureBox();
            lblTieuDeVe = new Label();
            lblVeMaVe = new Label();
            pnlLineChiTietVe = new Panel();
            lblVeBienSoTitle = new Label();
            lblVeLoaiXeTitle = new Label();
            lblVeThoiGianTitle = new Label();
            lblVeDonGiaTitle = new Label();
            lblVeBienSo = new Label();
            lblVeLoaiXe = new Label();
            lblVeThoiGianVao = new Label();
            lblVeDonGia = new Label();
            lblTrangThaiVe = new Label();
            pnlDanhSach = new Panel();
            dgvXeVao = new DataGridView();
            lblDanhSach = new Label();
            colMaVe = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colThoiGianVao = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            tlpMain.SuspendLayout();
            tlpTiepNhan.SuspendLayout();
            pnlThongTin.SuspendLayout();
            pnlVeXe.SuspendLayout();
            pnlChiTietVe.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXeVao).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlDanhSach, 0, 1);
            tlpMain.Controls.Add(tlpTiepNhan, 0, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 20);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 406F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1000, 640);
            tlpMain.TabIndex = 0;
            // 
            // tlpTiepNhan
            // 
            tlpTiepNhan.ColumnCount = 2;
            tlpTiepNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58.4F));
            tlpTiepNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.6F));
            tlpTiepNhan.Controls.Add(pnlThongTin, 0, 0);
            tlpTiepNhan.Controls.Add(pnlVeXe, 1, 0);
            tlpTiepNhan.Dock = DockStyle.Fill;
            tlpTiepNhan.Location = new Point(0, 0);
            tlpTiepNhan.Margin = new Padding(0, 0, 0, 16);
            tlpTiepNhan.Name = "tlpTiepNhan";
            tlpTiepNhan.RowCount = 1;
            tlpTiepNhan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTiepNhan.Size = new Size(1000, 390);
            tlpTiepNhan.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(btnLamMoi);
            pnlThongTin.Controls.Add(btnXacNhanXeVao);
            pnlThongTin.Controls.Add(txtDonGia);
            pnlThongTin.Controls.Add(txtThoiGianVao);
            pnlThongTin.Controls.Add(txtMaVe);
            pnlThongTin.Controls.Add(lblMaVe);
            pnlThongTin.Controls.Add(lblDonGia);
            pnlThongTin.Controls.Add(dtpNgayApDung);
            pnlThongTin.Controls.Add(lblThoiGianVao);
            pnlThongTin.Controls.Add(cboLoaiXe);
            pnlThongTin.Controls.Add(lblLoaiXe);
            pnlThongTin.Controls.Add(txtBienSo);
            pnlThongTin.Controls.Add(lblBienSo);
            pnlThongTin.Controls.Add(pnlLineThongTin);
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Margin = new Padding(0, 0, 16, 0);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(568, 390);
            pnlThongTin.TabIndex = 0;
            // 
            // pnlLineThongTin
            // 
            pnlLineThongTin.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineThongTin.Location = new Point(0, 0);
            pnlLineThongTin.Name = "pnlLineThongTin";
            pnlLineThongTin.Size = new Size(4, 36);
            pnlLineThongTin.TabIndex = 3;
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.BackColor = Color.Transparent;
            lblThongTin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTin.ForeColor = Color.FromArgb(0, 0, 102);
            lblThongTin.Location = new Point(20, 10);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(304, 25);
            lblThongTin.TabIndex = 2;
            lblThongTin.Text = "Thông tin tiếp nhận phương tiện";
            // 
            // txtBienSo
            // 
            txtBienSo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBienSo.BackColor = Color.White;
            txtBienSo.BorderStyle = BorderStyle.FixedSingle;
            txtBienSo.CharacterCasing = CharacterCasing.Upper;
            txtBienSo.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            txtBienSo.Location = new Point(20, 78);
            txtBienSo.MaxLength = 20;
            txtBienSo.Name = "txtBienSo";
            txtBienSo.PlaceholderText = "Nhập biển số xe";
            txtBienSo.Size = new Size(528, 54);
            txtBienSo.TabIndex = 0;
            txtBienSo.TextAlign = HorizontalAlignment.Center;
            // 
            // lblBienSo
            // 
            lblBienSo.AutoSize = true;
            lblBienSo.BackColor = Color.Transparent;
            lblBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            lblBienSo.Location = new Point(20, 52);
            lblBienSo.Name = "lblBienSo";
            lblBienSo.Size = new Size(84, 17);
            lblBienSo.TabIndex = 5;
            lblBienSo.Text = "Biển số xe (*)";
            // 
            // cboLoaiXe
            // 
            cboLoaiXe.BackColor = Color.White;
            cboLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLoaiXe.FormattingEnabled = true;
            cboLoaiXe.Location = new Point(20, 172);
            cboLoaiXe.Name = "cboLoaiXe";
            cboLoaiXe.Size = new Size(256, 29);
            cboLoaiXe.TabIndex = 1;
            // 
            // lblLoaiXe
            // 
            lblLoaiXe.AutoSize = true;
            lblLoaiXe.BackColor = Color.Transparent;
            lblLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLoaiXe.Location = new Point(20, 149);
            lblLoaiXe.Name = "lblLoaiXe";
            lblLoaiXe.Size = new Size(66, 17);
            lblLoaiXe.TabIndex = 7;
            lblLoaiXe.Text = "Loại xe (*)";
            // 
            // dtpNgayApDung
            // 
            dtpNgayApDung.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayApDung.CustomFormat = "dd/MM/yyyy";
            dtpNgayApDung.Format = DateTimePickerFormat.Custom;
            dtpNgayApDung.Location = new Point(44, 284);
            dtpNgayApDung.Name = "dtpNgayApDung";
            dtpNgayApDung.Size = new Size(0, 25);
            dtpNgayApDung.TabIndex = 8;
            // 
            // lblThoiGianVao
            // 
            lblThoiGianVao.AutoSize = true;
            lblThoiGianVao.BackColor = Color.Transparent;
            lblThoiGianVao.ForeColor = Color.FromArgb(0, 0, 102);
            lblThoiGianVao.Location = new Point(292, 149);
            lblThoiGianVao.Name = "lblThoiGianVao";
            lblThoiGianVao.Size = new Size(87, 17);
            lblThoiGianVao.TabIndex = 9;
            lblThoiGianVao.Text = "Thời gian vào";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.BackColor = Color.Transparent;
            lblDonGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblDonGia.Location = new Point(20, 231);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(142, 17);
            lblDonGia.TabIndex = 11;
            lblDonGia.Text = "Đơn giá / giờ (VNĐ) (*)";
            // 
            // txtMaVe
            // 
            txtMaVe.BackColor = Color.FromArgb(245, 245, 247);
            txtMaVe.BorderStyle = BorderStyle.FixedSingle;
            txtMaVe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaVe.ForeColor = Color.FromArgb(0, 0, 102);
            txtMaVe.Location = new Point(292, 254);
            txtMaVe.Name = "txtMaVe";
            txtMaVe.ReadOnly = true;
            txtMaVe.Size = new Size(256, 29);
            txtMaVe.TabIndex = 13;
            txtMaVe.TabStop = false;
            // 
            // lblMaVe
            // 
            lblMaVe.AutoSize = true;
            lblMaVe.BackColor = Color.Transparent;
            lblMaVe.ForeColor = Color.FromArgb(0, 0, 102);
            lblMaVe.Location = new Point(292, 231);
            lblMaVe.Name = "lblMaVe";
            lblMaVe.Size = new Size(61, 17);
            lblMaVe.TabIndex = 12;
            lblMaVe.Text = "Mã vé xe";
            // 
            // txtThoiGianVao
            // 
            txtThoiGianVao.BackColor = Color.FromArgb(245, 245, 247);
            txtThoiGianVao.BorderStyle = BorderStyle.FixedSingle;
            txtThoiGianVao.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtThoiGianVao.ForeColor = Color.FromArgb(0, 0, 102);
            txtThoiGianVao.Location = new Point(292, 172);
            txtThoiGianVao.MaxLength = 50;
            txtThoiGianVao.Name = "txtThoiGianVao";
            txtThoiGianVao.ReadOnly = true;
            txtThoiGianVao.Size = new Size(256, 29);
            txtThoiGianVao.TabIndex = 14;
            txtThoiGianVao.TabStop = false;
            // 
            // txtDonGia
            // 
            txtDonGia.BackColor = Color.FromArgb(245, 245, 247);
            txtDonGia.BorderStyle = BorderStyle.FixedSingle;
            txtDonGia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonGia.ForeColor = Color.FromArgb(6, 35, 164);
            txtDonGia.Location = new Point(20, 254);
            txtDonGia.MaxLength = 50;
            txtDonGia.Name = "txtDonGia";
            txtDonGia.ReadOnly = true;
            txtDonGia.Size = new Size(256, 29);
            txtDonGia.TabIndex = 15;
            txtDonGia.TabStop = false;
            // 
            // btnXacNhanXeVao
            // 
            btnXacNhanXeVao.BackColor = Color.FromArgb(6, 35, 164);
            btnXacNhanXeVao.Cursor = Cursors.Hand;
            btnXacNhanXeVao.FlatAppearance.BorderSize = 0;
            btnXacNhanXeVao.FlatStyle = FlatStyle.Flat;
            btnXacNhanXeVao.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhanXeVao.ForeColor = Color.White;
            btnXacNhanXeVao.Image = Properties.Resources.log_in;
            btnXacNhanXeVao.Location = new Point(20, 322);
            btnXacNhanXeVao.Name = "btnXacNhanXeVao";
            btnXacNhanXeVao.Padding = new Padding(70, 0, 0, 0);
            btnXacNhanXeVao.Size = new Size(372, 48);
            btnXacNhanXeVao.TabIndex = 2;
            btnXacNhanXeVao.Text = "XÁC NHẬN XE VÀO";
            btnXacNhanXeVao.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXacNhanXeVao.UseVisualStyleBackColor = false;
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
            btnLamMoi.Location = new Point(408, 322);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Padding = new Padding(20, 0, 0, 0);
            btnLamMoi.Size = new Size(140, 48);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // pnlVeXe
            // 
            pnlVeXe.BackColor = Color.White;
            pnlVeXe.Controls.Add(pnlChiTietVe);
            pnlVeXe.Controls.Add(pnlLineVe);
            pnlVeXe.Controls.Add(lblThongTinVe);
            pnlVeXe.Dock = DockStyle.Fill;
            pnlVeXe.Location = new Point(584, 0);
            pnlVeXe.Margin = new Padding(0);
            pnlVeXe.Name = "pnlVeXe";
            pnlVeXe.Size = new Size(416, 390);
            pnlVeXe.TabIndex = 1;
            // 
            // lblThongTinVe
            // 
            lblThongTinVe.AutoSize = true;
            lblThongTinVe.BackColor = Color.Transparent;
            lblThongTinVe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTinVe.ForeColor = Color.FromArgb(0, 0, 102);
            lblThongTinVe.Location = new Point(20, 10);
            lblThongTinVe.Name = "lblThongTinVe";
            lblThongTinVe.Size = new Size(185, 25);
            lblThongTinVe.TabIndex = 0;
            lblThongTinVe.Text = "Thông tin vé gửi xe";
            // 
            // pnlLineVe
            // 
            pnlLineVe.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineVe.Location = new Point(0, 0);
            pnlLineVe.Name = "pnlLineVe";
            pnlLineVe.Size = new Size(4, 36);
            pnlLineVe.TabIndex = 1;
            // 
            // pnlChiTietVe
            // 
            pnlChiTietVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlChiTietVe.BackColor = Color.FromArgb(245, 245, 247);
            pnlChiTietVe.BorderStyle = BorderStyle.FixedSingle;
            pnlChiTietVe.Controls.Add(lblTrangThaiVe);
            pnlChiTietVe.Controls.Add(lblVeDonGia);
            pnlChiTietVe.Controls.Add(lblVeThoiGianVao);
            pnlChiTietVe.Controls.Add(lblVeLoaiXe);
            pnlChiTietVe.Controls.Add(lblVeBienSo);
            pnlChiTietVe.Controls.Add(lblVeDonGiaTitle);
            pnlChiTietVe.Controls.Add(lblVeThoiGianTitle);
            pnlChiTietVe.Controls.Add(lblVeLoaiXeTitle);
            pnlChiTietVe.Controls.Add(lblVeBienSoTitle);
            pnlChiTietVe.Controls.Add(pnlLineChiTietVe);
            pnlChiTietVe.Controls.Add(lblVeMaVe);
            pnlChiTietVe.Controls.Add(lblTieuDeVe);
            pnlChiTietVe.Controls.Add(pnlLogo);
            pnlChiTietVe.Location = new Point(24, 49);
            pnlChiTietVe.Name = "pnlChiTietVe";
            pnlChiTietVe.Size = new Size(368, 321);
            pnlChiTietVe.TabIndex = 2;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblMoTaUngDung);
            pnlLogo.Controls.Add(lblTenUngDung);
            pnlLogo.Controls.Add(ptbLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(366, 63);
            pnlLogo.TabIndex = 0;
            // 
            // lblMoTaUngDung
            // 
            lblMoTaUngDung.AutoSize = true;
            lblMoTaUngDung.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoTaUngDung.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTaUngDung.Location = new Point(70, 40);
            lblMoTaUngDung.Name = "lblMoTaUngDung";
            lblMoTaUngDung.Size = new Size(139, 15);
            lblMoTaUngDung.TabIndex = 5;
            lblMoTaUngDung.Text = "MANAGEMENT SYSTEM";
            // 
            // lblTenUngDung
            // 
            lblTenUngDung.AutoSize = true;
            lblTenUngDung.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenUngDung.ForeColor = Color.FromArgb(0, 0, 102);
            lblTenUngDung.ImageAlign = ContentAlignment.TopLeft;
            lblTenUngDung.Location = new Point(70, 16);
            lblTenUngDung.Name = "lblTenUngDung";
            lblTenUngDung.Size = new Size(135, 25);
            lblTenUngDung.TabIndex = 4;
            lblTenUngDung.Text = "TLU PARKING";
            lblTenUngDung.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ptbLogo
            // 
            ptbLogo.BackColor = Color.White;
            ptbLogo.ErrorImage = null;
            ptbLogo.Image = (Image)resources.GetObject("ptbLogo.Image");
            ptbLogo.Location = new Point(22, 18);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Size = new Size(32, 32);
            ptbLogo.TabIndex = 3;
            ptbLogo.TabStop = false;
            ptbLogo.WaitOnLoad = true;
            // 
            // lblTieuDeVe
            // 
            lblTieuDeVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDeVe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeVe.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeVe.Location = new Point(20, 65);
            lblTieuDeVe.Name = "lblTieuDeVe";
            lblTieuDeVe.Size = new Size(328, 30);
            lblTieuDeVe.TabIndex = 1;
            lblTieuDeVe.Text = "VÉ GỬI XE";
            lblTieuDeVe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblVeMaVe
            // 
            lblVeMaVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVeMaVe.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVeMaVe.ForeColor = Color.FromArgb(6, 35, 164);
            lblVeMaVe.Location = new Point(20, 94);
            lblVeMaVe.Name = "lblVeMaVe";
            lblVeMaVe.Size = new Size(328, 40);
            lblVeMaVe.TabIndex = 2;
            lblVeMaVe.Text = "VE----";
            lblVeMaVe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLineChiTietVe
            // 
            pnlLineChiTietVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLineChiTietVe.BackColor = Color.FromArgb(148, 163, 184);
            pnlLineChiTietVe.Location = new Point(20, 138);
            pnlLineChiTietVe.Name = "pnlLineChiTietVe";
            pnlLineChiTietVe.Size = new Size(328, 1);
            pnlLineChiTietVe.TabIndex = 3;
            // 
            // lblVeBienSoTitle
            // 
            lblVeBienSoTitle.AutoSize = true;
            lblVeBienSoTitle.BackColor = Color.Transparent;
            lblVeBienSoTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblVeBienSoTitle.Location = new Point(20, 150);
            lblVeBienSoTitle.Name = "lblVeBienSoTitle";
            lblVeBienSoTitle.Size = new Size(67, 17);
            lblVeBienSoTitle.TabIndex = 4;
            lblVeBienSoTitle.Text = "Biển số xe";
            // 
            // lblVeLoaiXeTitle
            // 
            lblVeLoaiXeTitle.AutoSize = true;
            lblVeLoaiXeTitle.BackColor = Color.Transparent;
            lblVeLoaiXeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblVeLoaiXeTitle.Location = new Point(20, 180);
            lblVeLoaiXeTitle.Name = "lblVeLoaiXeTitle";
            lblVeLoaiXeTitle.Size = new Size(49, 17);
            lblVeLoaiXeTitle.TabIndex = 5;
            lblVeLoaiXeTitle.Text = "Loại xe";
            // 
            // lblVeThoiGianTitle
            // 
            lblVeThoiGianTitle.AutoSize = true;
            lblVeThoiGianTitle.BackColor = Color.Transparent;
            lblVeThoiGianTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblVeThoiGianTitle.Location = new Point(20, 210);
            lblVeThoiGianTitle.Name = "lblVeThoiGianTitle";
            lblVeThoiGianTitle.Size = new Size(87, 17);
            lblVeThoiGianTitle.TabIndex = 6;
            lblVeThoiGianTitle.Text = "Thời gian vào";
            // 
            // lblVeDonGiaTitle
            // 
            lblVeDonGiaTitle.AutoSize = true;
            lblVeDonGiaTitle.BackColor = Color.Transparent;
            lblVeDonGiaTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblVeDonGiaTitle.Location = new Point(20, 240);
            lblVeDonGiaTitle.Name = "lblVeDonGiaTitle";
            lblVeDonGiaTitle.Size = new Size(54, 17);
            lblVeDonGiaTitle.TabIndex = 7;
            lblVeDonGiaTitle.Text = "Đơn giá";
            // 
            // lblVeBienSo
            // 
            lblVeBienSo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVeBienSo.BackColor = Color.Transparent;
            lblVeBienSo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVeBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            lblVeBienSo.Location = new Point(130, 147);
            lblVeBienSo.Name = "lblVeBienSo";
            lblVeBienSo.Size = new Size(218, 26);
            lblVeBienSo.TabIndex = 8;
            lblVeBienSo.Text = "--";
            lblVeBienSo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVeLoaiXe
            // 
            lblVeLoaiXe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVeLoaiXe.BackColor = Color.Transparent;
            lblVeLoaiXe.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVeLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblVeLoaiXe.Location = new Point(130, 177);
            lblVeLoaiXe.Name = "lblVeLoaiXe";
            lblVeLoaiXe.Size = new Size(218, 26);
            lblVeLoaiXe.TabIndex = 9;
            lblVeLoaiXe.Text = "--";
            lblVeLoaiXe.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVeThoiGianVao
            // 
            lblVeThoiGianVao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVeThoiGianVao.BackColor = Color.Transparent;
            lblVeThoiGianVao.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVeThoiGianVao.ForeColor = Color.FromArgb(0, 0, 102);
            lblVeThoiGianVao.Location = new Point(130, 207);
            lblVeThoiGianVao.Name = "lblVeThoiGianVao";
            lblVeThoiGianVao.Size = new Size(218, 26);
            lblVeThoiGianVao.TabIndex = 10;
            lblVeThoiGianVao.Text = "--";
            lblVeThoiGianVao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVeDonGia
            // 
            lblVeDonGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVeDonGia.BackColor = Color.Transparent;
            lblVeDonGia.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVeDonGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblVeDonGia.Location = new Point(130, 237);
            lblVeDonGia.Name = "lblVeDonGia";
            lblVeDonGia.Size = new Size(218, 26);
            lblVeDonGia.TabIndex = 11;
            lblVeDonGia.Text = "--";
            lblVeDonGia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTrangThaiVe
            // 
            lblTrangThaiVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTrangThaiVe.BackColor = Color.FromArgb(231, 237, 255);
            lblTrangThaiVe.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThaiVe.ForeColor = Color.FromArgb(6, 35, 164);
            lblTrangThaiVe.Location = new Point(20, 276);
            lblTrangThaiVe.Name = "lblTrangThaiVe";
            lblTrangThaiVe.Size = new Size(328, 28);
            lblTrangThaiVe.TabIndex = 12;
            lblTrangThaiVe.Text = "Xem trước vé gửi xe";
            lblTrangThaiVe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvXeVao);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 406);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 12, 16, 16);
            pnlDanhSach.Size = new Size(1000, 234);
            pnlDanhSach.TabIndex = 6;
            // 
            // dgvXeVao
            // 
            dgvXeVao.AllowUserToAddRows = false;
            dgvXeVao.AllowUserToDeleteRows = false;
            dgvXeVao.AllowUserToResizeColumns = false;
            dgvXeVao.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 245, 247);
            dgvXeVao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvXeVao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXeVao.BackgroundColor = Color.White;
            dgvXeVao.BorderStyle = BorderStyle.None;
            dgvXeVao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvXeVao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvXeVao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvXeVao.ColumnHeadersHeight = 40;
            dgvXeVao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvXeVao.Columns.AddRange(new DataGridViewColumn[] { colMaVe, colBienSo, colLoaiXe, colThoiGianVao, colDonGia, colTrangThai });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvXeVao.DefaultCellStyle = dataGridViewCellStyle6;
            dgvXeVao.Dock = DockStyle.Fill;
            dgvXeVao.EnableHeadersVisualStyles = false;
            dgvXeVao.GridColor = Color.FromArgb(229, 231, 235);
            dgvXeVao.Location = new Point(16, 52);
            dgvXeVao.MultiSelect = false;
            dgvXeVao.Name = "dgvXeVao";
            dgvXeVao.ReadOnly = true;
            dgvXeVao.RowHeadersVisible = false;
            dgvXeVao.RowTemplate.Height = 38;
            dgvXeVao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXeVao.Size = new Size(968, 166);
            dgvXeVao.TabIndex = 1;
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
            lblDanhSach.Text = "Danh sách xe vào gần đây";
            // 
            // colMaVe
            // 
            colMaVe.DataPropertyName = "MaVe";
            colMaVe.FillWeight = 70F;
            colMaVe.HeaderText = "Mã vé";
            colMaVe.Name = "colMaVe";
            colMaVe.ReadOnly = true;
            // 
            // colBienSo
            // 
            colBienSo.DataPropertyName = "BienSoXe";
            colBienSo.HeaderText = "Biển số xe";
            colBienSo.Name = "colBienSo";
            colBienSo.ReadOnly = true;
            // 
            // colLoaiXe
            // 
            colLoaiXe.DataPropertyName = "TenLoaiXe";
            colLoaiXe.FillWeight = 80F;
            colLoaiXe.HeaderText = "Loại xe";
            colLoaiXe.Name = "colLoaiXe";
            colLoaiXe.ReadOnly = true;
            // 
            // colThoiGianVao
            // 
            colThoiGianVao.DataPropertyName = "ThoiGianVao";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "dd/MM/yyyy HH:mm";
            colThoiGianVao.DefaultCellStyle = dataGridViewCellStyle3;
            colThoiGianVao.FillWeight = 150F;
            colThoiGianVao.HeaderText = "Thời gian vào";
            colThoiGianVao.Name = "colThoiGianVao";
            colThoiGianVao.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGiaGio";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "#,##0' VNĐ'";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle4;
            colDonGia.HeaderText = "Đơn giá / giờ";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle5;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // frmXeVao
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 680);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmXeVao";
            Padding = new Padding(20);
            Text = "Ghi nhận xe vào";
            tlpMain.ResumeLayout(false);
            tlpTiepNhan.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            pnlVeXe.ResumeLayout(false);
            pnlVeXe.PerformLayout();
            pnlChiTietVe.ResumeLayout(false);
            pnlChiTietVe.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXeVao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpTiepNhan;
        private Panel pnlThongTin;
        private Panel pnlLineThongTin;
        private Label lblThongTin;
        private TextBox txtBienSo;
        private Label lblBienSo;
        private ComboBox cboLoaiXe;
        private Label lblLoaiXe;
        private DateTimePicker dtpNgayApDung;
        private Label lblThoiGianVao;
        private Label lblDonGia;
        private TextBox txtMaVe;
        private Label lblMaVe;
        private TextBox txtThoiGianVao;
        private TextBox txtDonGia;
        private Button btnXacNhanXeVao;
        private Button btnLamMoi;
        private Panel pnlVeXe;
        private Label lblThongTinVe;
        private Panel pnlLineVe;
        private Panel pnlChiTietVe;
        private Panel pnlLogo;
        private Label lblMoTaUngDung;
        private Label lblTenUngDung;
        private PictureBox ptbLogo;
        private Label lblTieuDeVe;
        private Label lblVeMaVe;
        private Panel pnlLineChiTietVe;
        private Label lblVeBienSoTitle;
        private Label lblVeLoaiXeTitle;
        private Label lblVeThoiGianTitle;
        private Label lblVeDonGiaTitle;
        private Label lblVeBienSo;
        private Label lblVeLoaiXe;
        private Label lblVeThoiGianVao;
        private Label lblTrangThaiVe;
        private Label lblVeDonGia;
        private Panel pnlDanhSach;
        private DataGridView dgvXeVao;
        private Label lblDanhSach;
        private DataGridViewTextBoxColumn colMaVe;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colThoiGianVao;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}