using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanAn.DAL;

namespace QuanLyQuanAn.Forms
{
    public class FrmQuanLyBan : Form
    {
        private readonly DataGridView dgvBan = new DataGridView();
        private readonly TextBox txtTenBan = new TextBox();
        private readonly TextBox txtKhuVuc = new TextBox();
        private readonly NumericUpDown numSucChua = new NumericUpDown();
        private readonly ComboBox cboTrangThai = new ComboBox();

        private int maBanDangChon = 0;
        private bool dangNapDuLieu = false;

        public FrmQuanLyBan()
        {
            KhoiTaoGiaoDien();
            GanSuKien();
            Load += delegate { TaiDanhSachBan(); };
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "QUẢN LÝ SƠ ĐỒ BÀN CAFE";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1050, 680);
            MinimumSize = new Size(900, 580);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.WhiteSmoke;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ SƠ ĐỒ BÀN CAFE";
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Height = 55;
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.BackColor = Color.FromArgb(78, 52, 46);

            Panel pnlNhap = new Panel();
            pnlNhap.Dock = DockStyle.Top;
            pnlNhap.Height = 185;
            pnlNhap.BackColor = Color.WhiteSmoke;

            ThemNhan(pnlNhap, "Tên bàn:", 25, 20);
            txtTenBan.SetBounds(120, 17, 230, 30);

            ThemNhan(pnlNhap, "Khu vực:", 390, 20);
            txtKhuVuc.SetBounds(485, 17, 230, 30);

            ThemNhan(pnlNhap, "Sức chứa:", 25, 65);
            numSucChua.SetBounds(120, 62, 120, 30);
            numSucChua.Minimum = 1;
            numSucChua.Maximum = 50;
            numSucChua.Value = 4;

