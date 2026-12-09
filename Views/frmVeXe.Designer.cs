namespace ParkingManagementSystem.Views
{
    partial class frmVeXe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVeXe));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tlpMain = new TableLayoutPanel();
            tlpThongKe = new TableLayoutPanel();
            pnlTongVe = new Panel();
            pnlLineTongVe = new Panel();
            lblTongVeTitle = new Label();
            lblTongVe = new Label();
            lblDonViTongVe = new Label();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            pnlDangGui = new Panel();
            lblDonViDangGui = new Label();
            lblDangGui = new Label();
            lblDangGuiTitle = new Label();
            pnlLineDangGui = new Panel();
            pnlDaThanhToan = new Panel();
            lblDonViDaThanhToan = new Label();
            lblDaThanhToan = new Label();
            lblDaThanhToanTitle = new Label();
            pnlLineDaThanhToan = new Panel();
            pnlTimKiem = new Panel();
            lblTieuDeTimKiem = new Label();
            pnlLineTimKiem = new Panel();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            lblLoaiXe = new Label();
            lblTrangThai = new Label();
            lblTuNgay = new Label();
            lblDenNgay = new Label();
            lblSapXep = new Label();
            cboLoaiXe = new ComboBox();
            cboTrangThai = new ComboBox();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            chkLocTheoNgay = new CheckBox();
            cboSapXep = new ComboBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            pnlDanhSach = new Panel();
            pnlHeaderDanhSach = new Panel();
            lblDanhSach = new Label();
            btnXemChiTiet = new Button();
            dgvVeXe = new DataGridView();
            colMaVe = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colThoiGianVao = new DataGridViewTextBoxColumn();
            colThoiGianRa = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            tlpMain.SuspendLayout();
            tlpThongKe.SuspendLayout();
            pnlTongVe.SuspendLayout();
            panel1.SuspendLayout();
            pnlDangGui.SuspendLayout();
            pnlDaThanhToan.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            pnlHeaderDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVeXe).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpThongKe, 0, 0);
            tlpMain.Controls.Add(pnlTimKiem, 0, 1);
            tlpMain.Controls.Add(pnlDanhSach, 0, 2);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 23);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1000, 725);
            tlpMain.TabIndex = 0;
            // 
            // tlpThongKe
            // 
            tlpThongKe.ColumnCount = 3;
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpThongKe.Controls.Add(pnlDaThanhToan, 2, 0);
            tlpThongKe.Controls.Add(pnlDangGui, 1, 0);
            tlpThongKe.Controls.Add(pnlTongVe, 0, 0);
            tlpThongKe.Dock = DockStyle.Fill;
            tlpThongKe.Location = new Point(0, 0);
            tlpThongKe.Margin = new Padding(0, 0, 0, 16);
            tlpThongKe.Name = "tlpThongKe";
            tlpThongKe.RowCount = 1;
            tlpThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThongKe.Size = new Size(1000, 112);
            tlpThongKe.TabIndex = 0;
            // 
            // pnlTongVe
            // 
            pnlTongVe.BackColor = Color.White;
            pnlTongVe.Controls.Add(panel1);
            pnlTongVe.Controls.Add(lblDonViTongVe);
            pnlTongVe.Controls.Add(lblTongVe);
            pnlTongVe.Controls.Add(lblTongVeTitle);
            pnlTongVe.Controls.Add(pnlLineTongVe);
            pnlTongVe.Dock = DockStyle.Fill;
            pnlTongVe.Location = new Point(0, 0);
            pnlTongVe.Margin = new Padding(0, 0, 16, 0);
            pnlTongVe.Name = "pnlTongVe";
            pnlTongVe.Size = new Size(314, 112);
            pnlTongVe.TabIndex = 0;
            // 
            // pnlLineTongVe
            // 
            pnlLineTongVe.BackColor = Color.FromArgb(0, 0, 102);
            pnlLineTongVe.Dock = DockStyle.Top;
            pnlLineTongVe.Location = new Point(0, 0);
            pnlLineTongVe.Name = "pnlLineTongVe";
            pnlLineTongVe.Size = new Size(314, 4);
            pnlLineTongVe.TabIndex = 0;
            // 
            // lblTongVeTitle
            // 
            lblTongVeTitle.AutoSize = true;
            lblTongVeTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongVeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTongVeTitle.Location = new Point(16, 12);
            lblTongVeTitle.Name = "lblTongVeTitle";
            lblTongVeTitle.RightToLeft = RightToLeft.No;
            lblTongVeTitle.Size = new Size(81, 20);
            lblTongVeTitle.TabIndex = 1;
            lblTongVeTitle.Text = "Tổng số vé";
            // 
            // lblTongVe
            // 
            lblTongVe.AutoSize = true;
            lblTongVe.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongVe.ForeColor = Color.FromArgb(0, 0, 102);
            lblTongVe.Location = new Point(12, 32);
            lblTongVe.Name = "lblTongVe";
            lblTongVe.Size = new Size(40, 47);
            lblTongVe.TabIndex = 2;
            lblTongVe.Text = "0";
            // 
            // lblDonViTongVe
            // 
            lblDonViTongVe.AutoSize = true;
            lblDonViTongVe.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViTongVe.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViTongVe.Location = new Point(16, 82);
            lblDonViTongVe.Name = "lblDonViTongVe";
            lblDonViTongVe.Size = new Size(54, 15);
            lblDonViTongVe.TabIndex = 3;
            lblDonViTongVe.Text = "Vé gửi xe";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 4);
            panel1.Margin = new Padding(0, 0, 16, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 108);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(16, 82);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 3;
            label1.Text = "Vé gửi xe";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 102);
            label2.Location = new Point(12, 32);
            label2.Name = "label2";
            label2.Size = new Size(40, 47);
            label2.TabIndex = 2;
            label2.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(100, 116, 139);
            label3.Location = new Point(16, 12);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(81, 20);
            label3.TabIndex = 1;
            label3.Text = "Tổng số vé";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 0, 102);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(314, 4);
            panel2.TabIndex = 0;
            // 
            // pnlDangGui
            // 
            pnlDangGui.BackColor = Color.White;
            pnlDangGui.Controls.Add(lblDonViDangGui);
            pnlDangGui.Controls.Add(lblDangGui);
            pnlDangGui.Controls.Add(lblDangGuiTitle);
            pnlDangGui.Controls.Add(pnlLineDangGui);
            pnlDangGui.Dock = DockStyle.Fill;
            pnlDangGui.Location = new Point(330, 0);
            pnlDangGui.Margin = new Padding(0, 0, 16, 0);
            pnlDangGui.Name = "pnlDangGui";
            pnlDangGui.Size = new Size(314, 112);
            pnlDangGui.TabIndex = 5;
            // 
            // lblDonViDangGui
            // 
            lblDonViDangGui.AutoSize = true;
            lblDonViDangGui.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViDangGui.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViDangGui.Location = new Point(16, 82);
            lblDonViDangGui.Name = "lblDonViDangGui";
            lblDonViDangGui.Size = new Size(123, 15);
            lblDonViDangGui.TabIndex = 3;
            lblDonViDangGui.Text = "Phương tiện trong bãi";
            // 
            // lblDangGui
            // 
            lblDangGui.AutoSize = true;
            lblDangGui.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDangGui.ForeColor = Color.FromArgb(217, 119, 6);
            lblDangGui.Location = new Point(12, 32);
            lblDangGui.Name = "lblDangGui";
            lblDangGui.Size = new Size(40, 47);
            lblDangGui.TabIndex = 2;
            lblDangGui.Text = "0";
            // 
            // lblDangGuiTitle
            // 
            lblDangGuiTitle.AutoSize = true;
            lblDangGuiTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDangGuiTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDangGuiTitle.Location = new Point(16, 12);
            lblDangGuiTitle.Name = "lblDangGuiTitle";
            lblDangGuiTitle.RightToLeft = RightToLeft.No;
            lblDangGuiTitle.Size = new Size(71, 20);
            lblDangGuiTitle.TabIndex = 1;
            lblDangGuiTitle.Text = "Đang gửi";
            // 
            // pnlLineDangGui
            // 
            pnlLineDangGui.BackColor = Color.FromArgb(217, 119, 6);
            pnlLineDangGui.Dock = DockStyle.Top;
            pnlLineDangGui.Location = new Point(0, 0);
            pnlLineDangGui.Name = "pnlLineDangGui";
            pnlLineDangGui.Size = new Size(314, 4);
            pnlLineDangGui.TabIndex = 0;
            // 
            // pnlDaThanhToan
            // 
            pnlDaThanhToan.BackColor = Color.White;
            pnlDaThanhToan.Controls.Add(lblDonViDaThanhToan);
            pnlDaThanhToan.Controls.Add(lblDaThanhToan);
            pnlDaThanhToan.Controls.Add(lblDaThanhToanTitle);
            pnlDaThanhToan.Controls.Add(pnlLineDaThanhToan);
            pnlDaThanhToan.Dock = DockStyle.Fill;
            pnlDaThanhToan.Location = new Point(660, 0);
            pnlDaThanhToan.Margin = new Padding(0);
            pnlDaThanhToan.Name = "pnlDaThanhToan";
            pnlDaThanhToan.Size = new Size(340, 112);
            pnlDaThanhToan.TabIndex = 6;
            // 
            // lblDonViDaThanhToan
            // 
            lblDonViDaThanhToan.AutoSize = true;
            lblDonViDaThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViDaThanhToan.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViDaThanhToan.Location = new Point(16, 82);
            lblDonViDaThanhToan.Name = "lblDonViDaThanhToan";
            lblDonViDaThanhToan.Size = new Size(104, 15);
            lblDonViDaThanhToan.TabIndex = 3;
            lblDonViDaThanhToan.Text = "Giao dịch hoàn tất";
            // 
            // lblDaThanhToan
            // 
            lblDaThanhToan.AutoSize = true;
            lblDaThanhToan.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaThanhToan.ForeColor = Color.FromArgb(21, 128, 61);
            lblDaThanhToan.Location = new Point(12, 32);
            lblDaThanhToan.Name = "lblDaThanhToan";
            lblDaThanhToan.Size = new Size(40, 47);
            lblDaThanhToan.TabIndex = 2;
            lblDaThanhToan.Text = "0";
            // 
            // lblDaThanhToanTitle
            // 
            lblDaThanhToanTitle.AutoSize = true;
            lblDaThanhToanTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDaThanhToanTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDaThanhToanTitle.Location = new Point(16, 12);
            lblDaThanhToanTitle.Name = "lblDaThanhToanTitle";
            lblDaThanhToanTitle.RightToLeft = RightToLeft.No;
            lblDaThanhToanTitle.Size = new Size(103, 20);
            lblDaThanhToanTitle.TabIndex = 1;
            lblDaThanhToanTitle.Text = "Đã thanh toán";
            // 
            // pnlLineDaThanhToan
            // 
            pnlLineDaThanhToan.BackColor = Color.FromArgb(21, 128, 61);
            pnlLineDaThanhToan.Dock = DockStyle.Top;
            pnlLineDaThanhToan.Location = new Point(0, 0);
            pnlLineDaThanhToan.Name = "pnlLineDaThanhToan";
            pnlLineDaThanhToan.Size = new Size(340, 4);
            pnlLineDaThanhToan.TabIndex = 0;
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.BackColor = Color.White;
            pnlTimKiem.Controls.Add(btnLamMoi);
            pnlTimKiem.Controls.Add(btnTimKiem);
            pnlTimKiem.Controls.Add(cboSapXep);
            pnlTimKiem.Controls.Add(chkLocTheoNgay);
            pnlTimKiem.Controls.Add(dtpDenNgay);
            pnlTimKiem.Controls.Add(dtpTuNgay);
            pnlTimKiem.Controls.Add(cboTrangThai);
            pnlTimKiem.Controls.Add(cboLoaiXe);
            pnlTimKiem.Controls.Add(lblSapXep);
            pnlTimKiem.Controls.Add(lblDenNgay);
            pnlTimKiem.Controls.Add(lblTuNgay);
            pnlTimKiem.Controls.Add(lblTrangThai);
            pnlTimKiem.Controls.Add(lblLoaiXe);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(lblTimKiem);
            pnlTimKiem.Controls.Add(lblTieuDeTimKiem);
            pnlTimKiem.Controls.Add(pnlLineTimKiem);
            pnlTimKiem.Dock = DockStyle.Fill;
            pnlTimKiem.Location = new Point(0, 128);
            pnlTimKiem.Margin = new Padding(0, 0, 0, 16);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1000, 170);
            pnlTimKiem.TabIndex = 1;
            // 
            // lblTieuDeTimKiem
            // 
            lblTieuDeTimKiem.AutoSize = true;
            lblTieuDeTimKiem.BackColor = Color.Transparent;
            lblTieuDeTimKiem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeTimKiem.Location = new Point(20, 10);
            lblTieuDeTimKiem.Name = "lblTieuDeTimKiem";
            lblTieuDeTimKiem.Size = new Size(200, 25);
            lblTieuDeTimKiem.TabIndex = 3;
            lblTieuDeTimKiem.Text = "Tìm kiếm và lọc vé xe";
            // 
            // pnlLineTimKiem
            // 
            pnlLineTimKiem.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineTimKiem.Location = new Point(0, 0);
            pnlLineTimKiem.Name = "pnlLineTimKiem";
            pnlLineTimKiem.Size = new Size(4, 36);
            pnlLineTimKiem.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = Color.White;
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.CharacterCasing = CharacterCasing.Upper;
            txtTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            txtTimKiem.Location = new Point(20, 65);
            txtTimKiem.MaxLength = 30;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã vé hoặc biển số...";
            txtTimKiem.Size = new Size(240, 29);
            txtTimKiem.TabIndex = 0;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTimKiem.Location = new Point(20, 43);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(116, 17);
            lblTimKiem.TabIndex = 5;
            lblTimKiem.Text = "Mã vé / Biển số xe";
            // 
            // lblLoaiXe
            // 
            lblLoaiXe.AutoSize = true;
            lblLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblLoaiXe.Location = new Point(274, 43);
            lblLoaiXe.Name = "lblLoaiXe";
            lblLoaiXe.Size = new Size(49, 17);
            lblLoaiXe.TabIndex = 6;
            lblLoaiXe.Text = "Loại xe";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.ForeColor = Color.FromArgb(0, 0, 102);
            lblTrangThai.Location = new Point(438, 43);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(66, 17);
            lblTrangThai.TabIndex = 7;
            lblTrangThai.Text = "Trạng thái";
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.ForeColor = Color.FromArgb(0, 0, 102);
            lblTuNgay.Location = new Point(622, 43);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(55, 17);
            lblTuNgay.TabIndex = 8;
            lblTuNgay.Text = "Từ ngày";
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.ForeColor = Color.FromArgb(0, 0, 102);
            lblDenNgay.Location = new Point(806, 43);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(63, 17);
            lblDenNgay.TabIndex = 9;
            lblDenNgay.Text = "Đến ngày";
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.ForeColor = Color.FromArgb(0, 0, 102);
            lblSapXep.Location = new Point(274, 101);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(55, 17);
            lblSapXep.TabIndex = 10;
            lblSapXep.Text = "Sắp xếp";
            // 
            // cboLoaiXe
            // 
            cboLoaiXe.BackColor = Color.White;
            cboLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            cboLoaiXe.FormattingEnabled = true;
            cboLoaiXe.Location = new Point(274, 65);
            cboLoaiXe.Name = "cboLoaiXe";
            cboLoaiXe.Size = new Size(150, 29);
            cboLoaiXe.TabIndex = 1;
            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = Color.White;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTrangThai.ForeColor = Color.FromArgb(0, 0, 102);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "", "Đang gửi", "", "Đã thanh toán" });
            cboTrangThai.Location = new Point(438, 65);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(170, 29);
            cboTrangThai.TabIndex = 2;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(622, 65);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(170, 29);
            dtpTuNgay.TabIndex = 3;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(806, 65);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(174, 29);
            dtpDenNgay.TabIndex = 4;
            // 
            // chkLocTheoNgay
            // 
            chkLocTheoNgay.AutoSize = true;
            chkLocTheoNgay.BackColor = Color.Transparent;
            chkLocTheoNgay.Cursor = Cursors.Hand;
            chkLocTheoNgay.ForeColor = Color.FromArgb(0, 0, 102);
            chkLocTheoNgay.Location = new Point(20, 121);
            chkLocTheoNgay.Name = "chkLocTheoNgay";
            chkLocTheoNgay.Size = new Size(134, 21);
            chkLocTheoNgay.TabIndex = 5;
            chkLocTheoNgay.Text = "Lọc theo ngày vào";
            chkLocTheoNgay.UseVisualStyleBackColor = false;
            // 
            // cboSapXep
            // 
            cboSapXep.BackColor = Color.White;
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSapXep.ForeColor = Color.FromArgb(0, 0, 102);
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Items.AddRange(new object[] { "Thời gian vào mới nhất", "", "Thời gian vào cũ nhất", "", "Thành tiền tăng dần", "", "Thành tiền giảm dần", "", "Biển số tăng dần", "", "Biển số giảm dần" });
            cboSapXep.Location = new Point(274, 123);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(270, 29);
            cboSapXep.TabIndex = 6;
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
            btnTimKiem.Location = new Point(708, 119);
            btnTimKiem.Margin = new Padding(0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(15, 0, 0, 0);
            btnTimKiem.Size = new Size(128, 34);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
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
            btnLamMoi.Location = new Point(852, 119);
            btnLamMoi.Margin = new Padding(0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Padding = new Padding(10, 0, 0, 0);
            btnLamMoi.Size = new Size(128, 34);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvVeXe);
            pnlDanhSach.Controls.Add(pnlHeaderDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 314);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 10, 16, 16);
            pnlDanhSach.Size = new Size(1000, 411);
            pnlDanhSach.TabIndex = 2;
            // 
            // pnlHeaderDanhSach
            // 
            pnlHeaderDanhSach.Controls.Add(btnXemChiTiet);
            pnlHeaderDanhSach.Controls.Add(lblDanhSach);
            pnlHeaderDanhSach.Dock = DockStyle.Top;
            pnlHeaderDanhSach.Location = new Point(16, 10);
            pnlHeaderDanhSach.Name = "pnlHeaderDanhSach";
            pnlHeaderDanhSach.Size = new Size(968, 45);
            pnlHeaderDanhSach.TabIndex = 0;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDanhSach.ForeColor = Color.FromArgb(0, 0, 102);
            lblDanhSach.Location = new Point(4, 6);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(153, 25);
            lblDanhSach.TabIndex = 0;
            lblDanhSach.Text = "Danh sách vé xe";
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXemChiTiet.BackColor = Color.FromArgb(6, 35, 164);
            btnXemChiTiet.Cursor = Cursors.Hand;
            btnXemChiTiet.FlatAppearance.BorderSize = 0;
            btnXemChiTiet.FlatStyle = FlatStyle.Flat;
            btnXemChiTiet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXemChiTiet.ForeColor = Color.White;
            btnXemChiTiet.Image = (Image)resources.GetObject("btnXemChiTiet.Image");
            btnXemChiTiet.Location = new Point(816, 0);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Padding = new Padding(12, 0, 0, 0);
            btnXemChiTiet.Size = new Size(148, 32);
            btnXemChiTiet.TabIndex = 1;
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXemChiTiet.UseVisualStyleBackColor = false;
            // 
            // dgvVeXe
            // 
            dgvVeXe.AllowUserToAddRows = false;
            dgvVeXe.AllowUserToDeleteRows = false;
            dgvVeXe.AllowUserToResizeColumns = false;
            dgvVeXe.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 245, 247);
            dgvVeXe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvVeXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVeXe.BackgroundColor = Color.White;
            dgvVeXe.BorderStyle = BorderStyle.None;
            dgvVeXe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVeXe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvVeXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvVeXe.ColumnHeadersHeight = 40;
            dgvVeXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVeXe.Columns.AddRange(new DataGridViewColumn[] { colMaVe, colBienSo, colLoaiXe, colThoiGianVao, colThoiGianRa, colThanhTien, colTrangThai });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvVeXe.DefaultCellStyle = dataGridViewCellStyle7;
            dgvVeXe.Dock = DockStyle.Fill;
            dgvVeXe.EnableHeadersVisualStyles = false;
            dgvVeXe.GridColor = Color.FromArgb(229, 231, 235);
            dgvVeXe.Location = new Point(16, 55);
            dgvVeXe.MultiSelect = false;
            dgvVeXe.Name = "dgvVeXe";
            dgvVeXe.ReadOnly = true;
            dgvVeXe.RowHeadersVisible = false;
            dgvVeXe.RowTemplate.Height = 38;
            dgvVeXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeXe.Size = new Size(968, 340);
            dgvVeXe.TabIndex = 2;
            // 
            // colMaVe
            // 
            colMaVe.DataPropertyName = "MaVe";
            colMaVe.FillWeight = 75F;
            colMaVe.HeaderText = "Mã vé";
            colMaVe.Name = "colMaVe";
            colMaVe.ReadOnly = true;
            // 
            // colBienSo
            // 
            colBienSo.DataPropertyName = "BienSoXe";
            colBienSo.FillWeight = 95F;
            colBienSo.HeaderText = "Biển số xe";
            colBienSo.Name = "colBienSo";
            colBienSo.ReadOnly = true;
            // 
            // colLoaiXe
            // 
            colLoaiXe.DataPropertyName = "TenLoaiXe";
            colLoaiXe.FillWeight = 70F;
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
            colThoiGianVao.FillWeight = 135F;
            colThoiGianVao.HeaderText = "Thời gian vào";
            colThoiGianVao.Name = "colThoiGianVao";
            colThoiGianVao.ReadOnly = true;
            // 
            // colThoiGianRa
            // 
            colThoiGianRa.DataPropertyName = "ThoiGianRa";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm";
            colThoiGianRa.DefaultCellStyle = dataGridViewCellStyle4;
            colThoiGianRa.FillWeight = 135F;
            colThoiGianRa.HeaderText = "Thời gian ra";
            colThoiGianRa.Name = "colThoiGianRa";
            colThoiGianRa.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "#,##0' VNĐ'";
            dataGridViewCellStyle5.NullValue = "--";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle5;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.NullValue = "--";
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle6;
            colTrangThai.FillWeight = 110F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // frmVeXe
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 771);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmVeXe";
            Padding = new Padding(20, 23, 20, 23);
            Text = "Quản lý vé xe";
            tlpMain.ResumeLayout(false);
            tlpThongKe.ResumeLayout(false);
            pnlTongVe.ResumeLayout(false);
            pnlTongVe.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlDangGui.ResumeLayout(false);
            pnlDangGui.PerformLayout();
            pnlDaThanhToan.ResumeLayout(false);
            pnlDaThanhToan.PerformLayout();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            pnlDanhSach.ResumeLayout(false);
            pnlHeaderDanhSach.ResumeLayout(false);
            pnlHeaderDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVeXe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpThongKe;
        private Panel pnlTongVe;
        private Panel pnlLineTongVe;
        private Label lblTongVe;
        private Label lblTongVeTitle;
        private Label lblDonViTongVe;
        private Panel pnlDangGui;
        private Label lblDonViDangGui;
        private Label lblDangGui;
        private Label lblDangGuiTitle;
        private Panel pnlLineDangGui;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel2;
        private Panel pnlDaThanhToan;
        private Label lblDonViDaThanhToan;
        private Label lblDaThanhToan;
        private Label lblDaThanhToanTitle;
        private Panel pnlLineDaThanhToan;
        private Panel pnlTimKiem;
        private Label lblTieuDeTimKiem;
        private Panel pnlLineTimKiem;
        private TextBox txtTimKiem;
        private Label lblTimKiem;
        private Label lblLoaiXe;
        private Label lblTrangThai;
        private Label lblTuNgay;
        private Label lblDenNgay;
        private Label lblSapXep;
        private ComboBox cboLoaiXe;
        private ComboBox cboTrangThai;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private CheckBox chkLocTheoNgay;
        private ComboBox cboSapXep;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Panel pnlDanhSach;
        private Panel pnlHeaderDanhSach;
        private Label lblDanhSach;
        private Button btnXemChiTiet;
        private DataGridView dgvVeXe;
        private DataGridViewTextBoxColumn colMaVe;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colThoiGianVao;
        private DataGridViewTextBoxColumn colThoiGianRa;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}