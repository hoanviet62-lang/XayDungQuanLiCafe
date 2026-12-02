using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL;

namespace QuanLyQuanAn.Forms
{
    public class FrmQuanLyHoaDon : Form
    {
        private const int SoLuongHienThiMacDinh = 6;

        private readonly BanHangBUS _bus = new();

        private TextBox txtMaHd = null!;
        private TextBox txtMaBan = null!;
        private ComboBox cboTrangThai = null!;
        private FlowLayoutPanel pnlDanhSachDon = null!;
        private DataGridView dgvChiTiet = null!;
        private RadioButton rdoTienMat = null!;
        private RadioButton rdoChuyenKhoan = null!;
        private NumericUpDown numGiamGia = null!;
        private Label lblTongGoc = null!;
        private Label lblCanThanhToan = null!;
        private Button btnXacNhanThanhToan = null!;

        private List<HoaDonItem> _danhSachHoaDon = new();
        private HoaDonItem? _donDangChon;
        private Button? _nutDonDangChon;

        private sealed class HoaDonItem
        {
            public int MaHD { get; set; }
            public int MaBan { get; set; }
            public DateTime NgayLap { get; set; }
            public decimal TongTien { get; set; }
            public decimal GiamGia { get; set; }
            public string TrangThai { get; set; } = "Chưa thanh toán";
        }

        public FrmQuanLyHoaDon()
        {
            Text = "Quản Lý Hóa Đơn & Thanh Toán";
            Size = new Size(1240, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(244, 246, 248);

            KhoiTaoGiaoDien();
            TaiDanhSachHoaDon(gioiHanMacDinh: true);
        }

        private void KhoiTaoGiaoDien()
        {
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(44, 48, 56),
                Padding = new Padding(14, 10, 14, 10)
            };

            var lblMaHd = new Label { Text = "Mã HĐ:", ForeColor = Color.White, Location = new Point(16, 19), AutoSize = true };
            txtMaHd = new TextBox { Location = new Point(74, 16), Width = 80 };

            var lblMaBan = new Label { Text = "Mã bàn:", ForeColor = Color.White, Location = new Point(172, 19), AutoSize = true };
            txtMaBan = new TextBox { Location = new Point(234, 16), Width = 80 };

            var lblTt = new Label { Text = "Trạng thái:", ForeColor = Color.White, Location = new Point(332, 19), AutoSize = true };
            cboTrangThai = new ComboBox
            {
                Location = new Point(410, 16),
                Width = 185,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Chưa thanh toán", "Đã thanh toán" });
            cboTrangThai.SelectedIndex = 0;

            var btnTim = new Button
            {
                Text = "Tìm kiếm",
                Location = new Point(612, 14),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 120, 184),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnTim.FlatAppearance.BorderSize = 0;
            btnTim.Click += (_, _) => ApDungBoLoc(gioiHanMacDinh: false);

            var btnLamMoi = new Button
            {
                Text = "Làm mới",
                Location = new Point(722, 14),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 234, 240),
                ForeColor = Color.FromArgb(30, 35, 42),
                Cursor = Cursors.Hand
            };
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.Click += (_, _) =>
            {
                txtMaHd.Clear();
                txtMaBan.Clear();
                cboTrangThai.SelectedIndex = 0;
                TaiDanhSachHoaDon(gioiHanMacDinh: true);
            };

            pnlTop.Controls.AddRange(new Control[]
            {
                lblMaHd, txtMaHd, lblMaBan, txtMaBan, lblTt, cboTrangThai, btnTim, btnLamMoi
            });

            var pnlTrai = new Panel
            {
                Dock = DockStyle.Left,
                Width = 540,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var lblDsDon = new Label
            {
                Text = "DANH SÁCH HÓA ĐƠN",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 60, 68)
            };

            pnlDanhSachDon = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            pnlTrai.Controls.Add(pnlDanhSachDon);
            pnlTrai.Controls.Add(lblDsDon);

            var pnlPhai = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var pnlThanhToan = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 205,
                BackColor = Color.White
            };

            var pnlPttt = new FlowLayoutPanel
            {
                Location = new Point(16, 12),
                Size = new Size(520, 32),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var lblPttt = new Label
            {
                Text = "Hình thức thanh toán:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 6, 14, 0)
            };

            rdoTienMat = new RadioButton
            {
                Text = "Tiền mặt",
                AutoSize = true,
                Checked = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 18, 0)
            };

            rdoChuyenKhoan = new RadioButton
            {
                Text = "Chuyển khoản",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 0)
            };

            pnlPttt.Controls.AddRange(new Control[] { lblPttt, rdoTienMat, rdoChuyenKhoan });

            var lblGiam = new Label
            {
                Text = "Giảm giá (VNĐ):",
                Location = new Point(16, 52),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            numGiamGia = new NumericUpDown
            {
                Location = new Point(185, 49),
                Size = new Size(160, 26),
                Maximum = 100000000,
                Increment = 5000,
                TextAlign = HorizontalAlignment.Right
            };
            numGiamGia.ValueChanged += (_, _) => CapNhatSoTienCanTra();

            lblTongGoc = new Label
            {
                Text = "Tiền hàng: 0 VNĐ",
                Location = new Point(16, 88),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 70, 78)
            };

