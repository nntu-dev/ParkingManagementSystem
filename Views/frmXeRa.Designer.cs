namespace ParkingManagementSystem.Views
{
    partial class frmXeRa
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmXeRa));
            tlpMain = new TableLayoutPanel();
            pnlDanhSach = new Panel();
            dgvXeRa = new DataGridView();
            colMaVe = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colThoiGianRa = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            lblDanhSach = new Label();
            pnlThongTin = new Panel();
            btnTimKiem = new Button();
            cboTieuChi = new ComboBox();
            txtTimKiem = new TextBox();
            lblTuKhoa = new Label();
            lblTieuChi = new Label();
            lblTieuDeTimKiem = new Label();
            pnlLineTimKiem = new Panel();
            tlpThanhToan = new TableLayoutPanel();
            pnlThongTinVe = new Panel();
            pnlLine7 = new Panel();
            pnlLine6 = new Panel();
            pnlLine5 = new Panel();
            pnlLine4 = new Panel();
            pnlLine3 = new Panel();
            pnlLine2 = new Panel();
            pnlLine1 = new Panel();
            lblThoiGianRa = new Label();
            lblDonGia = new Label();
            lblThoiGianGui = new Label();
            lblThoiGianVao = new Label();
            lblLoaiXe = new Label();
            lblBienSo = new Label();
            lblMaVe = new Label();
            lblLoaiXeTitle = new Label();
            lblDonGiaTitle = new Label();
            lblThoiGianGuiTitle = new Label();
            lblThoiGianRaTitle = new Label();
            lblBienSoTitle = new Label();
            lblThoiGianVaoTitle = new Label();
            lblMaVeTitle = new Label();
            lblTrangThaiVe = new Label();
            lblThongTinVe = new Label();
            pnlLineThongTinVe = new Panel();
            pnlThanhToan = new Panel();
            btnLamMoi = new Button();
            btnThanhToan = new Button();
            pnlTongTien = new Panel();
            lblTongTien = new Label();
            lblTongTienTitle = new Label();
            lblDonGiaThanhToan = new Label();
            lblSoGioTinhPhi = new Label();
            lblDonGiaThanhToanTitle = new Label();
            lblSoGioTitle = new Label();
            lblThongTinThanhToan = new Label();
            pnlLineThanhToan = new Panel();
            tlpMain.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXeRa).BeginInit();
            pnlThongTin.SuspendLayout();
            tlpThanhToan.SuspendLayout();
            pnlThongTinVe.SuspendLayout();
            pnlThanhToan.SuspendLayout();
            pnlTongTien.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlDanhSach, 0, 2);
            tlpMain.Controls.Add(pnlThongTin, 0, 0);
            tlpMain.Controls.Add(tlpThanhToan, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 20);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 370F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1000, 640);
            tlpMain.TabIndex = 0;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvXeRa);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 490);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 12, 16, 16);
            pnlDanhSach.Size = new Size(1000, 150);
            pnlDanhSach.TabIndex = 5;
            // 
            // dgvXeRa
            // 
            dgvXeRa.AllowUserToAddRows = false;
            dgvXeRa.AllowUserToDeleteRows = false;
            dgvXeRa.AllowUserToResizeColumns = false;
            dgvXeRa.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(245, 245, 247);
            dgvXeRa.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvXeRa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXeRa.BackgroundColor = Color.White;
            dgvXeRa.BorderStyle = BorderStyle.None;
            dgvXeRa.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvXeRa.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvXeRa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvXeRa.ColumnHeadersHeight = 40;
            dgvXeRa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvXeRa.Columns.AddRange(new DataGridViewColumn[] { colMaVe, colBienSo, colLoaiXe, colThoiGianRa, colThanhTien, colTrangThai });
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvXeRa.DefaultCellStyle = dataGridViewCellStyle12;
            dgvXeRa.Dock = DockStyle.Fill;
            dgvXeRa.EnableHeadersVisualStyles = false;
            dgvXeRa.GridColor = Color.FromArgb(229, 231, 235);
            dgvXeRa.Location = new Point(16, 45);
            dgvXeRa.MultiSelect = false;
            dgvXeRa.Name = "dgvXeRa";
            dgvXeRa.ReadOnly = true;
            dgvXeRa.RowHeadersVisible = false;
            dgvXeRa.RowTemplate.Height = 38;
            dgvXeRa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXeRa.Size = new Size(968, 89);
            dgvXeRa.TabIndex = 1;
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
            // colThoiGianRa
            // 
            colThoiGianRa.DataPropertyName = "ThoiGianRa";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.Format = "dd/MM/yyyy HH:mm";
            colThoiGianRa.DefaultCellStyle = dataGridViewCellStyle9;
            colThoiGianRa.FillWeight = 150F;
            colThoiGianRa.HeaderText = "Thời gian ra";
            colThoiGianRa.Name = "colThoiGianRa";
            colThoiGianRa.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "#,##0' VNĐ'";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle10;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle11;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // lblDanhSach
            // 
            lblDanhSach.Dock = DockStyle.Top;
            lblDanhSach.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDanhSach.ForeColor = Color.FromArgb(0, 0, 102);
            lblDanhSach.Location = new Point(16, 12);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(968, 33);
            lblDanhSach.TabIndex = 0;
            lblDanhSach.Text = "Danh sách xe ra gần đây";
            lblDanhSach.Click += lblDanhSach_Click;
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(btnTimKiem);
            pnlThongTin.Controls.Add(cboTieuChi);
            pnlThongTin.Controls.Add(txtTimKiem);
            pnlThongTin.Controls.Add(lblTuKhoa);
            pnlThongTin.Controls.Add(lblTieuChi);
            pnlThongTin.Controls.Add(lblTieuDeTimKiem);
            pnlThongTin.Controls.Add(pnlLineTimKiem);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Margin = new Padding(0, 0, 0, 10);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1000, 110);
            pnlThongTin.TabIndex = 1;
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
            btnTimKiem.Location = new Point(846, 64);
            btnTimKiem.Margin = new Padding(0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(15, 0, 0, 0);
            btnTimKiem.Size = new Size(134, 34);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // cboTieuChi
            // 
            cboTieuChi.BackColor = Color.White;
            cboTieuChi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTieuChi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTieuChi.ForeColor = Color.FromArgb(0, 0, 102);
            cboTieuChi.FormattingEnabled = true;
            cboTieuChi.Items.AddRange(new object[] { "Theo mã vé", "", "Theo biển số xe" });
            cboTieuChi.Location = new Point(20, 66);
            cboTieuChi.Name = "cboTieuChi";
            cboTieuChi.Size = new Size(250, 29);
            cboTieuChi.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = Color.White;
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.CharacterCasing = CharacterCasing.Upper;
            txtTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            txtTimKiem.Location = new Point(290, 66);
            txtTimKiem.MaxLength = 30;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(540, 29);
            txtTimKiem.TabIndex = 1;
            // 
            // lblTuKhoa
            // 
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.ForeColor = Color.FromArgb(0, 0, 102);
            lblTuKhoa.Location = new Point(290, 44);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(140, 17);
            lblTuKhoa.TabIndex = 3;
            lblTuKhoa.Text = "Mã vé hoặc biển số xe";
            // 
            // lblTieuChi
            // 
            lblTieuChi.AutoSize = true;
            lblTieuChi.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuChi.Location = new Point(20, 44);
            lblTieuChi.Name = "lblTieuChi";
            lblTieuChi.Size = new Size(69, 17);
            lblTieuChi.TabIndex = 2;
            lblTieuChi.Text = "Mã loại xe";
            // 
            // lblTieuDeTimKiem
            // 
            lblTieuDeTimKiem.AutoSize = true;
            lblTieuDeTimKiem.BackColor = Color.Transparent;
            lblTieuDeTimKiem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeTimKiem.Location = new Point(20, 10);
            lblTieuDeTimKiem.Name = "lblTieuDeTimKiem";
            lblTieuDeTimKiem.Size = new Size(165, 25);
            lblTieuDeTimKiem.TabIndex = 1;
            lblTieuDeTimKiem.Text = "Tra cứu vé gửi xe";
            // 
            // pnlLineTimKiem
            // 
            pnlLineTimKiem.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineTimKiem.Location = new Point(0, 0);
            pnlLineTimKiem.Name = "pnlLineTimKiem";
            pnlLineTimKiem.Size = new Size(4, 36);
            pnlLineTimKiem.TabIndex = 0;
            // 
            // tlpThanhToan
            // 
            tlpThanhToan.ColumnCount = 2;
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58.4F));
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.6F));
            tlpThanhToan.Controls.Add(pnlThongTinVe, 0, 0);
            tlpThanhToan.Controls.Add(pnlThanhToan, 1, 0);
            tlpThanhToan.Dock = DockStyle.Fill;
            tlpThanhToan.Location = new Point(0, 120);
            tlpThanhToan.Margin = new Padding(0, 0, 0, 10);
            tlpThanhToan.Name = "tlpThanhToan";
            tlpThanhToan.RowCount = 1;
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThanhToan.Size = new Size(1000, 360);
            tlpThanhToan.TabIndex = 0;
            // 
            // pnlThongTinVe
            // 
            pnlThongTinVe.BackColor = Color.White;
            pnlThongTinVe.Controls.Add(pnlLine7);
            pnlThongTinVe.Controls.Add(pnlLine6);
            pnlThongTinVe.Controls.Add(pnlLine5);
            pnlThongTinVe.Controls.Add(pnlLine4);
            pnlThongTinVe.Controls.Add(pnlLine3);
            pnlThongTinVe.Controls.Add(pnlLine2);
            pnlThongTinVe.Controls.Add(pnlLine1);
            pnlThongTinVe.Controls.Add(lblThoiGianRa);
            pnlThongTinVe.Controls.Add(lblDonGia);
            pnlThongTinVe.Controls.Add(lblThoiGianGui);
            pnlThongTinVe.Controls.Add(lblThoiGianVao);
            pnlThongTinVe.Controls.Add(lblLoaiXe);
            pnlThongTinVe.Controls.Add(lblBienSo);
            pnlThongTinVe.Controls.Add(lblMaVe);
            pnlThongTinVe.Controls.Add(lblLoaiXeTitle);
            pnlThongTinVe.Controls.Add(lblDonGiaTitle);
            pnlThongTinVe.Controls.Add(lblThoiGianGuiTitle);
            pnlThongTinVe.Controls.Add(lblThoiGianRaTitle);
            pnlThongTinVe.Controls.Add(lblBienSoTitle);
            pnlThongTinVe.Controls.Add(lblThoiGianVaoTitle);
            pnlThongTinVe.Controls.Add(lblMaVeTitle);
            pnlThongTinVe.Controls.Add(lblTrangThaiVe);
            pnlThongTinVe.Controls.Add(lblThongTinVe);
            pnlThongTinVe.Controls.Add(pnlLineThongTinVe);
            pnlThongTinVe.Dock = DockStyle.Fill;
            pnlThongTinVe.Location = new Point(0, 0);
            pnlThongTinVe.Margin = new Padding(0, 0, 16, 0);
            pnlThongTinVe.Name = "pnlThongTinVe";
            pnlThongTinVe.Size = new Size(568, 360);
            pnlThongTinVe.TabIndex = 0;
            // 
            // pnlLine7
            // 
            pnlLine7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine7.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine7.Location = new Point(20, 336);
            pnlLine7.Name = "pnlLine7";
            pnlLine7.Size = new Size(528, 1);
            pnlLine7.TabIndex = 21;
            // 
            // pnlLine6
            // 
            pnlLine6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine6.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine6.Location = new Point(20, 294);
            pnlLine6.Name = "pnlLine6";
            pnlLine6.Size = new Size(528, 1);
            pnlLine6.TabIndex = 20;
            // 
            // pnlLine5
            // 
            pnlLine5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine5.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine5.Location = new Point(20, 252);
            pnlLine5.Name = "pnlLine5";
            pnlLine5.Size = new Size(528, 1);
            pnlLine5.TabIndex = 20;
            // 
            // pnlLine4
            // 
            pnlLine4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine4.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine4.Location = new Point(20, 210);
            pnlLine4.Name = "pnlLine4";
            pnlLine4.Size = new Size(528, 1);
            pnlLine4.TabIndex = 20;
            // 
            // pnlLine3
            // 
            pnlLine3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine3.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine3.Location = new Point(20, 168);
            pnlLine3.Name = "pnlLine3";
            pnlLine3.Size = new Size(528, 1);
            pnlLine3.TabIndex = 20;
            // 
            // pnlLine2
            // 
            pnlLine2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine2.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine2.Location = new Point(20, 126);
            pnlLine2.Name = "pnlLine2";
            pnlLine2.Size = new Size(528, 1);
            pnlLine2.TabIndex = 20;
            // 
            // pnlLine1
            // 
            pnlLine1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLine1.BackColor = Color.FromArgb(229, 231, 235);
            pnlLine1.Location = new Point(20, 84);
            pnlLine1.Name = "pnlLine1";
            pnlLine1.Size = new Size(528, 1);
            pnlLine1.TabIndex = 19;
            // 
            // lblThoiGianRa
            // 
            lblThoiGianRa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThoiGianRa.BackColor = Color.Transparent;
            lblThoiGianRa.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThoiGianRa.ForeColor = Color.FromArgb(0, 0, 102);
            lblThoiGianRa.Location = new Point(240, 218);
            lblThoiGianRa.Name = "lblThoiGianRa";
            lblThoiGianRa.Size = new Size(308, 30);
            lblThoiGianRa.TabIndex = 18;
            lblThoiGianRa.Text = "--";
            lblThoiGianRa.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDonGia
            // 
            lblDonGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDonGia.BackColor = Color.Transparent;
            lblDonGia.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonGia.ForeColor = Color.FromArgb(0, 0, 102);
            lblDonGia.Location = new Point(240, 302);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(308, 30);
            lblDonGia.TabIndex = 17;
            lblDonGia.Text = "--";
            lblDonGia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblThoiGianGui
            // 
            lblThoiGianGui.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThoiGianGui.BackColor = Color.Transparent;
            lblThoiGianGui.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThoiGianGui.ForeColor = Color.FromArgb(0, 0, 102);
            lblThoiGianGui.Location = new Point(240, 260);
            lblThoiGianGui.Name = "lblThoiGianGui";
            lblThoiGianGui.Size = new Size(308, 30);
            lblThoiGianGui.TabIndex = 16;
            lblThoiGianGui.Text = "--";
            lblThoiGianGui.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblThoiGianVao
            // 
            lblThoiGianVao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThoiGianVao.BackColor = Color.Transparent;
            lblThoiGianVao.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThoiGianVao.ForeColor = Color.FromArgb(0, 0, 102);
            lblThoiGianVao.Location = new Point(240, 176);
            lblThoiGianVao.Name = "lblThoiGianVao";
            lblThoiGianVao.Size = new Size(308, 30);
            lblThoiGianVao.TabIndex = 15;
            lblThoiGianVao.Text = "--";
            lblThoiGianVao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLoaiXe
            // 
            lblLoaiXe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLoaiXe.BackColor = Color.Transparent;
            lblLoaiXe.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLoaiXe.Location = new Point(240, 134);
            lblLoaiXe.Name = "lblLoaiXe";
            lblLoaiXe.Size = new Size(308, 30);
            lblLoaiXe.TabIndex = 14;
            lblLoaiXe.Text = "--";
            lblLoaiXe.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBienSo
            // 
            lblBienSo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBienSo.BackColor = Color.Transparent;
            lblBienSo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienSo.ForeColor = Color.FromArgb(0, 0, 102);
            lblBienSo.Location = new Point(240, 92);
            lblBienSo.Name = "lblBienSo";
            lblBienSo.Size = new Size(308, 30);
            lblBienSo.TabIndex = 13;
            lblBienSo.Text = "--";
            lblBienSo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMaVe
            // 
            lblMaVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMaVe.BackColor = Color.Transparent;
            lblMaVe.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaVe.ForeColor = Color.FromArgb(0, 0, 102);
            lblMaVe.Location = new Point(240, 50);
            lblMaVe.Name = "lblMaVe";
            lblMaVe.Size = new Size(308, 30);
            lblMaVe.TabIndex = 12;
            lblMaVe.Text = "--";
            lblMaVe.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLoaiXeTitle
            // 
            lblLoaiXeTitle.AutoSize = true;
            lblLoaiXeTitle.BackColor = Color.Transparent;
            lblLoaiXeTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoaiXeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLoaiXeTitle.Location = new Point(20, 139);
            lblLoaiXeTitle.Name = "lblLoaiXeTitle";
            lblLoaiXeTitle.Size = new Size(122, 20);
            lblLoaiXeTitle.TabIndex = 11;
            lblLoaiXeTitle.Text = "Loại phương tiện";
            // 
            // lblDonGiaTitle
            // 
            lblDonGiaTitle.AutoSize = true;
            lblDonGiaTitle.BackColor = Color.Transparent;
            lblDonGiaTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonGiaTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonGiaTitle.Location = new Point(20, 307);
            lblDonGiaTitle.Name = "lblDonGiaTitle";
            lblDonGiaTitle.Size = new Size(98, 20);
            lblDonGiaTitle.TabIndex = 10;
            lblDonGiaTitle.Text = "Đơn giá / giờ";
            // 
            // lblThoiGianGuiTitle
            // 
            lblThoiGianGuiTitle.AutoSize = true;
            lblThoiGianGuiTitle.BackColor = Color.Transparent;
            lblThoiGianGuiTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThoiGianGuiTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblThoiGianGuiTitle.Location = new Point(20, 265);
            lblThoiGianGuiTitle.Name = "lblThoiGianGuiTitle";
            lblThoiGianGuiTitle.Size = new Size(147, 20);
            lblThoiGianGuiTitle.TabIndex = 9;
            lblThoiGianGuiTitle.Text = "Thời gian gửi thực tế";
            // 
            // lblThoiGianRaTitle
            // 
            lblThoiGianRaTitle.AutoSize = true;
            lblThoiGianRaTitle.BackColor = Color.Transparent;
            lblThoiGianRaTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThoiGianRaTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblThoiGianRaTitle.Location = new Point(20, 223);
            lblThoiGianRaTitle.Name = "lblThoiGianRaTitle";
            lblThoiGianRaTitle.Size = new Size(141, 20);
            lblThoiGianRaTitle.TabIndex = 8;
            lblThoiGianRaTitle.Text = "Thời gian ra dự kiến";
            // 
            // lblBienSoTitle
            // 
            lblBienSoTitle.AutoSize = true;
            lblBienSoTitle.BackColor = Color.Transparent;
            lblBienSoTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienSoTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblBienSoTitle.Location = new Point(20, 97);
            lblBienSoTitle.Name = "lblBienSoTitle";
            lblBienSoTitle.Size = new Size(76, 20);
            lblBienSoTitle.TabIndex = 7;
            lblBienSoTitle.Text = "Biển số xe";
            // 
            // lblThoiGianVaoTitle
            // 
            lblThoiGianVaoTitle.AutoSize = true;
            lblThoiGianVaoTitle.BackColor = Color.Transparent;
            lblThoiGianVaoTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThoiGianVaoTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblThoiGianVaoTitle.Location = new Point(20, 181);
            lblThoiGianVaoTitle.Name = "lblThoiGianVaoTitle";
            lblThoiGianVaoTitle.Size = new Size(99, 20);
            lblThoiGianVaoTitle.TabIndex = 6;
            lblThoiGianVaoTitle.Text = "Thời gian vào";
            // 
            // lblMaVeTitle
            // 
            lblMaVeTitle.AutoSize = true;
            lblMaVeTitle.BackColor = Color.Transparent;
            lblMaVeTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaVeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblMaVeTitle.Location = new Point(20, 55);
            lblMaVeTitle.Name = "lblMaVeTitle";
            lblMaVeTitle.Size = new Size(68, 20);
            lblMaVeTitle.TabIndex = 5;
            lblMaVeTitle.Text = "Mã vé xe";
            // 
            // lblTrangThaiVe
            // 
            lblTrangThaiVe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiVe.BackColor = Color.FromArgb(231, 237, 255);
            lblTrangThaiVe.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThaiVe.ForeColor = Color.FromArgb(6, 35, 164);
            lblTrangThaiVe.Location = new Point(430, 11);
            lblTrangThaiVe.Name = "lblTrangThaiVe";
            lblTrangThaiVe.Size = new Size(118, 26);
            lblTrangThaiVe.TabIndex = 4;
            lblTrangThaiVe.Text = "CHƯA TRA CỨU";
            lblTrangThaiVe.TextAlign = ContentAlignment.MiddleCenter;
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
            lblThongTinVe.TabIndex = 3;
            lblThongTinVe.Text = "Thông tin vé gửi xe";
            // 
            // pnlLineThongTinVe
            // 
            pnlLineThongTinVe.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineThongTinVe.Location = new Point(0, 0);
            pnlLineThongTinVe.Name = "pnlLineThongTinVe";
            pnlLineThongTinVe.Size = new Size(4, 36);
            pnlLineThongTinVe.TabIndex = 2;
            // 
            // pnlThanhToan
            // 
            pnlThanhToan.BackColor = Color.White;
            pnlThanhToan.Controls.Add(btnLamMoi);
            pnlThanhToan.Controls.Add(btnThanhToan);
            pnlThanhToan.Controls.Add(pnlTongTien);
            pnlThanhToan.Controls.Add(lblDonGiaThanhToan);
            pnlThanhToan.Controls.Add(lblSoGioTinhPhi);
            pnlThanhToan.Controls.Add(lblDonGiaThanhToanTitle);
            pnlThanhToan.Controls.Add(lblSoGioTitle);
            pnlThanhToan.Controls.Add(lblThongTinThanhToan);
            pnlThanhToan.Controls.Add(pnlLineThanhToan);
            pnlThanhToan.Dock = DockStyle.Fill;
            pnlThanhToan.Location = new Point(584, 0);
            pnlThanhToan.Margin = new Padding(0);
            pnlThanhToan.Name = "pnlThanhToan";
            pnlThanhToan.Size = new Size(416, 360);
            pnlThanhToan.TabIndex = 1;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Image = (Image)resources.GetObject("btnLamMoi.Image");
            btnLamMoi.Location = new Point(20, 308);
            btnLamMoi.Margin = new Padding(0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Padding = new Padding(100, 0, 0, 0);
            btnLamMoi.Size = new Size(376, 36);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.FromArgb(21, 128, 61);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(20, 248);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(376, 48);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "XÁC NHẬN THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // pnlTongTien
            // 
            pnlTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTongTien.BackColor = Color.FromArgb(231, 237, 255);
            pnlTongTien.Controls.Add(lblTongTien);
            pnlTongTien.Controls.Add(lblTongTienTitle);
            pnlTongTien.Location = new Point(20, 123);
            pnlTongTien.Name = "pnlTongTien";
            pnlTongTien.Size = new Size(376, 109);
            pnlTongTien.TabIndex = 10;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTongTien.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.FromArgb(243, 36, 9);
            lblTongTien.Location = new Point(10, 39);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(356, 60);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "0 VNĐ";
            lblTongTien.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTongTienTitle
            // 
            lblTongTienTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTongTienTitle.AutoSize = true;
            lblTongTienTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTienTitle.ForeColor = Color.FromArgb(0, 0, 102);
            lblTongTienTitle.Location = new Point(87, 20);
            lblTongTienTitle.Name = "lblTongTienTitle";
            lblTongTienTitle.Size = new Size(194, 20);
            lblTongTienTitle.TabIndex = 0;
            lblTongTienTitle.Text = "TỔNG TIỀN THANH TOÁN";
            lblTongTienTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDonGiaThanhToan
            // 
            lblDonGiaThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDonGiaThanhToan.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonGiaThanhToan.ForeColor = Color.FromArgb(0, 0, 102);
            lblDonGiaThanhToan.Location = new Point(180, 82);
            lblDonGiaThanhToan.Name = "lblDonGiaThanhToan";
            lblDonGiaThanhToan.Size = new Size(216, 30);
            lblDonGiaThanhToan.TabIndex = 9;
            lblDonGiaThanhToan.Text = "0 VNĐ";
            lblDonGiaThanhToan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSoGioTinhPhi
            // 
            lblSoGioTinhPhi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSoGioTinhPhi.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoGioTinhPhi.ForeColor = Color.FromArgb(0, 0, 102);
            lblSoGioTinhPhi.Location = new Point(180, 47);
            lblSoGioTinhPhi.Name = "lblSoGioTinhPhi";
            lblSoGioTinhPhi.Size = new Size(216, 30);
            lblSoGioTinhPhi.TabIndex = 8;
            lblSoGioTinhPhi.Text = "0 giờ";
            lblSoGioTinhPhi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDonGiaThanhToanTitle
            // 
            lblDonGiaThanhToanTitle.AutoSize = true;
            lblDonGiaThanhToanTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonGiaThanhToanTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonGiaThanhToanTitle.Location = new Point(20, 87);
            lblDonGiaThanhToanTitle.Name = "lblDonGiaThanhToanTitle";
            lblDonGiaThanhToanTitle.Size = new Size(98, 20);
            lblDonGiaThanhToanTitle.TabIndex = 7;
            lblDonGiaThanhToanTitle.Text = "Đơn giá / giờ";
            // 
            // lblSoGioTitle
            // 
            lblSoGioTitle.AutoSize = true;
            lblSoGioTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoGioTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSoGioTitle.Location = new Point(20, 52);
            lblSoGioTitle.Name = "lblSoGioTitle";
            lblSoGioTitle.Size = new Size(106, 20);
            lblSoGioTitle.TabIndex = 6;
            lblSoGioTitle.Text = "Số giờ tính phí";
            // 
            // lblThongTinThanhToan
            // 
            lblThongTinThanhToan.AutoSize = true;
            lblThongTinThanhToan.BackColor = Color.Transparent;
            lblThongTinThanhToan.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTinThanhToan.ForeColor = Color.FromArgb(0, 0, 102);
            lblThongTinThanhToan.Location = new Point(20, 10);
            lblThongTinThanhToan.Name = "lblThongTinThanhToan";
            lblThongTinThanhToan.Size = new Size(201, 25);
            lblThongTinThanhToan.TabIndex = 5;
            lblThongTinThanhToan.Text = "Thông tin thanh toán";
            // 
            // pnlLineThanhToan
            // 
            pnlLineThanhToan.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineThanhToan.Location = new Point(0, 0);
            pnlLineThanhToan.Name = "pnlLineThanhToan";
            pnlLineThanhToan.Size = new Size(4, 36);
            pnlLineThanhToan.TabIndex = 4;
            // 
            // frmXeRa
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 680);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmXeRa";
            Padding = new Padding(20);
            Text = "Ghi nhận xe ra";
            tlpMain.ResumeLayout(false);
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXeRa).EndInit();
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            tlpThanhToan.ResumeLayout(false);
            pnlThongTinVe.ResumeLayout(false);
            pnlThongTinVe.PerformLayout();
            pnlThanhToan.ResumeLayout(false);
            pnlThanhToan.PerformLayout();
            pnlTongTien.ResumeLayout(false);
            pnlTongTien.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpThanhToan;
        private Panel pnlThongTin;
        private TextBox txtTimKiem;
        private Label lblTuKhoa;
        private Label lblTieuChi;
        private Label lblTieuDeTimKiem;
        private Panel pnlLineTimKiem;
        private ComboBox cboTieuChi;
        private Button btnTimKiem;
        private Panel pnlThongTinVe;
        private Label lblThongTinVe;
        private Panel pnlLineThongTinVe;
        private Label lblTrangThaiVe;
        private Label lblLoaiXeTitle;
        private Label lblDonGiaTitle;
        private Label lblThoiGianGuiTitle;
        private Label lblThoiGianRaTitle;
        private Label lblBienSoTitle;
        private Label lblThoiGianVaoTitle;
        private Label lblMaVeTitle;
        private Label lblMaVe;
        private Label lblThoiGianRa;
        private Label lblDonGia;
        private Label lblThoiGianGui;
        private Label lblThoiGianVao;
        private Label lblLoaiXe;
        private Label lblBienSo;
        private Panel pnlLine1;
        private Panel pnlLine6;
        private Panel pnlLine5;
        private Panel pnlLine4;
        private Panel pnlLine3;
        private Panel pnlLine2;
        private Panel pnlLine7;
        private Panel pnlThanhToan;
        private Label lblThongTinThanhToan;
        private Panel pnlLineThanhToan;
        private Label lblSoGioTitle;
        private Label lblDonGiaThanhToanTitle;
        private Label lblSoGioTinhPhi;
        private Label lblDonGiaThanhToan;
        private Panel pnlTongTien;
        private Label lblTongTienTitle;
        private Label lblTongTien;
        private Button btnThanhToan;
        private Button btnLamMoi;
        private Panel pnlDanhSach;
        private DataGridView dgvXeRa;
        private Label lblDanhSach;
        private DataGridViewTextBoxColumn colMaVe;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colThoiGianRa;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}