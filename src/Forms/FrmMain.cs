using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms
{
    public class FrmMain : Form
    {
        private Panel pnlHeader;
        private Label lblApp;
        private Label lblUser;
        private Button btnDangXuat;
        private Panel pnlCenter;
        private Panel[] cards;
        private Label[] cardTitles;
        private Button[] cardButtons;

        private float lastAppFont = -1F;
        private float lastUserFont = -1F;
        private float lastTitleFont = -1F;
        private float lastBtnFont = -1F;

        public FrmMain()
        {
            Text = "HỆ THỐNG QUẢN LÝ QUÁN CAFE - TRÀ SỮA (TRANG CHỦ)";
            Size = new Size(1060, 560);
            MinimumSize = new Size(940, 460);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(44, 48, 56);
            DoubleBuffered = true;

            BackgroundImage = global::hoccsharp.Properties.Resources.CafeBackground;
            BackgroundImageLayout = ImageLayout.Stretch;

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(44, 48, 56),
                Padding = new Padding(24, 0, 24, 0)
            };
            BatDoubleBuffer(pnlHeader);

            lblApp = new Label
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
                Padding = new Padding(0, 15, 0, 0),
                BackColor = Color.Transparent
            };
            BatDoubleBuffer(pnlRight);

            lblUser = new Label
            {
                Text = $"Xin chào: {FrmDangNhap.TenNhanVienHienTai} ({FrmDangNhap.ChucVuHienTai})",
                ForeColor = Color.Bisque,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 16, 0)
            };

            btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(105, 34),
                Cursor = Cursors.Hand
            };
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.Click += (_, _) => Application.Restart();

            pnlRight.Controls.Add(lblUser);
            pnlRight.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(pnlRight);
            pnlHeader.Controls.Add(lblApp);

            pnlCenter = new Panel
            {
                BackColor = Color.Transparent
            };
            BatDoubleBuffer(pnlCenter);

            cards = new Panel[3];
            cardTitles = new Label[3];
            cardButtons = new Button[9];

            cards[0] = TaoCotChucNang(
                0,
                "PHẦN 1: BÁN HÀNG & KHÁCH HÀNG (TV01)",
                Color.SteelBlue,
                ("1. Lập Hóa đơn & Order (POS)", () => new FrmLapHoaDonPOS().ShowDialog()),
                ("2. Quản lý Hóa đơn & Thanh toán", () => new FrmQuanLyHoaDon().ShowDialog()),
                ("3. Khách hàng & Tích điểm", () => new FrmKhachHangTichDiem().ShowDialog())
            );

            cards[1] = TaoCotChucNang(
                1,
                "PHẦN 2: THỰC ĐƠN & KHO (TV02)",
                Color.SeaGreen,
                ("1. Quản lý Danh mục Đồ uống", () => new FrmDanhMucMon().ShowDialog()),
                ("2. Quản lý Thực đơn & Giá bán", () => new FrmQuanLyMonAn().ShowDialog()),
                ("3. Quản lý Kho & Nhập nguyên liệu", () => new FrmKhoNguyenLieu().ShowDialog())
            );

            cards[2] = TaoCotChucNang(
                2,
                "PHẦN 3: BÀN, NHÂN SỰ & BÁO CÁO (TV03)",
                Color.DarkSlateBlue,
                ("1. Quản lý Sơ đồ Bàn Cafe", () => new FrmQuanLyBan().ShowDialog()),
                ("2. Quản lý Nhân viên & Tài khoản", () => new FrmQuanLyNhanVien().ShowDialog()),
                ("3. Báo cáo Thống kê Doanh thu", () => new FrmThongKe().ShowDialog())
            );

            pnlCenter.Controls.AddRange(cards);
            Controls.Add(pnlCenter);
            Controls.Add(pnlHeader);

            Resize += (_, _) => CapNhatBoCuc();
            Load += (_, _) => CapNhatBoCuc();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private static void BatDoubleBuffer(Control ctrl)
        {
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                ctrl,
                new object[] { true }
            );
        }

        private Panel TaoCotChucNang(
            int colIndex,
            string title,
            Color btnColor,
            params (string Text, Action OnClick)[] items)
        {
            var card = new Panel
            {
                BackColor = Color.FromArgb(150, 22, 19, 17)
            };
            BatDoubleBuffer(card);

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            cardTitles[colIndex] = lblTitle;
            card.Controls.Add(lblTitle);

            for (int i = 0; i < items.Length; i++)
            {
                var btn = new Button
                {
                    Text = items[i].Text,
                    BackColor = btnColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(btnColor, 0.15F);

                var action = items[i].OnClick;
                btn.Click += (_, _) => action();

                int btnIndex = colIndex * 3 + i;
                cardButtons[btnIndex] = btn;
                card.Controls.Add(btn);
            }

            return card;
        }

        private void CapNhatBoCuc()
        {
            if (pnlCenter == null || cards == null || cards[0] == null) return;

            SuspendLayout();
            pnlCenter.SuspendLayout();

            float scale = Math.Clamp(ClientSize.Width / 1060F, 0.9F, 1.35F);

            int headerH = Math.Clamp((int)Math.Round(64 * scale), 60, 82);
            pnlHeader.Height = headerH;

            float appFontSize = (float)Math.Round(Math.Clamp(14F * scale, 13F, 18.5F), 1);
            float userFontSize = (float)Math.Round(Math.Clamp(10F * scale, 9.5F, 13F), 1);

            if (Math.Abs(appFontSize - lastAppFont) >= 0.1F)
            {
                lastAppFont = appFontSize;
                lblApp.Font = new Font("Segoe UI", appFontSize, FontStyle.Bold);
            }

            if (Math.Abs(userFontSize - lastUserFont) >= 0.1F)
            {
                lastUserFont = userFontSize;
                lblUser.Font = new Font("Segoe UI", userFontSize, FontStyle.Bold);
                btnDangXuat.Font = new Font("Segoe UI", userFontSize, FontStyle.Bold);
            }

            btnDangXuat.Size = new Size((int)(105 * scale), (int)(34 * scale));

            int gap = Math.Clamp((int)Math.Round(20 * scale), 14, 30);
            int padX = (int)Math.Round(18 * scale);
            int padY = (int)Math.Round(14 * scale);
            int titleH = (int)Math.Round(30 * scale);
            int btnH = Math.Clamp((int)Math.Round(56 * scale), 50, 76);
            int btnGap = (int)Math.Round(10 * scale);

            int cardH = padY + titleH + (int)Math.Round(6 * scale) + (btnH * 3) + (btnGap * 2) + padY;

            int availW = Math.Max(660, ClientSize.Width - (int)Math.Round(56 * scale));
            int maxCenterW = (int)Math.Round(1240 * scale);
            int centerW = Math.Min(availW, maxCenterW);
            int colW = Math.Max(200, (centerW - gap * 2) / 3);
            centerW = colW * 3 + gap * 2;

            pnlCenter.Size = new Size(centerW, cardH);

            int availH = Math.Max(cardH, ClientSize.Height - headerH);
            int centerX = Math.Max(16, (ClientSize.Width - centerW) / 2);
            int centerY = headerH + Math.Max(14, (availH - cardH) / 2);
            pnlCenter.Location = new Point(centerX, centerY);

            float titleFontSize = (float)Math.Round(Math.Clamp(9.5F * scale, 9F, 12.5F), 1);
            float btnFontSize = (float)Math.Round(Math.Clamp(9.5F * scale, 9F, 12.5F), 1);
            int innerW = Math.Max(160, colW - padX * 2);
            int btnStartY = padY + titleH + (int)Math.Round(6 * scale);

            bool updateTitleFont = Math.Abs(titleFontSize - lastTitleFont) >= 0.1F;
            bool updateBtnFont = Math.Abs(btnFontSize - lastBtnFont) >= 0.1F;
            if (updateTitleFont) lastTitleFont = titleFontSize;
            if (updateBtnFont) lastBtnFont = btnFontSize;

            for (int c = 0; c < 3; c++)
            {
                var card = cards[c];
                card.SuspendLayout();
                card.Size = new Size(colW, cardH);
                card.Location = new Point(c * (colW + gap), 0);

                var lblTitle = cardTitles[c];
                if (updateTitleFont)
                {
                    lblTitle.Font = new Font("Segoe UI", titleFontSize, FontStyle.Bold);
                }
                lblTitle.Location = new Point(padX, padY);
                lblTitle.Size = new Size(innerW, titleH);

                for (int i = 0; i < 3; i++)
                {
                    var btn = cardButtons[c * 3 + i];
                    if (updateBtnFont)
                    {
                        btn.Font = new Font("Segoe UI", btnFontSize, FontStyle.Bold);
                    }
                    btn.Size = new Size(innerW, btnH);
                    btn.Location = new Point(padX, btnStartY + i * (btnH + btnGap));
                }

                card.ResumeLayout(false);
            }

            pnlCenter.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}