            lblCanThanhToan = new Label
            {
                Text = "Tổng thanh toán: 0 VNĐ",
                Location = new Point(16, 118),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 144, 92)
            };

            btnXacNhanThanhToan = new Button
            {
                Text = "Xác nhận thanh toán",
                Location = new Point(16, 152),
                Size = new Size(210, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 144, 92),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXacNhanThanhToan.FlatAppearance.BorderSize = 0;
            btnXacNhanThanhToan.Click += BtnXacNhanThanhToan_Click;

            pnlThanhToan.Controls.AddRange(new Control[]
            {
                pnlPttt, lblGiam, numGiamGia, lblTongGoc, lblCanThanhToan, btnXacNhanThanhToan
            });

            var pnlChiTietWrap = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var lblCt = new Label
            {
                Text = "CHI TIẾT HÓA ĐƠN ĐANG CHỌN",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 60, 68)
            };

            dgvChiTiet = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false
            };

            pnlChiTietWrap.Controls.Add(dgvChiTiet);
            pnlChiTietWrap.Controls.Add(lblCt);

            pnlPhai.Controls.Add(pnlChiTietWrap);
            pnlPhai.Controls.Add(pnlThanhToan);

            Controls.Add(pnlPhai);
            Controls.Add(pnlTrai);
            Controls.Add(pnlTop);
        }

        private void TaiDanhSachHoaDon(bool gioiHanMacDinh)
        {
            try
            {
                _danhSachHoaDon = LayHoaDonTuBusHoacSql();
                ApDungBoLoc(gioiHanMacDinh);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<HoaDonItem> LayHoaDonTuBusHoacSql()
        {
            MethodInfo? mi = _bus.GetType().GetMethod("LayDanhSachHoaDon")
                          ?? _bus.GetType().GetMethod("GetDanhSachHoaDon");
            if (mi != null && mi.GetParameters().Length == 0)
            {
                var raw = mi.Invoke(_bus, null) as System.Collections.IEnumerable;
                if (raw != null)
                {
                    var list = new List<HoaDonItem>();
                    foreach (var obj in raw)
                    {
                        if (obj == null) continue;
                        var t = obj.GetType();
                        list.Add(new HoaDonItem
                        {
                            MaHD = Convert.ToInt32(t.GetProperty("MaHD")?.GetValue(obj) ?? 0),
                            MaBan = Convert.ToInt32(t.GetProperty("MaBan")?.GetValue(obj) ?? 0),
                            NgayLap = Convert.ToDateTime(t.GetProperty("NgayLap")?.GetValue(obj) ?? DateTime.Now),
                            TongTien = Convert.ToDecimal(t.GetProperty("TongTien")?.GetValue(obj) ?? 0m),
                            GiamGia = Convert.ToDecimal(t.GetProperty("GiamGia")?.GetValue(obj) ?? 0m),
                            TrangThai = t.GetProperty("TrangThai")?.GetValue(obj)?.ToString() ?? "Chưa thanh toán"
                        });
                    }
                    return list.OrderByDescending(x => x.MaHD).ToList();
                }
            }

            var result = new List<HoaDonItem>();
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT MaHD, MaBan, NgayLap, TongTien, ISNULL(GiamGia, 0) AS GiamGia, ISNULL(TrangThai, N'Chưa thanh toán') AS TrangThai FROM HoaDon ORDER BY MaHD DESC",
                conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new HoaDonItem
                {
                    MaHD = reader.GetInt32(0),
                    MaBan = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    NgayLap = reader.IsDBNull(2) ? DateTime.Now : reader.GetDateTime(2),
                    TongTien = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3),
                    GiamGia = reader.IsDBNull(4) ? 0m : reader.GetDecimal(4),
                    TrangThai = reader.IsDBNull(5) ? "Chưa thanh toán" : reader.GetString(5)
                });
            }
            return result;
        }

        private void ApDungBoLoc(bool gioiHanMacDinh)
        {
            IEnumerable<HoaDonItem> query = _danhSachHoaDon;

            if (int.TryParse(txtMaHd.Text.Trim(), out int maHd) && maHd > 0)
                query = query.Where(x => x.MaHD == maHd);

            if (int.TryParse(txtMaBan.Text.Trim(), out int maBan) && maBan > 0)
                query = query.Where(x => x.MaBan == maBan);

            string tt = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";
            if (tt != "Tất cả")
                query = query.Where(x => string.Equals(x.TrangThai.Trim(), tt, StringComparison.OrdinalIgnoreCase));

            if (gioiHanMacDinh && string.IsNullOrWhiteSpace(txtMaHd.Text) && string.IsNullOrWhiteSpace(txtMaBan.Text) && tt == "Tất cả")
                query = query.Take(SoLuongHienThiMacDinh);

            var filtered = query.ToList();
            HienThiTheHoaDon(filtered);

            if (filtered.Count > 0)
                ChonHoaDon(filtered[0], null);
            else
            {
                _donDangChon = null;
                dgvChiTiet.DataSource = null;
                lblTongGoc.Text = "Tiền hàng: 0 VNĐ";
                lblCanThanhToan.Text = "Tổng thanh toán: 0 VNĐ";
            }
        }

        private void HienThiTheHoaDon(List<HoaDonItem> items)
        {
            pnlDanhSachDon.SuspendLayout();
            pnlDanhSachDon.Controls.Clear();
            _nutDonDangChon = null;

            foreach (var hd in items)
            {
                bool daThanhToan = hd.TrangThai.Contains("Đã", StringComparison.OrdinalIgnoreCase);
                string badge = daThanhToan ? "[Đã thanh toán]" : "[Chưa thanh toán]";

                var card = new Button
                {
                    Text = $"#{hd.MaHD}  •  Bàn {hd.MaBan}  •  {hd.NgayLap:dd/MM HH:mm}\n{hd.TongTien:N0} VNĐ   {badge}",
                    Width = 500,
                    Height = 62,
                    Margin = new Padding(6, 6, 6, 0),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.White,
                    ForeColor = daThanhToan ? Color.FromArgb(46, 125, 50) : Color.FromArgb(30, 35, 42),
                    Cursor = Cursors.Hand,
                    Tag = hd
                };
                card.FlatAppearance.BorderColor = Color.FromArgb(215, 220, 226);
                card.Click += (s, _) => ChonHoaDon(hd, s as Button);
                pnlDanhSachDon.Controls.Add(card);
            }

            pnlDanhSachDon.ResumeLayout();
        }

        private void ChonHoaDon(HoaDonItem hd, Button? clickedBtn)
        {
            _donDangChon = hd;

            if (_nutDonDangChon != null)
                _nutDonDangChon.BackColor = Color.White;

            if (clickedBtn == null)
            {
                clickedBtn = pnlDanhSachDon.Controls
                    .OfType<Button>()
                    .FirstOrDefault(b => (b.Tag as HoaDonItem)?.MaHD == hd.MaHD);
            }

            if (clickedBtn != null)
            {
                clickedBtn.BackColor = Color.FromArgb(227, 240, 253);
                _nutDonDangChon = clickedBtn;
            }

            numGiamGia.Value = Math.Min(numGiamGia.Maximum, Math.Max(0, hd.GiamGia));
            TaiChiTietHoaDon(hd.MaHD);
            CapNhatSoTienCanTra();
        }

        private void TaiChiTietHoaDon(int maHd)
        {
            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"SELECT ct.MaMon, m.TenMon, ct.SoLuong, ct.DonGiaBan, (ct.SoLuong * ct.DonGiaBan) AS ThanhTien
                      FROM ChiTietHoaDon ct
                      LEFT JOIN MonAn m ON ct.MaMon = m.MaMon
                      WHERE ct.MaHD = @MaHD",
                    conn);
                cmd.Parameters.AddWithValue("@MaHD", maHd);
                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvChiTiet.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatSoTienCanTra()
        {
            if (_donDangChon == null)
                return;

            decimal tienHang = _donDangChon.TongTien;
            decimal giam = numGiamGia.Value;
            decimal canTra = Math.Max(0, tienHang - giam);

            lblTongGoc.Text = $"Tiền hàng: {tienHang:N0} VNĐ";
            lblCanThanhToan.Text = $"Tổng thanh toán: {canTra:N0} VNĐ";
        }

        private void BtnXacNhanThanhToan_Click(object? sender, EventArgs e)
        {
            if (_donDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn cần thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_donDangChon.TrangThai.Contains("Đã", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Hóa đơn này đã được thanh toán trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                decimal giam = numGiamGia.Value;
                decimal canTra = Math.Max(0, _donDangChon.TongTien - giam);
                string hinhThuc = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt";

                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"UPDATE HoaDon
                      SET TrangThai = N'Đã thanh toán',
                          GiamGia = @GiamGia,
                          TongTien = @TongTien
                      WHERE MaHD = @MaHD",
                    conn);
                cmd.Parameters.AddWithValue("@GiamGia", giam);
                cmd.Parameters.AddWithValue("@TongTien", canTra);
                cmd.Parameters.AddWithValue("@MaHD", _donDangChon.MaHD);
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    $"Thanh toán thành công hóa đơn #{_donDangChon.MaHD} ({hinhThuc}) - Số tiền: {canTra:N0} VNĐ",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                int maHdVuaThanhToan = _donDangChon.MaHD;
                TaiDanhSachHoaDon(gioiHanMacDinh: false);
                var donMoi = _danhSachHoaDon.FirstOrDefault(x => x.MaHD == maHdVuaThanhToan);
                if (donMoi != null)
                    ChonHoaDon(donMoi, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}