            ThemNhan(pnlNhap, "Trạng thái:", 390, 65);
            cboTrangThai.SetBounds(485, 62, 230, 30);
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] {
                "Trống", "Có khách", "Ngừng sử dụng"
            });
            cboTrangThai.SelectedIndex = 0;

            Button btnThem = TaoNut("Thêm bàn", 25, 115);
            Button btnSua = TaoNut("Cập nhật", 155, 115);
            Button btnNgung = TaoNut("Ngừng sử dụng", 285, 115);
            Button btnTai = TaoNut("Tải danh sách", 415, 115);
            Button btnMoi = TaoNut("Làm mới", 545, 115);
            Button btnXoa = TaoNut("Xóa bàn", 675, 115);

            btnXoa.Click += delegate { XoaBan(); };
            btnThem.Click += delegate { ThemBan(); };
            btnSua.Click += delegate { CapNhatBan(); };
            btnNgung.Click += delegate { NgungSuDungBan(); };
            btnTai.Click += delegate { TaiDanhSachBan(); };
            btnMoi.Click += delegate { LamMoi(); };

            pnlNhap.Controls.AddRange(new Control[] {
                txtTenBan, txtKhuVuc, numSucChua, cboTrangThai,
                btnThem, btnSua, btnNgung, btnTai, btnMoi ,btnXoa
            });

            dgvBan.Dock = DockStyle.Fill;
            dgvBan.ReadOnly = true;
            dgvBan.AllowUserToAddRows = false;
            dgvBan.AllowUserToDeleteRows = false;
            dgvBan.MultiSelect = false;
            dgvBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBan.RowHeadersVisible = false;
            dgvBan.BackgroundColor = Color.White;
            dgvBan.RowTemplate.Height = 32;
            dgvBan.EnableHeadersVisualStyles = false;
            dgvBan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(78, 52, 46);
            dgvBan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            Controls.Add(dgvBan);
            Controls.Add(pnlNhap);
            Controls.Add(lblTieuDe);
        }

        private void ThemNhan(Control parent, string noiDung, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = noiDung;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            parent.Controls.Add(lbl);
        }

        private Button TaoNut(string noiDung, int x, int y)
        {
            Button btn = new Button();
            btn.Text = noiDung;
            btn.SetBounds(x, y, 115, 36);
            btn.BackColor = Color.FromArgb(78, 52, 46);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void GanSuKien()
        {
            dgvBan.CellClick += DgvBan_CellClick;
        }

        private void TaiDanhSachBan()
        {
            try
            {
                dangNapDuLieu = true;
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT MaBan, TenBan, KhuVuc, SucChua, TrangThai
                                   FROM BanAn ORDER BY MaBan";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvBan.DataSource = table;
                    }
                }

                DatTieuDeCot("MaBan", "Mã bàn");
                DatTieuDeCot("TenBan", "Tên bàn");
                DatTieuDeCot("KhuVuc", "Khu vực");
                DatTieuDeCot("SucChua", "Sức chứa");
                DatTieuDeCot("TrangThai", "Trạng thái");
                dgvBan.ClearSelection();
                dangNapDuLieu = false;
            }
            catch (Exception ex)
            {
                dangNapDuLieu = false;
                MessageBox.Show("Không tải được danh sách bàn.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DatTieuDeCot(string tenCot, string tieuDe)
        {
            if (dgvBan.Columns.Contains(tenCot))
                dgvBan.Columns[tenCot].HeaderText = tieuDe;
        }

        private void DgvBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangNapDuLieu || e.RowIndex < 0) return;

            DataGridViewRow row = dgvBan.Rows[e.RowIndex];
            if (row.Cells["MaBan"].Value == null) return;

            maBanDangChon = Convert.ToInt32(row.Cells["MaBan"].Value);
            txtTenBan.Text = Convert.ToString(row.Cells["TenBan"].Value);
            txtKhuVuc.Text = Convert.ToString(row.Cells["KhuVuc"].Value);

            decimal sucChua = Convert.ToDecimal(row.Cells["SucChua"].Value);
            if (sucChua < numSucChua.Minimum) sucChua = numSucChua.Minimum;
            if (sucChua > numSucChua.Maximum) sucChua = numSucChua.Maximum;
            numSucChua.Value = sucChua;

            string trangThai = Convert.ToString(row.Cells["TrangThai"].Value);
            if (cboTrangThai.Items.Contains(trangThai))
                cboTrangThai.SelectedItem = trangThai;
            else
                cboTrangThai.SelectedIndex = 0;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtTenBan.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bàn.");
                txtTenBan.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtKhuVuc.Text))
            {
                MessageBox.Show("Vui lòng nhập khu vực.");
                txtKhuVuc.Focus();
                return false;
            }
            if (cboTrangThai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái bàn.");
                return false;
            }
            return true;
        }

        private void ThemBan()
        {
            if (!KiemTraDuLieu()) return;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO BanAn(TenBan, KhuVuc, SucChua, TrangThai)
                                   VALUES(@TenBan, @KhuVuc, @SucChua, @TrangThai)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm bàn thành công.");
                TaiDanhSachBan();
                LamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được bàn.\n" + ex.Message, "Lỗi SQL");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bàn.\n" + ex.Message, "Lỗi");
            }
        }

        private void CapNhatBan()
        {
            if (maBanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn cần cập nhật.");
                return;
            }
            if (!KiemTraDuLieu()) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE BanAn
                                   SET TenBan=@TenBan, KhuVuc=@KhuVuc,
                                       SucChua=@SucChua, TrangThai=@TrangThai
                                   WHERE MaBan=@MaBan";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd);
                        cmd.Parameters.Add("@MaBan", SqlDbType.Int).Value = maBanDangChon;
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Bàn không còn tồn tại trong cơ sở dữ liệu.");
                            return;
                        }
                    }
                }
                MessageBox.Show("Cập nhật bàn thành công.");
                TaiDanhSachBan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật bàn.\n" + ex.Message, "Lỗi");
            }
        }

        private void GanThamSo(SqlCommand cmd)
        {
            cmd.Parameters.Add("@TenBan", SqlDbType.NVarChar, 50).Value = txtTenBan.Text.Trim();
            cmd.Parameters.Add("@KhuVuc", SqlDbType.NVarChar, 50).Value = txtKhuVuc.Text.Trim();
            cmd.Parameters.Add("@SucChua", SqlDbType.Int).Value = Decimal.ToInt32(numSucChua.Value);
            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = cboTrangThai.Text;
        }

        private void NgungSuDungBan()
        {
            if (maBanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn cần ngừng sử dụng.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bàn sẽ được chuyển sang trạng thái 'Ngừng sử dụng', không xóa lịch sử hóa đơn. Tiếp tục?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE BanAn SET TrangThai=N'Ngừng sử dụng' WHERE MaBan=@MaBan";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaBan", SqlDbType.Int).Value = maBanDangChon;
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Không tìm thấy bàn.");
                            return;
                        }
                    }
                }
                MessageBox.Show("Đã ngừng sử dụng bàn.");
                TaiDanhSachBan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ngừng sử dụng bàn.\n" + ex.Message, "Lỗi");
            }
        }
        private void XoaBan()
        {
            if (maBanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa bàn " + txtTenBan.Text +
                " khỏi cơ sở dữ liệu không?\n" +
                "Bàn đang Trống cũng sẽ được xóa.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string sql = "DELETE FROM BanAn WHERE MaBan = @MaBan";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaBan", SqlDbType.Int)
                            .Value = maBanDangChon;

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua == 0)
                        {
                            MessageBox.Show("Không tìm thấy bàn cần xóa.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Xóa bàn thành công!");

                TaiDanhSachBan();
                LamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Không thể xóa bàn vì bàn có thể đang liên kết với hóa đơn.\n" +
                    "Hãy sử dụng chức năng Ngừng sử dụng.\n\n" +
                    ex.Message
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa bàn: " + ex.Message);
            }
        }
        private void LamMoi()
        {
            maBanDangChon = 0;
            txtTenBan.Clear();
            txtKhuVuc.Clear();
            numSucChua.Value = 4;
            cboTrangThai.SelectedIndex = 0;
            dgvBan.ClearSelection();
        }
    }
}
