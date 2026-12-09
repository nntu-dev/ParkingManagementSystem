using ParkingManagementSystem.Views;

namespace ParkingManagementSystem
{
    public partial class frmMain : Form
    {
        private Form formHienTai = null;
        private Button buttonHienTai = null;

        private Color mauMacDinh = Color.FromArgb(0, 0, 102);
        private Color mauDangChon = Color.FromArgb(243, 36, 9);
        public frmMain()
        {
            InitializeComponent();
        }

        // Hàm này để đổi màu của Button khi được select
        private void selectButton(Button btn)
        {
            if (buttonHienTai != null)
            {
                buttonHienTai.BackColor = mauMacDinh;
            }

            buttonHienTai = btn;
            buttonHienTai.BackColor = mauDangChon;
        }

        // Hàm này để mở form được chọn
        private void openForm(Form formCon, Button btn, string tieuDe, string moTa)
        {
            if (formHienTai != null)
            {
                formHienTai.Close(); // Đóng form cũ
            }

            formHienTai = formCon;

            formCon.TopLevel = false; // Cho phép form nằm trong panel
            //formCon.FormBorderStyle = FormBorderStyle.None; // Bỏ viền
            formCon.Dock = DockStyle.Fill; // Chiếm toàn bộ panel

            pnlContent.Controls.Clear(); // Xóa control còn lại trong panel
            pnlContent.Controls.Add(formCon);

            formCon.BringToFront();
            formCon.Show();

            selectButton(btn);

            lblTieuDe.Text = tieuDe;
            lblMoTaManHinh.Text = moTa;
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            openForm(new frmTrangChu(), btnTrangChu, "Trang chủ", "Tổng quan hoạt động bãi đỗ xe");
        }

        private void btnQuanLyPhuongTien_Click(object sender, EventArgs e)
        {
            openForm(new frmPhuongTien(), btnQuanLyPhuongTien, "Quản lý phương tiện", "Quản lý thông tin phương tiện trong hệ thống");
        }

        private void btnQuanLyLoaiXe_Click(object sender, EventArgs e)
        {
            openForm(new frmLoaiXe(), btnQuanLyLoaiXe, "Quản lý loại xe", "Quản lý danh mục các loại phương tiện");
        }

        private void btnQuanLyBangGia_Click(object sender, EventArgs e)
        {
            openForm(new frmBangGia(), btnQuanLyBangGia, "Quản lý bảng giá", "Thiết lập đơn giá gửi xe theo từng loại phương tiện");
        }

        private void btnGhiNhanXeVao_Click(object sender, EventArgs e)
        {
            openForm(new frmXeVao(), btnGhiNhanXeVao, "Ghi nhận xe vào", "Tiếp nhận phương tiện và tạo vé gửi xe");
        }

        private void btnGhiNhanXeRa_Click(object sender, EventArgs e)
        {
            openForm(new frmXeRa(), btnGhiNhanXeRa, "Ghi nhận xe ra", "Tra cứu vé, tính phí gửi xe và xác nhận thanh toán");
        }

        private void btnQuanLyVeXe_Click(object sender, EventArgs e)
        {
            openForm(new frmVeXe(), btnQuanLyVeXe, "Quản lý vé xe", "Tra cứu thông tin và lịch sử gửi xe");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            openForm(new frmThongKe(), btnThongKe, "Thống kê - Báo cáo", "Thống kê lượt xe ra/vào và doanh thu bãi đỗ xe");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát hệ thống không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Tự động mở formTrangChu khi run
        private void frmMain_Load(object sender, EventArgs e)
        {
            openForm(new frmTrangChu(), btnTrangChu, "Trang chủ", "Tổng quan hoạt động bãi đỗ xe");
        }
    }
}
