using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanAn.DAL;

namespace QuanLyQuanAn.Forms
{
    public class FrmKhachHangTichDiem : Form
    {
        private TextBox txtMaKh = null!;
        private TextBox txtTenKh = null!;
        private TextBox txtSdt = null!;
        private NumericUpDown numDiem = null!;
        private ComboBox cboHang = null!;
        private DataGridView dgvKhachHang = null!;

        public FrmKhachHangTichDiem()
        {
            Text = "Quản Lý Khách Hàng & Tích Điểm";
            Size = new Size(1160, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(244, 246, 248);

            KhoiTaoGiaoDien();
            TaiDanhSachKhachHang();
        }

        private void KhoiTaoGiaoDien()
        {
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(44, 48, 56),
                Padding = new Padding(16, 12, 16, 12)
            };

            var lblTitle = new Label
            {
                Text = "KHÁCH HÀNG & TÍCH ĐIỂM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 17)
            };
            pnlTop.Controls.Add(lblTitle);

            var pnlFormCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 132,
                BackColor = Color.White,
                Padding = new Padding(16, 14, 16, 14)
            };

            var pnlRow1 = new FlowLayoutPanel
            {
                Location = new Point(16, 16),
                Size = new Size(1100, 34),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var lblMa = new Label { Text = "Mã KH:", AutoSize = true, Margin = new Padding(0, 5, 6, 0) };
            txtMaKh = new TextBox { Width = 110, ReadOnly = false, Margin = new Padding(0, 0, 22, 0) };

            var lblTen = new Label { Text = "Tên KH:", AutoSize = true, Margin = new Padding(0, 5, 6, 0) };
            txtTenKh = new TextBox { Width = 240, Margin = new Padding(0, 0, 22, 0) };

            var lblSdt = new Label { Text = "SĐT:", AutoSize = true, Margin = new Padding(0, 5, 6, 0) };
            txtSdt = new TextBox { Width = 160, Margin = new Padding(0, 0, 0, 0) };

            pnlRow1.Controls.AddRange(new Control[] { lblMa, txtMaKh, lblTen, txtTenKh, lblSdt, txtSdt });

            var pnlRow2 = new FlowLayoutPanel
            {
                Location = new Point(16, 62),
                Size = new Size(1120, 42),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var lblDiem = new Label { Text = "Điểm:", AutoSize = true, Margin = new Padding(0, 8, 6, 0) };
            numDiem = new NumericUpDown
            {
                Size = new Size(110, 28),
                Minimum = 0,
                Maximum = 1000000,
                Increment = 10,
                TextAlign = HorizontalAlignment.Right,
                Margin = new Padding(0, 2, 22, 0)
            };

            var lblHang = new Label { Text = "Hạng:", AutoSize = true, Margin = new Padding(0, 8, 6, 0) };
            cboHang = new ComboBox
            {
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 26, 0)
            };
            cboHang.Items.AddRange(new object[] { "Thường", "Bạc", "Vàng", "Kim cương" });
            cboHang.SelectedIndex = 0;

            var btnThem = TaoNutThaoTac("Thêm", Color.FromArgb(24, 144, 92), Color.White);
            btnThem.Click += BtnThem_Click;

            var btnSua = TaoNutThaoTac("Sửa", Color.FromArgb(52, 120, 184), Color.White);
            btnSua.Click += BtnSua_Click;

            var btnXoa = TaoNutThaoTac("Xóa", Color.FromArgb(200, 65, 65), Color.White);
            btnXoa.Click += BtnXoa_Click;

            var btnLamMoi = TaoNutThaoTac("Làm mới", Color.FromArgb(232, 236, 241), Color.FromArgb(30, 35, 42));
            btnLamMoi.Click += (_, _) => LamMoiNhapLieu();

            pnlRow2.Controls.AddRange(new Control[]
            {
                lblDiem, numDiem, lblHang, cboHang,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            pnlFormCard.Controls.AddRange(new Control[] { pnlRow1, pnlRow2 });

            var pnlGridWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            dgvKhachHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 246);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 40, 48);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersHeight = 34;
            dgvKhachHang.RowTemplate.Height = 30;
            dgvKhachHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 252);
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;

            pnlGridWrap.Controls.Add(dgvKhachHang);

            Controls.Add(pnlGridWrap);
            Controls.Add(pnlFormCard);
            Controls.Add(pnlTop);
        }

