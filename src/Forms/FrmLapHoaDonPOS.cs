using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DTO;

namespace QuanLyQuanAn.Forms
{
    public class FrmLapHoaDonPOS : Form
    {
        private readonly BanHangBUS _bus = new();
        private readonly MenuInventoryBUS _menuBus = new();
        private readonly List<ChiTietHoaDonDTO> _gioHang = new();

        private List<MonAnDTO> _danhSachMon = new();
        private string _danhMucDangChon = "Tất cả";

        private TextBox txtTimKiem = null!;
        private TextBox txtMaBan = null!;
        private TextBox txtMaKhachHang = null!;
        private NumericUpDown numSoLuong = null!;
        private FlowLayoutPanel pnlDanhMuc = null!;
        private FlowLayoutPanel pnlTheMon = null!;
        private DataGridView dgvGioHang = null!;
        private Label lblTongTien = null!;
        private Button btnXoaDong = null!;
        private Button btnLapHoaDon = null!;

        public FrmLapHoaDonPOS()
        {
            Text = "Lập Hóa Đơn / Order (POS)";
            Size = new Size(1240, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(244, 246, 248);

            KhoiTaoGiaoDien();
            TaiDuLieuBanDau();
        }

        private void KhoiTaoGiaoDien()
        {
            var pnlTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(44, 48, 56),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(14, 12, 14, 10)
            };

            var lblMaBan = new Label
            {
                Text = "Mã bàn:",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(0, 4, 6, 0)
            };
            txtMaBan = new TextBox
            {
                Width = 60,
                Text = "1",
                Margin = new Padding(0, 0, 18, 0)
            };

            var lblMaKh = new Label
            {
                Text = "Mã KH (tùy chọn):",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(0, 4, 6, 0)
            };
            txtMaKhachHang = new TextBox
            {
                Width = 95,
                Margin = new Padding(0, 0, 18, 0)
            };

            var lblSl = new Label
            {
                Text = "Số lượng:",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(0, 4, 6, 0)
            };
            numSoLuong = new NumericUpDown
            {
                Size = new Size(78, 25),
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                TextAlign = HorizontalAlignment.Right,
                Margin = new Padding(0, 0, 18, 0)
            };

            var lblTim = new Label
            {
                Text = "Tìm món:",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(0, 4, 6, 0)
            };
            txtTimKiem = new TextBox
            {
                Width = 220,
                Margin = new Padding(0, 0, 0, 0)
            };
            txtTimKiem.TextChanged += (_, _) => HienThiTheMon();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblMaBan, txtMaBan, lblMaKh, txtMaKhachHang,
                lblSl, numSoLuong, lblTim, txtTimKiem
            });

            var pnlDanhMucWrap = new Panel
            {
                Dock = DockStyle.Left,
                Width = 190,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblDm = new Label
            {
                Text = "DANH MỤC",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 64, 72)
            };

