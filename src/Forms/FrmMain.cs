using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms
{
    public class FrmMain : Form
    {
        public FrmMain()
        {
            Text = "HỆ THỐNG QUẢN LÝ QUÁN CAFE - TRÀ SỮA (TRANG CHỦ)";
            Size = new Size(1060, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 239, 230);

            BackgroundImage = global::hoccsharp.Properties.Resources.CafeBackground;
            BackgroundImageLayout = ImageLayout.Stretch;

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(78, 52, 46),
                Padding = new Padding(20, 0, 20, 0)
            };

            var lblApp = new Label
            {
                Text = "QUẢN LÝ QUÁN CAFE & TRÀ SỮA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true
            };

            var pnlRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 16, 0, 0),
                BackColor = Color.Transparent
            };

            var lblUser = new Label
            {
                Text = $"Xin chào: {FrmDangNhap.TenNhanVienHienTai} ({FrmDangNhap.ChucVuHienTai})",
                ForeColor = Color.Bisque,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 15, 0)
            };

            var btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(105, 32),
                Cursor = Cursors.Hand
            };
            btnDangXuat.Click += (_, _) => Application.Restart();

            pnlRight.Controls.Add(lblUser);
            pnlRight.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(pnlRight);
            pnlHeader.Controls.Add(lblApp);

            var grpPhan1 = TaoNhomChucNang("PHẦN 1: BÁN HÀNG & KHÁCH HÀNG (TV01)", 25);
            var btnP1_1 = TaoNut("1. Lập Hóa đơn & Order (POS)", 50, Color.SteelBlue);
            var btnP1_2 = TaoNut("2. Quản lý Hóa đơn & Thanh toán", 112, Color.SteelBlue);
            var btnP1_3 = TaoNut("3. Khách hàng & Tích điểm", 174, Color.SteelBlue);

            btnP1_1.Click += (_, _) => new FrmLapHoaDonPOS().ShowDialog();
            btnP1_2.Click += (_, _) => new FrmQuanLyHoaDon().ShowDialog();
            btnP1_3.Click += (_, _) => new FrmKhachHangTichDiem().ShowDialog();

            grpPhan1.Controls.AddRange(new Control[] { btnP1_1, btnP1_2, btnP1_3 });

            var grpPhan2 = TaoNhomChucNang("PHẦN 2: THỰC ĐƠN & KHO (TV02)", 365);
            var btnP2_1 = TaoNut("1. Quản lý Danh mục Đồ uống", 50, Color.SeaGreen);
            var btnP2_2 = TaoNut("2. Quản lý Thực đơn & Giá bán", 112, Color.SeaGreen);
            var btnP2_3 = TaoNut("3. Quản lý Kho & Nhập nguyên liệu", 174, Color.SeaGreen);

            btnP2_1.Click += (_, _) => new FrmDanhMucMon().ShowDialog();
            btnP2_2.Click += (_, _) => new FrmQuanLyMonAn().ShowDialog();
            btnP2_3.Click += (_, _) => new FrmKhoNguyenLieu().ShowDialog();

            grpPhan2.Controls.AddRange(new Control[] { btnP2_1, btnP2_2, btnP2_3 });

            var grpPhan3 = TaoNhomChucNang("PHẦN 3: BÀN, NHÂN SỰ & BÁO CÁO (TV03)", 705);
            var btnP3_1 = TaoNut("1. Quản lý Sơ đồ Bàn Cafe", 50, Color.DarkSlateBlue);
            var btnP3_2 = TaoNut("2. Quản lý Nhân viên & Tài khoản", 112, Color.DarkSlateBlue);
            var btnP3_3 = TaoNut("3. Báo cáo Thống kê Doanh thu", 174, Color.DarkSlateBlue);

            btnP3_1.Click += (_, _) => new FrmQuanLyBan().ShowDialog();
            btnP3_2.Click += (_, _) => new FrmQuanLyNhanVien().ShowDialog();
            btnP3_3.Click += (_, _) => new FrmThongKe().ShowDialog();

            grpPhan3.Controls.AddRange(new Control[] { btnP3_1, btnP3_2, btnP3_3 });

            Controls.AddRange(new Control[] { pnlHeader, grpPhan1, grpPhan2, grpPhan3 });
        }

        private static Panel TaoNhomChucNang(string title, int x)
        {
            var pnl = new Panel
            {
                Location = new Point(x, 88),
                Size = new Size(320, 248),
                BackColor = Color.FromArgb(145, 25, 22, 20),
                Padding = new Padding(12)
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(16, 14),
                Size = new Size(288, 26),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        private static Button TaoNut(string text, int y, Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(20, y),
                Size = new Size(280, 48),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(bgColor, 0.15f);

            return btn;
        }
    }
}