        private static Button TaoNutThaoTac(string text, Color bgColor, Color foreColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(92, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TaiDanhSachKhachHang()
        {
            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"SELECT MaKH, TenKH, SoDienThoai, DiemTichLuy, HangThanhVien
                      FROM KhachHang
                      ORDER BY MaKH DESC",
                    conn);
                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvKhachHang.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKhachHang.Rows.Count)
                return;

            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
            txtMaKh.Text = row.Cells["MaKH"].Value?.ToString() ?? string.Empty;
            txtTenKh.Text = row.Cells["TenKH"].Value?.ToString() ?? string.Empty;
            txtSdt.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? string.Empty;

            if (decimal.TryParse(row.Cells["DiemTichLuy"].Value?.ToString(), out decimal diem))
                numDiem.Value = Math.Min(numDiem.Maximum, Math.Max(numDiem.Minimum, diem));
            else
                numDiem.Value = 0;

            string hang = row.Cells["HangThanhVien"].Value?.ToString() ?? "Thường";
            int idx = cboHang.FindStringExact(hang);
            cboHang.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void LamMoiNhapLieu()
        {
            txtMaKh.Clear();
            txtTenKh.Clear();
            txtSdt.Clear();
            numDiem.Value = 0;
            cboHang.SelectedIndex = 0;
            txtMaKh.Focus();
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKh.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();

                bool coMaKh = int.TryParse(txtMaKh.Text.Trim(), out int maKh) && maKh > 0;
                string sdt = string.IsNullOrWhiteSpace(txtSdt.Text) ? string.Empty : txtSdt.Text.Trim();
                string hang = cboHang.SelectedItem?.ToString() ?? "Thường";
                int diem = (int)numDiem.Value;

                if (coMaKh)
                {
                    using var cmd = new SqlCommand(
                        @"SET IDENTITY_INSERT KhachHang ON;
                          INSERT INTO KhachHang (MaKH, TenKH, SoDienThoai, DiemTichLuy, HangThanhVien)
                          VALUES (@MaKH, @TenKH, @SoDienThoai, @DiemTichLuy, @HangThanhVien);
                          SET IDENTITY_INSERT KhachHang OFF;",
                        conn);
                    cmd.Parameters.AddWithValue("@MaKH", maKh);
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKh.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", sdt);
                    cmd.Parameters.AddWithValue("@DiemTichLuy", diem);
                    cmd.Parameters.AddWithValue("@HangThanhVien", hang);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO KhachHang (TenKH, SoDienThoai, DiemTichLuy, HangThanhVien)
                          VALUES (@TenKH, @SoDienThoai, @DiemTichLuy, @HangThanhVien);",
                        conn);
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKh.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", sdt);
                    cmd.Parameters.AddWithValue("@DiemTichLuy", diem);
                    cmd.Parameters.AddWithValue("@HangThanhVien", hang);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachKhachHang();
                LamMoiNhapLieu();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKh.Text.Trim(), out int maKh) || maKh <= 0)
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã khách hàng hợp lệ để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenKh.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"UPDATE KhachHang
                      SET TenKH = @TenKH,
                          SoDienThoai = @SoDienThoai,
                          DiemTichLuy = @DiemTichLuy,
                          HangThanhVien = @HangThanhVien
                      WHERE MaKH = @MaKH",
                    conn);
                cmd.Parameters.AddWithValue("@MaKH", maKh);
                cmd.Parameters.AddWithValue("@TenKH", txtTenKh.Text.Trim());
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSdt.Text.Trim());
                cmd.Parameters.AddWithValue("@DiemTichLuy", (int)numDiem.Value);
                cmd.Parameters.AddWithValue("@HangThanhVien", cboHang.SelectedItem?.ToString() ?? "Thường");

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng có mã này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show("Cập nhật khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachKhachHang();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKh.Text.Trim(), out int maKh) || maKh <= 0)
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã khách hàng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng mã {maKh}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM KhachHang WHERE MaKH = @MaKH", conn);
                cmd.Parameters.AddWithValue("@MaKH", maKh);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show("Đã xóa khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachKhachHang();
                LamMoiNhapLieu();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void HienThiLoiSql(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    MessageBox.Show("Thông tin bị trùng lặp (có thể trùng Mã KH hoặc Số điện thoại).", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case 547:
                    MessageBox.Show("Không thể xóa/cập nhật vì dữ liệu khách hàng đang liên kết với hóa đơn.", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                default:
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}