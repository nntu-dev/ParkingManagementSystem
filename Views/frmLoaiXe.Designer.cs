namespace ParkingManagementSystem.Views
{
    partial class frmLoaiXe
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoaiXe));
            tlpMain = new TableLayoutPanel();
            pnlDanhSach = new Panel();
            dgvLoaiXe = new DataGridView();
            colMaLoaiXe = new DataGridViewTextBoxColumn();
            colTenLoaiXe = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            lblDanhSach = new Label();
            pnlChucNang = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pnlThongTin = new Panel();
            txtMoTa = new TextBox();
            txtTenLoaiXe = new TextBox();
            txtMaLoaiXe = new TextBox();
            lblMoTa = new Label();
            lblTenLoaiXe = new Label();
            lblMaLoaiXe = new Label();
            lblThongTin = new Label();
            pnlLineThongTin = new Panel();
            pnlTimKiem = new Panel();
            cboSapXep = new ComboBox();
            lblSapXep = new Label();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            pnlLineTimKiem = new Panel();
            lblTieuDeTimKiem = new Label();
            tlpMain.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiXe).BeginInit();
            pnlChucNang.SuspendLayout();
            pnlThongTin.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.Transparent;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlDanhSach, 0, 3);
            tlpMain.Controls.Add(pnlChucNang, 0, 1);
            tlpMain.Controls.Add(pnlThongTin, 0, 0);
            tlpMain.Controls.Add(pnlTimKiem, 0, 2);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(20, 20);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1000, 640);
            tlpMain.TabIndex = 0;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvLoaiXe);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(0, 344);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 12, 16, 16);
            pnlDanhSach.Size = new Size(1000, 296);
            pnlDanhSach.TabIndex = 4;
            // 
            // dgvLoaiXe
            // 
            dgvLoaiXe.AllowUserToAddRows = false;
            dgvLoaiXe.AllowUserToDeleteRows = false;
            dgvLoaiXe.AllowUserToResizeColumns = false;
            dgvLoaiXe.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 245, 247);
            dgvLoaiXe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvLoaiXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiXe.BackgroundColor = Color.White;
            dgvLoaiXe.BorderStyle = BorderStyle.None;
            dgvLoaiXe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoaiXe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvLoaiXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvLoaiXe.ColumnHeadersHeight = 40;
            dgvLoaiXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLoaiXe.Columns.AddRange(new DataGridViewColumn[] { colMaLoaiXe, colTenLoaiXe, colMoTa });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 237, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(0, 0, 102);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvLoaiXe.DefaultCellStyle = dataGridViewCellStyle6;
            dgvLoaiXe.Dock = DockStyle.Fill;
            dgvLoaiXe.EnableHeadersVisualStyles = false;
            dgvLoaiXe.GridColor = Color.FromArgb(229, 231, 235);
            dgvLoaiXe.Location = new Point(16, 52);
            dgvLoaiXe.MultiSelect = false;
            dgvLoaiXe.Name = "dgvLoaiXe";
            dgvLoaiXe.ReadOnly = true;
            dgvLoaiXe.RowHeadersVisible = false;
            dgvLoaiXe.RowTemplate.Height = 38;
            dgvLoaiXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiXe.Size = new Size(968, 228);
            dgvLoaiXe.TabIndex = 1;
            // 
            // colMaLoaiXe
            // 
            colMaLoaiXe.DataPropertyName = "MaLoaiXe";
            colMaLoaiXe.FillWeight = 25F;
            colMaLoaiXe.HeaderText = "Mã loại xe";
            colMaLoaiXe.Name = "colMaLoaiXe";
            colMaLoaiXe.ReadOnly = true;
            // 
            // colTenLoaiXe
            // 
            colTenLoaiXe.DataPropertyName = "TenLoaiXe";
            colTenLoaiXe.FillWeight = 30F;
            colTenLoaiXe.HeaderText = "Tên loại xe";
            colTenLoaiXe.Name = "colTenLoaiXe";
            colTenLoaiXe.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "MoTa";
            colMoTa.FillWeight = 45F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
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
            lblDanhSach.Text = "Danh sách loại xe";
            // 
            // pnlChucNang
            // 
            pnlChucNang.Controls.Add(btnLamMoi);
            pnlChucNang.Controls.Add(btnXoa);
            pnlChucNang.Controls.Add(btnSua);
            pnlChucNang.Controls.Add(btnThem);
            pnlChucNang.Dock = DockStyle.Fill;
            pnlChucNang.Location = new Point(0, 164);
            pnlChucNang.Margin = new Padding(0, 0, 0, 16);
            pnlChucNang.Name = "pnlChucNang";
            pnlChucNang.Size = new Size(1000, 40);
            pnlChucNang.TabIndex = 2;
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
            pnlThongTin.Controls.Add(txtMoTa);
            pnlThongTin.Controls.Add(txtTenLoaiXe);
            pnlThongTin.Controls.Add(txtMaLoaiXe);
            pnlThongTin.Controls.Add(lblMoTa);
            pnlThongTin.Controls.Add(lblTenLoaiXe);
            pnlThongTin.Controls.Add(lblMaLoaiXe);
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Controls.Add(pnlLineThongTin);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Margin = new Padding(0, 0, 0, 16);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1000, 148);
            pnlThongTin.TabIndex = 0;
            // 
            // txtMoTa
            // 
            txtMoTa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMoTa.BackColor = Color.White;
            txtMoTa.BorderStyle = BorderStyle.FixedSingle;
            txtMoTa.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMoTa.Location = new Point(560, 75);
            txtMoTa.MaxLength = 255;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(418, 27);
            txtMoTa.TabIndex = 1;
            // 
            // txtTenLoaiXe
            // 
            txtTenLoaiXe.BackColor = Color.White;
            txtTenLoaiXe.BorderStyle = BorderStyle.FixedSingle;
            txtTenLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenLoaiXe.Location = new Point(260, 75);
            txtTenLoaiXe.MaxLength = 50;
            txtTenLoaiXe.Name = "txtTenLoaiXe";
            txtTenLoaiXe.Size = new Size(280, 29);
            txtTenLoaiXe.TabIndex = 0;
            // 
            // txtMaLoaiXe
            // 
            txtMaLoaiXe.BackColor = Color.FromArgb(245, 245, 247);
            txtMaLoaiXe.BorderStyle = BorderStyle.FixedSingle;
            txtMaLoaiXe.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            txtMaLoaiXe.Location = new Point(20, 75);
            txtMaLoaiXe.Name = "txtMaLoaiXe";
            txtMaLoaiXe.ReadOnly = true;
            txtMaLoaiXe.Size = new Size(220, 29);
            txtMaLoaiXe.TabIndex = 0;
            txtMaLoaiXe.TabStop = false;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.ForeColor = Color.FromArgb(0, 0, 102);
            lblMoTa.Location = new Point(560, 52);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(43, 17);
            lblMoTa.TabIndex = 4;
            lblMoTa.Text = "Mô tả";
            // 
            // lblTenLoaiXe
            // 
            lblTenLoaiXe.AutoSize = true;
            lblTenLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblTenLoaiXe.Location = new Point(260, 52);
            lblTenLoaiXe.Name = "lblTenLoaiXe";
            lblTenLoaiXe.Size = new Size(87, 17);
            lblTenLoaiXe.TabIndex = 3;
            lblTenLoaiXe.Text = "Tên loại xe (*)";
            // 
            // lblMaLoaiXe
            // 
            lblMaLoaiXe.AutoSize = true;
            lblMaLoaiXe.ForeColor = Color.FromArgb(0, 0, 102);
            lblMaLoaiXe.Location = new Point(20, 52);
            lblMaLoaiXe.Name = "lblMaLoaiXe";
            lblMaLoaiXe.Size = new Size(69, 17);
            lblMaLoaiXe.TabIndex = 2;
            lblMaLoaiXe.Text = "Mã loại xe";
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.BackColor = Color.Transparent;
            lblThongTin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTin.ForeColor = Color.FromArgb(0, 0, 102);
            lblThongTin.Location = new Point(20, 10);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(162, 25);
            lblThongTin.TabIndex = 1;
            lblThongTin.Text = "Thông tin loại xe";
            // 
            // pnlLineThongTin
            // 
            pnlLineThongTin.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineThongTin.Location = new Point(0, 0);
            pnlLineThongTin.Name = "pnlLineThongTin";
            pnlLineThongTin.Size = new Size(4, 36);
            pnlLineThongTin.TabIndex = 0;
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.BackColor = Color.White;
            pnlTimKiem.Controls.Add(cboSapXep);
            pnlTimKiem.Controls.Add(lblSapXep);
            pnlTimKiem.Controls.Add(btnTimKiem);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(lblTimKiem);
            pnlTimKiem.Controls.Add(pnlLineTimKiem);
            pnlTimKiem.Controls.Add(lblTieuDeTimKiem);
            pnlTimKiem.Dock = DockStyle.Fill;
            pnlTimKiem.Location = new Point(0, 220);
            pnlTimKiem.Margin = new Padding(0, 0, 0, 16);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1000, 108);
            pnlTimKiem.TabIndex = 3;
            // 
            // cboSapXep
            // 
            cboSapXep.BackColor = Color.White;
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSapXep.ForeColor = Color.FromArgb(0, 0, 102);
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Items.AddRange(new object[] { "Tên loại xe tăng dần", "", "Tên loại xe giảm dần", "", "Mã loại xe tăng dần", "", "Mã loại xe giảm dần" });
            cboSapXep.Location = new Point(516, 64);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(316, 29);
            cboSapXep.TabIndex = 15;
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.ForeColor = Color.FromArgb(0, 0, 102);
            lblSapXep.Location = new Point(516, 39);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(55, 17);
            lblSapXep.TabIndex = 14;
            lblSapXep.Text = "Sắp xếp";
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
            btnTimKiem.Location = new Point(848, 62);
            btnTimKiem.Margin = new Padding(0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(15, 0, 0, 0);
            btnTimKiem.Size = new Size(130, 34);
            btnTimKiem.TabIndex = 13;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.CharacterCasing = CharacterCasing.Upper;
            txtTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(20, 64);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã hoặc tên loại xe...";
            txtTimKiem.Size = new Size(476, 29);
            txtTimKiem.TabIndex = 12;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTimKiem.Location = new Point(20, 39);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(123, 17);
            lblTimKiem.TabIndex = 11;
            lblTimKiem.Text = "Mã hoặc tên loại xe";
            // 
            // pnlLineTimKiem
            // 
            pnlLineTimKiem.BackColor = Color.FromArgb(243, 36, 9);
            pnlLineTimKiem.Location = new Point(0, 0);
            pnlLineTimKiem.Name = "pnlLineTimKiem";
            pnlLineTimKiem.Size = new Size(4, 36);
            pnlLineTimKiem.TabIndex = 10;
            // 
            // lblTieuDeTimKiem
            // 
            lblTieuDeTimKiem.AutoSize = true;
            lblTieuDeTimKiem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeTimKiem.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDeTimKiem.Location = new Point(20, 10);
            lblTieuDeTimKiem.Name = "lblTieuDeTimKiem";
            lblTieuDeTimKiem.Size = new Size(191, 25);
            lblTieuDeTimKiem.TabIndex = 9;
            lblTieuDeTimKiem.Text = "Tìm kiếm và sắp xếp";
            // 
            // frmLoaiXe
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 247);
            ClientSize = new Size(1040, 680);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLoaiXe";
            Padding = new Padding(20);
            Text = "Quản lý loại xe";
            tlpMain.ResumeLayout(false);
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiXe).EndInit();
            pnlChucNang.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlThongTin;
        private Panel pnlLineThongTin;
        private Label lblThongTin;
        private Label lblMaLoaiXe;
        private Label lblTenLoaiXe;
        private Label lblMoTa;
        private TextBox txtMaLoaiXe;
        private TextBox txtTenLoaiXe;
        private TextBox txtMoTa;
        private Panel pnlChucNang;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel pnlTimKiem;
        private Panel pnlLineTimKiem;
        private Label lblTieuDeTimKiem;
        private TextBox txtTimKiem;
        private Label lblTimKiem;
        private Label lblSapXep;
        private Button btnTimKiem;
        private ComboBox cboSapXep;
        private Panel pnlDanhSach;
        private DataGridView dgvLoaiXe;
        private Label lblDanhSach;
        private DataGridViewTextBoxColumn colMaLoaiXe;
        private DataGridViewTextBoxColumn colTenLoaiXe;
        private DataGridViewTextBoxColumn colMoTa;
    }
}