            pnlDanhMuc = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };

            pnlDanhMucWrap.Controls.Add(pnlDanhMuc);
            pnlDanhMucWrap.Controls.Add(lblDm);

            var pnlGioHangWrap = new Panel
            {
                Dock = DockStyle.Right,
                Width = 410,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var pnlGioHangHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36
            };

            var lblGioHang = new Label
            {
                Text = "HÓA ĐƠN HIỆN TẠI",
                Location = new Point(0, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 64, 72)
            };

            btnXoaDong = new Button
            {
                Text = "Xóa dòng",
                Location = new Point(285, 3),
                Size = new Size(100, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(235, 238, 242),
                Cursor = Cursors.Hand
            };
            btnXoaDong.Click += BtnXoaDong_Click;

            pnlGioHangHeader.Controls.Add(lblGioHang);
            pnlGioHangHeader.Controls.Add(btnXoaDong);

            var pnlGioHangBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 95,
                Padding = new Padding(0, 10, 0, 0)
            };

            lblTongTien = new Label
            {
                Text = "Tổng tiền: 0 VNĐ",
                Location = new Point(0, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 35, 42)
            };

            btnLapHoaDon = new Button
            {
                Text = "Lập Hóa Đơn",
                Dock = DockStyle.Bottom,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 144, 92),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLapHoaDon.FlatAppearance.BorderSize = 0;
            btnLapHoaDon.Click += BtnLapHoaDon_Click;

            pnlGioHangBottom.Controls.Add(lblTongTien);
            pnlGioHangBottom.Controls.Add(btnLapHoaDon);

            dgvGioHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false
            };

            pnlGioHangWrap.Controls.Add(dgvGioHang);
            pnlGioHangWrap.Controls.Add(pnlGioHangBottom);
            pnlGioHangWrap.Controls.Add(pnlGioHangHeader);

            var pnlMonWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var lblMon = new Label
            {
                Text = "DANH SÁCH MÓN (BẤM ĐỂ THÊM VÀO HÓA ĐƠN)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 64, 72)
            };

            pnlTheMon = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            pnlMonWrap.Controls.Add(pnlTheMon);
            pnlMonWrap.Controls.Add(lblMon);

            Controls.Add(pnlMonWrap);
            Controls.Add(pnlDanhMucWrap);
            Controls.Add(pnlGioHangWrap);
            Controls.Add(pnlTop);
        }

        private void TaiDuLieuBanDau()
        {
            try
            {
                _danhSachMon = _menuBus.LayDanhSachMonAn();
                TaiNutDanhMuc();
                HienThiTheMon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiNutDanhMuc()
        {
            pnlDanhMuc.Controls.Clear();

            var danhMucs = new List<string> { "Tất cả" };
            var nhomTuDb = _danhSachMon
                .Select(m => m.GetType().GetProperty("TenDanhMuc")?.GetValue(m)?.ToString()
                          ?? m.GetType().GetProperty("DanhMuc")?.GetValue(m)?.ToString()
                          ?? string.Empty)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s);

            danhMucs.AddRange(nhomTuDb);

            foreach (var dm in danhMucs)
            {
                bool dangChon = string.Equals(dm, _danhMucDangChon, StringComparison.OrdinalIgnoreCase);
                var btn = new Button
                {
                    Text = dm,
                    Width = 162,
                    Height = 38,
                    Margin = new Padding(0, 0, 0, 6),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = dangChon ? Color.FromArgb(46, 110, 166) : Color.FromArgb(245, 247, 250),
                    ForeColor = dangChon ? Color.White : Color.FromArgb(35, 38, 44),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(215, 220, 226);
                string tenDanhMuc = dm;
                btn.Click += (_, _) =>
                {
                    _danhMucDangChon = tenDanhMuc;
                    TaiNutDanhMuc();
                    HienThiTheMon();
                };
                pnlDanhMuc.Controls.Add(btn);
            }
        }

        private void HienThiTheMon()
        {
            pnlTheMon.SuspendLayout();
            pnlTheMon.Controls.Clear();

            string tuKhoa = txtTimKiem.Text.Trim().ToLowerInvariant();

            var locMon = _danhSachMon.Where(m =>
            {
                string dm = m.GetType().GetProperty("TenDanhMuc")?.GetValue(m)?.ToString()
                         ?? m.GetType().GetProperty("DanhMuc")?.GetValue(m)?.ToString()
                         ?? string.Empty;

                bool hopDanhMuc = _danhMucDangChon == "Tất cả"
                               || string.Equals(dm, _danhMucDangChon, StringComparison.OrdinalIgnoreCase);

                bool hopTimKiem = string.IsNullOrEmpty(tuKhoa)
                               || (m.TenMon?.ToLowerInvariant().Contains(tuKhoa) ?? false);

                return hopDanhMuc && hopTimKiem;
            });

            foreach (var mon in locMon)
            {
                var card = new Button
                {
                    Text = $"{mon.TenMon}\n{mon.DonGia:N0} VNĐ",
                    Size = new Size(158, 86),
                    Margin = new Padding(0, 0, 10, 10),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(30, 35, 42),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Tag = mon
                };
                card.FlatAppearance.BorderColor = Color.FromArgb(208, 214, 222);
                card.Click += (_, _) => ThemMonVaoHoaDon(mon);
                pnlTheMon.Controls.Add(card);
            }

            pnlTheMon.ResumeLayout();
        }

        private void ThemMonVaoHoaDon(MonAnDTO mon)
        {
            int soLuong = (int)numSoLuong.Value;
            var tonTai = _gioHang.FirstOrDefault(x => x.MaMon == mon.MaMon);
            if (tonTai != null)
            {
                tonTai.SoLuong += soLuong;
            }
            else
            {
                _gioHang.Add(new ChiTietHoaDonDTO
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    SoLuong = soLuong,
                    DonGiaBan = mon.DonGia
                });
            }

            numSoLuong.Value = 1;
            CapNhatGioHang();
        }

        private void BtnXoaDong_Click(object? sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.Index < 0)
                return;

            int idx = dgvGioHang.CurrentRow.Index;
            if (idx < _gioHang.Count)
            {
                _gioHang.RemoveAt(idx);
                CapNhatGioHang();
            }
        }

        private void CapNhatGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang.Select(x => new
            {
                x.TenMon,
                x.SoLuong,
                x.DonGiaBan,
                x.ThanhTien
            }).ToList();

            decimal tong = _gioHang.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"Tổng tiền: {tong:N0} VNĐ";
        }

        private void BtnLapHoaDon_Click(object? sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một món vào hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int maBan = int.TryParse(txtMaBan.Text.Trim(), out int b) && b > 0 ? b : 1;
                int? maKh = int.TryParse(txtMaKhachHang.Text.Trim(), out int kh) && kh > 0 ? kh : null;
                decimal tongTien = _gioHang.Sum(x => x.ThanhTien);

                var hd = new HoaDonDTO
                {
                    MaBan = maBan,
                    MaNV = 1,
                    MaKH = maKh,
                    NgayLap = DateTime.Now,
                    TongTien = tongTien,
                    GiamGia = 0,
                    TrangThai = "Chưa thanh toán"
                };

                int maHdMoi = _bus.LapHoaDon(hd, _gioHang);
                MessageBox.Show($"Lập hóa đơn thành công! Mã hóa đơn: {maHdMoi}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _gioHang.Clear();
                CapNhatGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}