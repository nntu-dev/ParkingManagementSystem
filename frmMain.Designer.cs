namespace ParkingManagementSystem
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            pnlMenu = new Panel();
            btnThoat = new Button();
            lblBaoCao = new Label();
            btnThongKe = new Button();
            btnQuanLyVeXe = new Button();
            btnGhiNhanXeRa = new Button();
            btnGhiNhanXeVao = new Button();
            btnQuanLyBangGia = new Button();
            btnQuanLyLoaiXe = new Button();
            btnQuanLyPhuongTien = new Button();
            lblNghiepVu = new Label();
            lblQuanLyDanhMuc = new Label();
            btnTrangChu = new Button();
            lblTongQuan = new Label();
            pnlLogo = new Panel();
            panel1 = new Panel();
            lblMoTaUngDung = new Label();
            lblTenUngDung = new Label();
            ptbLogo = new PictureBox();
            pnlHeader = new Panel();
            lblMoTaManHinh = new Label();
            lblTieuDe = new Label();
            pnlLine = new Panel();
            pnlContent = new Panel();
            pnlMenu.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(0, 0, 102);
            pnlMenu.Controls.Add(btnThoat);
            pnlMenu.Controls.Add(lblBaoCao);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(btnQuanLyVeXe);
            pnlMenu.Controls.Add(btnGhiNhanXeRa);
            pnlMenu.Controls.Add(btnGhiNhanXeVao);
            pnlMenu.Controls.Add(btnQuanLyBangGia);
            pnlMenu.Controls.Add(btnQuanLyLoaiXe);
            pnlMenu.Controls.Add(btnQuanLyPhuongTien);
            pnlMenu.Controls.Add(lblNghiepVu);
            pnlMenu.Controls.Add(lblQuanLyDanhMuc);
            pnlMenu.Controls.Add(btnTrangChu);
            pnlMenu.Controls.Add(lblTongQuan);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(240, 861);
            pnlMenu.TabIndex = 0;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(6, 35, 164);
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.White;
            btnThoat.Image = Properties.Resources.turn_off;
            btnThoat.Location = new Point(0, 811);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(30, 10, 10, 10);
            btnThoat.Size = new Size(240, 50);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "THOÁT HỆ THỐNG";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblBaoCao
            // 
            lblBaoCao.BackColor = Color.Transparent;
            lblBaoCao.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBaoCao.ForeColor = Color.FromArgb(158, 174, 236);
            lblBaoCao.Location = new Point(12, 601);
            lblBaoCao.Name = "lblBaoCao";
            lblBaoCao.Size = new Size(100, 23);
            lblBaoCao.TabIndex = 0;
            lblBaoCao.Text = "BÁO CÁO";
            lblBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(0, 0, 102);
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Image = Properties.Resources.window;
            btnThongKe.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKe.Location = new Point(12, 634);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Padding = new Padding(12, 0, 0, 0);
            btnThongKe.Size = new Size(216, 44);
            btnThongKe.TabIndex = 10;
            btnThongKe.Text = "Thống kê - Báo cáo";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnQuanLyVeXe
            // 
            btnQuanLyVeXe.BackColor = Color.FromArgb(0, 0, 102);
            btnQuanLyVeXe.Cursor = Cursors.Hand;
            btnQuanLyVeXe.FlatAppearance.BorderSize = 0;
            btnQuanLyVeXe.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnQuanLyVeXe.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnQuanLyVeXe.FlatStyle = FlatStyle.Flat;
            btnQuanLyVeXe.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuanLyVeXe.ForeColor = Color.White;
            btnQuanLyVeXe.Image = Properties.Resources.ticket;
            btnQuanLyVeXe.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLyVeXe.Location = new Point(12, 542);
            btnQuanLyVeXe.Name = "btnQuanLyVeXe";
            btnQuanLyVeXe.Padding = new Padding(12, 0, 0, 0);
            btnQuanLyVeXe.Size = new Size(216, 44);
            btnQuanLyVeXe.TabIndex = 9;
            btnQuanLyVeXe.Text = "Quản lý vé xe";
            btnQuanLyVeXe.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyVeXe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLyVeXe.UseVisualStyleBackColor = false;
            btnQuanLyVeXe.Click += btnQuanLyVeXe_Click;
            // 
            // btnGhiNhanXeRa
            // 
            btnGhiNhanXeRa.BackColor = Color.FromArgb(0, 0, 102);
            btnGhiNhanXeRa.Cursor = Cursors.Hand;
            btnGhiNhanXeRa.FlatAppearance.BorderSize = 0;
            btnGhiNhanXeRa.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnGhiNhanXeRa.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnGhiNhanXeRa.FlatStyle = FlatStyle.Flat;
            btnGhiNhanXeRa.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGhiNhanXeRa.ForeColor = Color.White;
            btnGhiNhanXeRa.Image = Properties.Resources.log_out;
            btnGhiNhanXeRa.ImageAlign = ContentAlignment.MiddleLeft;
            btnGhiNhanXeRa.Location = new Point(12, 492);
            btnGhiNhanXeRa.Name = "btnGhiNhanXeRa";
            btnGhiNhanXeRa.Padding = new Padding(12, 0, 0, 0);
            btnGhiNhanXeRa.Size = new Size(216, 44);
            btnGhiNhanXeRa.TabIndex = 8;
            btnGhiNhanXeRa.Text = "Ghi nhận xe ra";
            btnGhiNhanXeRa.TextAlign = ContentAlignment.MiddleLeft;
            btnGhiNhanXeRa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGhiNhanXeRa.UseVisualStyleBackColor = false;
            btnGhiNhanXeRa.Click += btnGhiNhanXeRa_Click;
            // 
            // btnGhiNhanXeVao
            // 
            btnGhiNhanXeVao.BackColor = Color.FromArgb(0, 0, 102);
            btnGhiNhanXeVao.Cursor = Cursors.Hand;
            btnGhiNhanXeVao.FlatAppearance.BorderSize = 0;
            btnGhiNhanXeVao.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnGhiNhanXeVao.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnGhiNhanXeVao.FlatStyle = FlatStyle.Flat;
            btnGhiNhanXeVao.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGhiNhanXeVao.ForeColor = Color.White;
            btnGhiNhanXeVao.Image = Properties.Resources.log_in;
            btnGhiNhanXeVao.ImageAlign = ContentAlignment.MiddleLeft;
            btnGhiNhanXeVao.Location = new Point(12, 442);
            btnGhiNhanXeVao.Name = "btnGhiNhanXeVao";
            btnGhiNhanXeVao.Padding = new Padding(12, 0, 0, 0);
            btnGhiNhanXeVao.Size = new Size(216, 44);
            btnGhiNhanXeVao.TabIndex = 7;
            btnGhiNhanXeVao.Text = "Ghi nhận xe vào";
            btnGhiNhanXeVao.TextAlign = ContentAlignment.MiddleLeft;
            btnGhiNhanXeVao.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGhiNhanXeVao.UseVisualStyleBackColor = false;
            btnGhiNhanXeVao.Click += btnGhiNhanXeVao_Click;
            // 
            // btnQuanLyBangGia
            // 
            btnQuanLyBangGia.BackColor = Color.FromArgb(0, 0, 102);
            btnQuanLyBangGia.Cursor = Cursors.Hand;
            btnQuanLyBangGia.FlatAppearance.BorderSize = 0;
            btnQuanLyBangGia.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnQuanLyBangGia.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnQuanLyBangGia.FlatStyle = FlatStyle.Flat;
            btnQuanLyBangGia.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuanLyBangGia.ForeColor = Color.White;
            btnQuanLyBangGia.Image = Properties.Resources.dollar;
            btnQuanLyBangGia.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLyBangGia.Location = new Point(12, 352);
            btnQuanLyBangGia.Name = "btnQuanLyBangGia";
            btnQuanLyBangGia.Padding = new Padding(12, 0, 0, 0);
            btnQuanLyBangGia.Size = new Size(216, 44);
            btnQuanLyBangGia.TabIndex = 6;
            btnQuanLyBangGia.Text = "Quản lý bảng giá";
            btnQuanLyBangGia.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyBangGia.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLyBangGia.UseVisualStyleBackColor = false;
            btnQuanLyBangGia.Click += btnQuanLyBangGia_Click;
            // 
            // btnQuanLyLoaiXe
            // 
            btnQuanLyLoaiXe.BackColor = Color.FromArgb(0, 0, 102);
            btnQuanLyLoaiXe.Cursor = Cursors.Hand;
            btnQuanLyLoaiXe.FlatAppearance.BorderSize = 0;
            btnQuanLyLoaiXe.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnQuanLyLoaiXe.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnQuanLyLoaiXe.FlatStyle = FlatStyle.Flat;
            btnQuanLyLoaiXe.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuanLyLoaiXe.ForeColor = Color.White;
            btnQuanLyLoaiXe.Image = Properties.Resources.car;
            btnQuanLyLoaiXe.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLyLoaiXe.Location = new Point(12, 302);
            btnQuanLyLoaiXe.Name = "btnQuanLyLoaiXe";
            btnQuanLyLoaiXe.Padding = new Padding(12, 0, 0, 0);
            btnQuanLyLoaiXe.Size = new Size(216, 44);
            btnQuanLyLoaiXe.TabIndex = 5;
            btnQuanLyLoaiXe.Text = "Quản lý loại xe";
            btnQuanLyLoaiXe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLyLoaiXe.UseVisualStyleBackColor = false;
            btnQuanLyLoaiXe.Click += btnQuanLyLoaiXe_Click;
            // 
            // btnQuanLyPhuongTien
            // 
            btnQuanLyPhuongTien.BackColor = Color.FromArgb(0, 0, 102);
            btnQuanLyPhuongTien.Cursor = Cursors.Hand;
            btnQuanLyPhuongTien.FlatAppearance.BorderSize = 0;
            btnQuanLyPhuongTien.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnQuanLyPhuongTien.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnQuanLyPhuongTien.FlatStyle = FlatStyle.Flat;
            btnQuanLyPhuongTien.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuanLyPhuongTien.ForeColor = Color.White;
            btnQuanLyPhuongTien.Image = Properties.Resources.truck;
            btnQuanLyPhuongTien.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLyPhuongTien.Location = new Point(12, 252);
            btnQuanLyPhuongTien.Name = "btnQuanLyPhuongTien";
            btnQuanLyPhuongTien.Padding = new Padding(12, 0, 0, 0);
            btnQuanLyPhuongTien.Size = new Size(216, 44);
            btnQuanLyPhuongTien.TabIndex = 4;
            btnQuanLyPhuongTien.Text = "Quản lý phương tiện";
            btnQuanLyPhuongTien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLyPhuongTien.UseVisualStyleBackColor = false;
            btnQuanLyPhuongTien.Click += btnQuanLyPhuongTien_Click;
            // 
            // lblNghiepVu
            // 
            lblNghiepVu.BackColor = Color.Transparent;
            lblNghiepVu.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNghiepVu.ForeColor = Color.FromArgb(158, 174, 236);
            lblNghiepVu.Location = new Point(12, 416);
            lblNghiepVu.Name = "lblNghiepVu";
            lblNghiepVu.Size = new Size(100, 23);
            lblNghiepVu.TabIndex = 11;
            lblNghiepVu.Text = "NGHIỆP VỤ";
            lblNghiepVu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblQuanLyDanhMuc
            // 
            lblQuanLyDanhMuc.AutoSize = true;
            lblQuanLyDanhMuc.BackColor = Color.Transparent;
            lblQuanLyDanhMuc.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuanLyDanhMuc.ForeColor = Color.FromArgb(158, 174, 236);
            lblQuanLyDanhMuc.Location = new Point(12, 226);
            lblQuanLyDanhMuc.Name = "lblQuanLyDanhMuc";
            lblQuanLyDanhMuc.Size = new Size(120, 13);
            lblQuanLyDanhMuc.TabIndex = 2;
            lblQuanLyDanhMuc.Text = "QUẢN LÝ DANH MỤC";
            lblQuanLyDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = Color.FromArgb(243, 36, 9);
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 35, 164);
            btnTrangChu.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 36, 9);
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTrangChu.ForeColor = Color.White;
            btnTrangChu.Image = Properties.Resources.home;
            btnTrangChu.ImageAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.Location = new Point(12, 158);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Padding = new Padding(12, 0, 0, 0);
            btnTrangChu.RightToLeft = RightToLeft.No;
            btnTrangChu.Size = new Size(216, 44);
            btnTrangChu.TabIndex = 1;
            btnTrangChu.Text = " Trang chủ";
            btnTrangChu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // lblTongQuan
            // 
            lblTongQuan.AutoSize = true;
            lblTongQuan.BackColor = Color.Transparent;
            lblTongQuan.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongQuan.ForeColor = Color.FromArgb(158, 174, 236);
            lblTongQuan.Location = new Point(12, 131);
            lblTongQuan.Name = "lblTongQuan";
            lblTongQuan.Size = new Size(74, 13);
            lblTongQuan.TabIndex = 0;
            lblTongQuan.Text = "TỔNG QUAN";
            lblTongQuan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(panel1);
            pnlLogo.Controls.Add(lblMoTaUngDung);
            pnlLogo.Controls.Add(lblTenUngDung);
            pnlLogo.Controls.Add(ptbLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(240, 100);
            pnlLogo.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(243, 36, 9);
            panel1.Location = new Point(12, 94);
            panel1.Name = "panel1";
            panel1.Size = new Size(216, 3);
            panel1.TabIndex = 3;
            // 
            // lblMoTaUngDung
            // 
            lblMoTaUngDung.AutoSize = true;
            lblMoTaUngDung.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoTaUngDung.ForeColor = Color.FromArgb(158, 174, 236);
            lblMoTaUngDung.Location = new Point(82, 59);
            lblMoTaUngDung.Name = "lblMoTaUngDung";
            lblMoTaUngDung.Size = new Size(139, 15);
            lblMoTaUngDung.TabIndex = 2;
            lblMoTaUngDung.Text = "MANAGEMENT SYSTEM";
            // 
            // lblTenUngDung
            // 
            lblTenUngDung.AutoSize = true;
            lblTenUngDung.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenUngDung.ForeColor = Color.White;
            lblTenUngDung.ImageAlign = ContentAlignment.TopLeft;
            lblTenUngDung.Location = new Point(82, 27);
            lblTenUngDung.Name = "lblTenUngDung";
            lblTenUngDung.Size = new Size(135, 25);
            lblTenUngDung.TabIndex = 1;
            lblTenUngDung.Text = "TLU PARKING";
            lblTenUngDung.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ptbLogo
            // 
            ptbLogo.BackColor = Color.White;
            ptbLogo.ErrorImage = null;
            ptbLogo.Image = (Image)resources.GetObject("ptbLogo.Image");
            ptbLogo.Location = new Point(12, 19);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Size = new Size(64, 64);
            ptbLogo.TabIndex = 0;
            ptbLogo.TabStop = false;
            ptbLogo.WaitOnLoad = true;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblMoTaManHinh);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(pnlLine);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1184, 64);
            pnlHeader.TabIndex = 1;
            // 
            // lblMoTaManHinh
            // 
            lblMoTaManHinh.Anchor = AnchorStyles.Left;
            lblMoTaManHinh.AutoSize = true;
            lblMoTaManHinh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoTaManHinh.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTaManHinh.Location = new Point(23, 36);
            lblMoTaManHinh.Name = "lblMoTaManHinh";
            lblMoTaManHinh.Size = new Size(204, 17);
            lblMoTaManHinh.TabIndex = 2;
            lblMoTaManHinh.Text = "Tổng quan hoạt động bãi đỗ xe";
            lblMoTaManHinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Left;
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.White;
            lblTieuDe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(0, 0, 102);
            lblTieuDe.Location = new Point(20, 8);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(123, 25);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "TRANG CHỦ";
            lblTieuDe.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlLine
            // 
            pnlLine.BackColor = Color.FromArgb(243, 36, 9);
            pnlLine.Dock = DockStyle.Bottom;
            pnlLine.ForeColor = Color.Cornsilk;
            pnlLine.Location = new Point(0, 59);
            pnlLine.Name = "pnlLine";
            pnlLine.Size = new Size(1184, 5);
            pnlLine.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 245, 247);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1184, 797);
            pnlContent.TabIndex = 2;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1424, 861);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE";
            Load += frmMain_Load;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlLogo;
        private Label lblTongQuan;
        private Button btnTrangChu;
        private Label lblNghiepVu;
        private Label lblQuanLyDanhMuc;
        private Button btnGhiNhanXeVao;
        private Button btnQuanLyBangGia;
        private Button btnQuanLyLoaiXe;
        private Button btnQuanLyPhuongTien;
        private Label lblBaoCao;
        private Button btnThongKe;
        private Button btnQuanLyVeXe;
        private Button btnGhiNhanXeRa;
        private Button btnThoat;
        private Panel pnlLine;
        private PictureBox ptbLogo;
        private Label lblMoTaUngDung;
        private Label lblTenUngDung;
        private Panel panel1;
        private Label lblTieuDe;
        private Label lblMoTaManHinh;
    }
}
