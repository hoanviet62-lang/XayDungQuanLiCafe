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

        private NumericUpDown numSoLuong = null!;
        private TextBox txtMaBan = null!;
        private TextBox txtMaKhachHang = null!;
        private DataGridView dgvMenu = null!;
        private DataGridView dgvGioHang = null!;
        private Label lblTongTien = null!;
        private Button btnThemMon = null!;
        private Button btnXoaMon = null!;
        private Button btnLapHoaDon = null!;

        public FrmLapHoaDonPOS()
        {
            Text = "Lập Hóa Đơn / Order (POS)";
            Size = new Size(1020, 600);
            StartPosition = FormStartPosition.CenterScreen;
            KhoiTaoGiaoDien();
            TaiDanhSachMon();
        }

        private void KhoiTaoGiaoDien()
        {
            var lblMaBan = new Label { Text = "Mã bàn:", Location = new Point(20, 20), AutoSize = true };
            txtMaBan = new TextBox { Location = new Point(85, 17), Width = 80, Text = "1" };

            var lblMaKh = new Label { Text = "Mã KH (tùy chọn):", Location = new Point(190, 20), AutoSize = true };
            txtMaKhachHang = new TextBox { Location = new Point(315, 17), Width = 120 };

            var lblSl = new Label { Text = "Số lượng:", Location = new Point(460, 20), AutoSize = true };
            numSoLuong = new NumericUpDown
            {
                Location = new Point(525, 17),
                Size = new Size(75, 25),
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                TextAlign = HorizontalAlignment.Right
            };

            btnThemMon = new Button { Text = "Thêm món", Location = new Point(620, 15), Size = new Size(110, 30) };
            btnThemMon.Click += BtnThemMon_Click;

            btnXoaMon = new Button { Text = "Xóa dòng", Location = new Point(740, 15), Size = new Size(110, 30) };
            btnXoaMon.Click += BtnXoaMon_Click;

            var lblMenu = new Label
            {
                Text = "Danh sách thực đơn (chọn món hoặc bấm đúp để thêm)",
                Location = new Point(20, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            dgvMenu = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(460, 390),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };
            dgvMenu.CellDoubleClick += (_, _) => ThemMonDangChon();

            var lblHoaDon = new Label
            {
                Text = "Chi tiết hóa đơn hiện tại",
                Location = new Point(500, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            dgvGioHang = new DataGridView
            {
                Location = new Point(500, 80),
                Size = new Size(485, 390),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };

            lblTongTien = new Label
            {
                Text = "Tổng tiền: 0 VNĐ",
                Location = new Point(20, 495),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            btnLapHoaDon = new Button
            {
                Text = "Lập Hóa Đơn",
                Location = new Point(825, 490),
                Size = new Size(160, 40)
            };
            btnLapHoaDon.Click += BtnLapHoaDon_Click;

            Controls.AddRange(new Control[]
            {
                lblMaBan, txtMaBan, lblMaKh, txtMaKhachHang,
                lblSl, numSoLuong, btnThemMon, btnXoaMon,
                lblMenu, dgvMenu, lblHoaDon, dgvGioHang,
                lblTongTien, btnLapHoaDon
            });
        }

        private void TaiDanhSachMon()
        {
            try
            {
                _danhSachMon = _menuBus.LayDanhSachMonAn();
                dgvMenu.DataSource = _danhSachMon.Select(m => new
                {
                    m.MaMon,
                    m.TenMon,
                    m.DonGia
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MonAnDTO? LayMonDangChon()
        {
            if (dgvMenu.CurrentRow == null || dgvMenu.CurrentRow.Index < 0)
                return null;

            int idx = dgvMenu.CurrentRow.Index;
            return idx < _danhSachMon.Count ? _danhSachMon[idx] : null;
        }

        private void ThemMonDangChon()
        {
            var mon = LayMonDangChon();
            if (mon == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong danh sách thực đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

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
            CapNhatBangVaTongTien();
        }

        private void BtnThemMon_Click(object? sender, EventArgs e)
        {
            ThemMonDangChon();
        }

        private void BtnXoaMon_Click(object? sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.Index < 0)
                return;

            int idx = dgvGioHang.CurrentRow.Index;
            if (idx < _gioHang.Count)
            {
                _gioHang.RemoveAt(idx);
                CapNhatBangVaTongTien();
            }
        }

        private void CapNhatBangVaTongTien()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang.Select(x => new
            {
                x.MaMon,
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
                MessageBox.Show("Vui lòng thêm ít nhất một món vào hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                CapNhatBangVaTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}