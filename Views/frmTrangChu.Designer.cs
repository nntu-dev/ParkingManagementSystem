namespace ParkingManagementSystem.Views
{
    partial class frmTrangChu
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tlpMain = new TableLayoutPanel();
            tlpThongKe = new TableLayoutPanel();
            pnlXeVao = new Panel();
            lblDonViSoXeVao = new Label();
            lblSoXeVao = new Label();
            lblTieuDeSoXeVao = new Label();
            pnlLineSoXeVao = new Panel();
            pnlXeDangGui = new Panel();
            lblDonViXeDangGui = new Label();
            lblSoXeDangGui = new Label();
            lblTieuDeXeDangGui = new Label();
            pnlLineXeDangGui = new Panel();
            pnlXeRa = new Panel();
            lblDonViSoXeRa = new Label();
            lblSoXeRa = new Label();
            lblTieuDeSoXeRa = new Label();
            pnlLineSoXeRa = new Panel();
            pnlDoanhThu = new Panel();
            lblDonViTongDoanhThu = new Label();
            lblTongDoanhThu = new Label();
            lblTieuDeTongDoanhThu = new Label();
            pnlLineTongDoanhThu = new Panel();
            ttlpThaoTac = new TableLayoutPanel();
            btnXeVao = new Button();
            btnXeRa = new Button();
            tlpChiTiet = new TableLayoutPanel();
            pnlDanhSachXe = new Panel();
            lblDanhSachXe = new Label();
            dgvXeDangGui = new DataGridView();
            colMaVe = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colLoaiXe = new DataGridViewTextBoxColumn();
            colThoiGianVao = new DataGridViewTextBoxColumn();
            pnlBieuDo = new Panel();
            lblTieuDeBieuDo = new Label();
            pnlChart = new Panel();
            tlpMain.SuspendLayout();
            tlpThongKe.SuspendLayout();
            pnlXeVao.SuspendLayout();
            pnlXeDangGui.SuspendLayout();
            pnlXeRa.SuspendLayout();
            pnlDoanhThu.SuspendLayout();
            ttlpThaoTac.SuspendLayout();
            tlpChiTiet.SuspendLayout();
            pnlDanhSachXe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXeDangGui).BeginInit();
            pnlBieuDo.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpThongKe, 0, 0);
            tlpMain.Controls.Add(ttlpThaoTac, 0, 1);
            tlpMain.Controls.Add(tlpChiTiet, 0, 2);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 20);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(984, 686);
            tlpMain.TabIndex = 0;
            // 
            // tlpThongKe
            // 
            tlpThongKe.ColumnCount = 4;
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.Controls.Add(pnlDoanhThu, 3, 0);
            tlpThongKe.Controls.Add(pnlXeRa, 2, 0);
            tlpThongKe.Controls.Add(pnlXeVao, 1, 0);
            tlpThongKe.Controls.Add(pnlXeDangGui, 0, 0);
            tlpThongKe.Dock = DockStyle.Fill;
            tlpThongKe.Location = new Point(0, 0);
            tlpThongKe.Margin = new Padding(0, 0, 0, 13);
            tlpThongKe.Name = "tlpThongKe";
            tlpThongKe.RowCount = 1;
            tlpThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThongKe.Size = new Size(984, 133);
            tlpThongKe.TabIndex = 0;
            // 
            // pnlXeVao
            // 
            pnlXeVao.BackColor = Color.White;
            pnlXeVao.Controls.Add(lblDonViSoXeVao);
            pnlXeVao.Controls.Add(lblSoXeVao);
            pnlXeVao.Controls.Add(lblTieuDeSoXeVao);
            pnlXeVao.Controls.Add(pnlLineSoXeVao);
            pnlXeVao.Dock = DockStyle.Fill;
            pnlXeVao.Location = new Point(246, 0);
            pnlXeVao.Margin = new Padding(0, 0, 12, 0);
            pnlXeVao.Name = "pnlXeVao";
            pnlXeVao.Size = new Size(234, 133);
            pnlXeVao.TabIndex = 1;
            // 
            // lblDonViSoXeVao
            // 
            lblDonViSoXeVao.AutoSize = true;
            lblDonViSoXeVao.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViSoXeVao.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViSoXeVao.Location = new Point(15, 100);
            lblDonViSoXeVao.Name = "lblDonViSoXeVao";
            lblDonViSoXeVao.Size = new Size(46, 15);
            lblDonViSoXeVao.TabIndex = 3;
            lblDonViSoXeVao.Text = "Lượt xe";
            // 
            // lblSoXeVao
            // 
            lblSoXeVao.AutoSize = true;
            lblSoXeVao.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoXeVao.ForeColor = Color.FromArgb(0, 0, 102);
            lblSoXeVao.Location = new Point(12, 38);
            lblSoXeVao.Name = "lblSoXeVao";
            lblSoXeVao.Size = new Size(64, 50);
            lblSoXeVao.TabIndex = 2;
            lblSoXeVao.Text = "86";
            // 
            // lblTieuDeSoXeVao
            // 
            lblTieuDeSoXeVao.AutoSize = true;
            lblTieuDeSoXeVao.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTieuDeSoXeVao.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeSoXeVao.Location = new Point(15, 15);
            lblTieuDeSoXeVao.Name = "lblTieuDeSoXeVao";
            lblTieuDeSoXeVao.Size = new Size(115, 20);
            lblTieuDeSoXeVao.TabIndex = 1;
            lblTieuDeSoXeVao.Text = "Xe vào hôm nay";
            lblTieuDeSoXeVao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLineSoXeVao
            // 
            pnlLineSoXeVao.BackColor = Color.FromArgb(6, 35, 164);
            pnlLineSoXeVao.Dock = DockStyle.Top;
            pnlLineSoXeVao.Location = new Point(0, 0);
            pnlLineSoXeVao.Name = "pnlLineSoXeVao";
            pnlLineSoXeVao.Size = new Size(234, 4);
            pnlLineSoXeVao.TabIndex = 0;
            // 
            // pnlXeDangGui
            // 
            pnlXeDangGui.BackColor = Color.White;
            pnlXeDangGui.Controls.Add(lblDonViXeDangGui);
            pnlXeDangGui.Controls.Add(lblSoXeDangGui);
            pnlXeDangGui.Controls.Add(lblTieuDeXeDangGui);
            pnlXeDangGui.Controls.Add(pnlLineXeDangGui);
            pnlXeDangGui.Dock = DockStyle.Fill;
            pnlXeDangGui.Location = new Point(0, 0);
            pnlXeDangGui.Margin = new Padding(0, 0, 12, 0);
            pnlXeDangGui.Name = "pnlXeDangGui";
            pnlXeDangGui.Size = new Size(234, 133);
            pnlXeDangGui.TabIndex = 0;
            // 
            // lblDonViXeDangGui
            // 
            lblDonViXeDangGui.AutoSize = true;
            lblDonViXeDangGui.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViXeDangGui.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViXeDangGui.Location = new Point(15, 100);
            lblDonViXeDangGui.Name = "lblDonViXeDangGui";
            lblDonViXeDangGui.Size = new Size(72, 15);
            lblDonViXeDangGui.TabIndex = 3;
            lblDonViXeDangGui.Text = "Phương tiện";
            // 
            // lblSoXeDangGui
            // 
            lblSoXeDangGui.AutoSize = true;
            lblSoXeDangGui.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoXeDangGui.ForeColor = Color.FromArgb(0, 0, 102);
            lblSoXeDangGui.Location = new Point(12, 38);
            lblSoXeDangGui.Name = "lblSoXeDangGui";
            lblSoXeDangGui.Size = new Size(64, 50);
            lblSoXeDangGui.TabIndex = 2;
            lblSoXeDangGui.Text = "42";
            // 
            // lblTieuDeXeDangGui
            // 
            lblTieuDeXeDangGui.AutoSize = true;
            lblTieuDeXeDangGui.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTieuDeXeDangGui.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeXeDangGui.Location = new Point(15, 15);
            lblTieuDeXeDangGui.Name = "lblTieuDeXeDangGui";
            lblTieuDeXeDangGui.Size = new Size(90, 20);
            lblTieuDeXeDangGui.TabIndex = 1;
            lblTieuDeXeDangGui.Text = "Xe đang gửi";
            lblTieuDeXeDangGui.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLineXeDangGui
            // 
            pnlLineXeDangGui.BackColor = Color.FromArgb(0, 0, 102);
            pnlLineXeDangGui.Dock = DockStyle.Top;
            pnlLineXeDangGui.Location = new Point(0, 0);
            pnlLineXeDangGui.Name = "pnlLineXeDangGui";
            pnlLineXeDangGui.Size = new Size(234, 4);
            pnlLineXeDangGui.TabIndex = 0;
            // 
            // pnlXeRa
            // 
            pnlXeRa.BackColor = Color.White;
            pnlXeRa.Controls.Add(lblDonViSoXeRa);
            pnlXeRa.Controls.Add(lblSoXeRa);
            pnlXeRa.Controls.Add(lblTieuDeSoXeRa);
            pnlXeRa.Controls.Add(pnlLineSoXeRa);
            pnlXeRa.Dock = DockStyle.Fill;
            pnlXeRa.Location = new Point(492, 0);
            pnlXeRa.Margin = new Padding(0, 0, 12, 0);
            pnlXeRa.Name = "pnlXeRa";
            pnlXeRa.Size = new Size(234, 133);
            pnlXeRa.TabIndex = 2;
            // 
            // lblDonViSoXeRa
            // 
            lblDonViSoXeRa.AutoSize = true;
            lblDonViSoXeRa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViSoXeRa.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViSoXeRa.Location = new Point(15, 100);
            lblDonViSoXeRa.Name = "lblDonViSoXeRa";
            lblDonViSoXeRa.Size = new Size(46, 15);
            lblDonViSoXeRa.TabIndex = 3;
            lblDonViSoXeRa.Text = "Lượt xe";
            // 
            // lblSoXeRa
            // 
            lblSoXeRa.AutoSize = true;
            lblSoXeRa.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoXeRa.ForeColor = Color.FromArgb(0, 0, 102);
            lblSoXeRa.Location = new Point(12, 38);
            lblSoXeRa.Name = "lblSoXeRa";
            lblSoXeRa.Size = new Size(64, 50);
            lblSoXeRa.TabIndex = 2;
            lblSoXeRa.Text = "64";
            // 
            // lblTieuDeSoXeRa
            // 
            lblTieuDeSoXeRa.AutoSize = true;
            lblTieuDeSoXeRa.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTieuDeSoXeRa.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeSoXeRa.Location = new Point(15, 15);
            lblTieuDeSoXeRa.Name = "lblTieuDeSoXeRa";
            lblTieuDeSoXeRa.Size = new Size(104, 20);
            lblTieuDeSoXeRa.TabIndex = 1;
            lblTieuDeSoXeRa.Text = "Xe ra hôm nay";
            lblTieuDeSoXeRa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLineSoXeRa
            // 
            pnlLineSoXeRa.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineSoXeRa.Dock = DockStyle.Top;
            pnlLineSoXeRa.Location = new Point(0, 0);
            pnlLineSoXeRa.Name = "pnlLineSoXeRa";
            pnlLineSoXeRa.Size = new Size(234, 4);
            pnlLineSoXeRa.TabIndex = 0;
            // 
            // pnlDoanhThu
            // 
            pnlDoanhThu.BackColor = Color.White;
            pnlDoanhThu.Controls.Add(lblDonViTongDoanhThu);
            pnlDoanhThu.Controls.Add(lblTongDoanhThu);
            pnlDoanhThu.Controls.Add(lblTieuDeTongDoanhThu);
            pnlDoanhThu.Controls.Add(pnlLineTongDoanhThu);
            pnlDoanhThu.Dock = DockStyle.Fill;
            pnlDoanhThu.Location = new Point(738, 0);
            pnlDoanhThu.Margin = new Padding(0);
            pnlDoanhThu.Name = "pnlDoanhThu";
            pnlDoanhThu.Size = new Size(246, 133);
            pnlDoanhThu.TabIndex = 3;
            // 
            // lblDonViTongDoanhThu
            // 
            lblDonViTongDoanhThu.AutoSize = true;
            lblDonViTongDoanhThu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonViTongDoanhThu.ForeColor = Color.FromArgb(100, 116, 139);
            lblDonViTongDoanhThu.Location = new Point(15, 100);
            lblDonViTongDoanhThu.Name = "lblDonViTongDoanhThu";
            lblDonViTongDoanhThu.Size = new Size(31, 15);
            lblDonViTongDoanhThu.TabIndex = 3;
            lblDonViTongDoanhThu.Text = "VNĐ";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDoanhThu.ForeColor = Color.FromArgb(0, 0, 102);
            lblTongDoanhThu.Location = new Point(11, 48);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(143, 37);
            lblTongDoanhThu.TabIndex = 2;
            lblTongDoanhThu.Text = "1.280.000";
            // 
            // lblTieuDeTongDoanhThu
            // 
            lblTieuDeTongDoanhThu.AutoSize = true;
            lblTieuDeTongDoanhThu.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTieuDeTongDoanhThu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeTongDoanhThu.Location = new Point(15, 15);
            lblTieuDeTongDoanhThu.Name = "lblTieuDeTongDoanhThu";
            lblTieuDeTongDoanhThu.Size = new Size(139, 20);
            lblTieuDeTongDoanhThu.TabIndex = 1;
            lblTieuDeTongDoanhThu.Text = "Doanh thu hôm nay";
            lblTieuDeTongDoanhThu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLineTongDoanhThu
            // 
            pnlLineTongDoanhThu.BackColor = Color.FromArgb(0, 0, 102);
            pnlLineTongDoanhThu.Dock = DockStyle.Top;
            pnlLineTongDoanhThu.Location = new Point(0, 0);
            pnlLineTongDoanhThu.Name = "pnlLineTongDoanhThu";
            pnlLineTongDoanhThu.Size = new Size(246, 4);
            pnlLineTongDoanhThu.TabIndex = 0;
            // 
            // ttlpThaoTac
            // 
            ttlpThaoTac.ColumnCount = 2;
            ttlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ttlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ttlpThaoTac.Controls.Add(btnXeRa, 1, 0);
            ttlpThaoTac.Controls.Add(btnXeVao, 0, 0);
            ttlpThaoTac.Dock = DockStyle.Fill;
            ttlpThaoTac.Location = new Point(0, 146);
            ttlpThaoTac.Margin = new Padding(0, 0, 0, 16);
            ttlpThaoTac.Name = "ttlpThaoTac";
            ttlpThaoTac.RowCount = 1;
            ttlpThaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ttlpThaoTac.Size = new Size(984, 52);
            ttlpThaoTac.TabIndex = 1;
            // 
            // btnXeVao
            // 
            btnXeVao.BackColor = Color.FromArgb(6, 35, 164);
            btnXeVao.Cursor = Cursors.Hand;
            btnXeVao.Dock = DockStyle.Fill;
            btnXeVao.FlatStyle = FlatStyle.Flat;
            btnXeVao.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXeVao.ForeColor = Color.White;
            btnXeVao.Location = new Point(0, 0);
            btnXeVao.Margin = new Padding(0, 0, 8, 0);
            btnXeVao.Name = "btnXeVao";
            btnXeVao.Size = new Size(484, 52);
            btnXeVao.TabIndex = 0;
            btnXeVao.Text = "GHI NHẬN XE VÀO";
            btnXeVao.UseVisualStyleBackColor = false;
            // 
            // btnXeRa
            // 
            btnXeRa.BackColor = Color.FromArgb(243, 36, 9);
            btnXeRa.Cursor = Cursors.Hand;
            btnXeRa.Dock = DockStyle.Fill;
            btnXeRa.FlatStyle = FlatStyle.Flat;
            btnXeRa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXeRa.ForeColor = Color.White;
            btnXeRa.Location = new Point(500, 0);
            btnXeRa.Margin = new Padding(8, 0, 0, 0);
            btnXeRa.Name = "btnXeRa";
            btnXeRa.Size = new Size(484, 52);
            btnXeRa.TabIndex = 1;
            btnXeRa.Text = "GHI NHẬN XE RA";
            btnXeRa.UseVisualStyleBackColor = false;
            // 
            // tlpChiTiet
            // 
            tlpChiTiet.ColumnCount = 2;
            tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpChiTiet.Controls.Add(pnlDanhSachXe, 0, 0);
            tlpChiTiet.Controls.Add(pnlBieuDo, 1, 0);
            tlpChiTiet.Dock = DockStyle.Fill;
            tlpChiTiet.Location = new Point(0, 214);
            tlpChiTiet.Margin = new Padding(0);
            tlpChiTiet.Name = "tlpChiTiet";
            tlpChiTiet.RowCount = 1;
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChiTiet.Size = new Size(984, 472);
            tlpChiTiet.TabIndex = 2;
            // 
            // pnlDanhSachXe
            // 
            pnlDanhSachXe.BackColor = Color.White;
            pnlDanhSachXe.Controls.Add(dgvXeDangGui);
            pnlDanhSachXe.Controls.Add(lblDanhSachXe);
            pnlDanhSachXe.Dock = DockStyle.Fill;
            pnlDanhSachXe.Location = new Point(0, 0);
            pnlDanhSachXe.Margin = new Padding(0, 0, 16, 0);
            pnlDanhSachXe.Name = "pnlDanhSachXe";
            pnlDanhSachXe.Padding = new Padding(16);
            pnlDanhSachXe.Size = new Size(613, 472);
            pnlDanhSachXe.TabIndex = 0;
            // 
            // lblDanhSachXe
            // 
            lblDanhSachXe.Dock = DockStyle.Top;
            lblDanhSachXe.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDanhSachXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblDanhSachXe.Location = new Point(16, 16);
            lblDanhSachXe.Name = "lblDanhSachXe";
            lblDanhSachXe.Size = new Size(581, 40);
            lblDanhSachXe.TabIndex = 0;
            lblDanhSachXe.Text = "Xe đang gửi gần đây";
            // 
            // dgvXeDangGui
            // 
            dgvXeDangGui.AllowUserToAddRows = false;
            dgvXeDangGui.AllowUserToDeleteRows = false;
            dgvXeDangGui.AllowUserToResizeColumns = false;
            dgvXeDangGui.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(245, 245, 247);
            dgvXeDangGui.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvXeDangGui.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXeDangGui.BackgroundColor = Color.White;
            dgvXeDangGui.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvXeDangGui.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvXeDangGui.ColumnHeadersHeight = 40;
            dgvXeDangGui.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvXeDangGui.Columns.AddRange(new DataGridViewColumn[] { colMaVe, colBienSo, colLoaiXe, colThoiGianVao });
            dgvXeDangGui.Dock = DockStyle.Fill;
            dgvXeDangGui.EnableHeadersVisualStyles = false;
            dgvXeDangGui.GridColor = Color.FromArgb(229, 231, 235);
            dgvXeDangGui.Location = new Point(16, 56);
            dgvXeDangGui.MultiSelect = false;
            dgvXeDangGui.Name = "dgvXeDangGui";
            dgvXeDangGui.ReadOnly = true;
            dgvXeDangGui.RowHeadersVisible = false;
            dgvXeDangGui.RowTemplate.Height = 38;
            dgvXeDangGui.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXeDangGui.Size = new Size(581, 400);
            dgvXeDangGui.TabIndex = 1;
            // 
            // colMaVe
            // 
            colMaVe.FillWeight = 80F;
            colMaVe.HeaderText = "Mã vé";
            colMaVe.Name = "colMaVe";
            colMaVe.ReadOnly = true;
            // 
            // colBienSo
            // 
            colBienSo.FillWeight = 110F;
            colBienSo.HeaderText = "Biển số xe";
            colBienSo.Name = "colBienSo";
            colBienSo.ReadOnly = true;
            // 
            // colLoaiXe
            // 
            colLoaiXe.FillWeight = 80F;
            colLoaiXe.HeaderText = "Loại xe";
            colLoaiXe.Name = "colLoaiXe";
            colLoaiXe.ReadOnly = true;
            // 
            // colThoiGianVao
            // 
            colThoiGianVao.FillWeight = 130F;
            colThoiGianVao.HeaderText = "Giờ vào";
            colThoiGianVao.Name = "colThoiGianVao";
            colThoiGianVao.ReadOnly = true;
            // 
            // pnlBieuDo
            // 
            pnlBieuDo.BackColor = Color.White;
            pnlBieuDo.Controls.Add(pnlChart);
            pnlBieuDo.Controls.Add(lblTieuDeBieuDo);
            pnlBieuDo.Dock = DockStyle.Fill;
            pnlBieuDo.Location = new Point(629, 0);
            pnlBieuDo.Margin = new Padding(0);
            pnlBieuDo.Name = "pnlBieuDo";
            pnlBieuDo.Padding = new Padding(16);
            pnlBieuDo.Size = new Size(355, 472);
            pnlBieuDo.TabIndex = 1;
            // 
            // lblTieuDeBieuDo
            // 
            lblTieuDeBieuDo.Dock = DockStyle.Top;
            lblTieuDeBieuDo.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeBieuDo.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeBieuDo.Location = new Point(16, 16);
            lblTieuDeBieuDo.Name = "lblTieuDeBieuDo";
            lblTieuDeBieuDo.Size = new Size(323, 40);
            lblTieuDeBieuDo.TabIndex = 0;
            lblTieuDeBieuDo.Text = "Cơ cấu xe đang gửi";
            // 
            // pnlChart
            // 
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(16, 56);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(323, 400);
            pnlChart.TabIndex = 1;
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1024, 726);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmTrangChu";
            Padding = new Padding(20);
            Text = "Trang chủ";
            tlpMain.ResumeLayout(false);
            tlpThongKe.ResumeLayout(false);
            pnlXeVao.ResumeLayout(false);
            pnlXeVao.PerformLayout();
            pnlXeDangGui.ResumeLayout(false);
            pnlXeDangGui.PerformLayout();
            pnlXeRa.ResumeLayout(false);
            pnlXeRa.PerformLayout();
            pnlDoanhThu.ResumeLayout(false);
            pnlDoanhThu.PerformLayout();
            ttlpThaoTac.ResumeLayout(false);
            tlpChiTiet.ResumeLayout(false);
            pnlDanhSachXe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXeDangGui).EndInit();
            pnlBieuDo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpThongKe;
        private Panel pnlXeDangGui;
        private Label lblTieuDeXeDangGui;
        private Panel pnlLineXeDangGui;
        private Label lblSoXeDangGui;
        private Label lblDonViXeDangGui;
        private Panel pnlXeVao;
        private Label lblDonViSoXeVao;
        private Label lblSoXeVao;
        private Label lblTieuDeSoXeVao;
        private Panel pnlLineSoXeVao;
        private Panel pnlXeRa;
        private Label lblDonViSoXeRa;
        private Label lblSoXeRa;
        private Label lblTieuDeSoXeRa;
        private Panel pnlLineSoXeRa;
        private Panel pnlDoanhThu;
        private Label lblDonViTongDoanhThu;
        private Label lblTongDoanhThu;
        private Label lblTieuDeTongDoanhThu;
        private Panel pnlLineTongDoanhThu;
        private TableLayoutPanel ttlpThaoTac;
        private Button btnXeVao;
        private Button btnXeRa;
        private TableLayoutPanel tlpChiTiet;
        private Panel pnlDanhSachXe;
        public Label lblDanhSachXe;
        private DataGridView dgvXeDangGui;
        private DataGridViewTextBoxColumn colMaVe;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colThoiGianVao;
        private Panel pnlBieuDo;
        private Label lblTieuDeBieuDo;
        private Panel pnlChart;
    }
}