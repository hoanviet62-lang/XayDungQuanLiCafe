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
        private readonly FlowLayoutPanel pnlSoDo = new FlowLayoutPanel();
        private readonly TextBox txtTenBan = new TextBox();
        private readonly ComboBox cboKhuVuc = new ComboBox();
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
            Size = new Size(1100, 680);
            MinimumSize = new Size(1100, 580);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 239, 230);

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
            pnlNhap.BackColor = Color.FromArgb(245, 239, 230);

            ThemNhan(pnlNhap, "Tên bàn:", 25, 20);
            txtTenBan.SetBounds(120, 17, 230, 30);

            ThemNhan(pnlNhap, "Khu vực:", 390, 20);

            cboKhuVuc.SetBounds(485, 17, 230, 30);
            cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;

            cboKhuVuc.Items.AddRange(new object[]
            { "Trong nhà","Ngoài sân"});

            cboKhuVuc.SelectedIndex = 0;

            ThemNhan(pnlNhap, "Khu vực:", 390, 20);
            cboKhuVuc.SetBounds(485, 17, 230, 30);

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

            Button btnThem = TaoNut("Thêm bàn", 20, 115);
            Button btnSua = TaoNut("Cập nhật", 165, 115);
            Button btnNgung = TaoNut("Ngừng sử dụng", 310, 115);
            Button btnTiepTuc = TaoNut("Tiếp tục sử dụng", 455, 115);
            Button btnTai = TaoNut("Tải danh sách", 600, 115);
            Button btnMoi = TaoNut("Làm mới", 745, 115);
            Button btnXoa = TaoNut("Xóa bàn", 890, 115);

            btnXoa.Click += delegate { XoaBan(); };
            btnThem.Click += delegate { ThemBan(); };
            btnSua.Click += delegate { CapNhatBan(); };
            btnNgung.Click += delegate { NgungSuDungBan(); };
            btnTiepTuc.Click += delegate { TiepTucSuDungBan(); };
            btnTai.Click += delegate { TaiDanhSachBan(); };
            btnMoi.Click += delegate { LamMoi(); };

            pnlNhap.Controls.AddRange(new Control[] {
                txtTenBan, cboKhuVuc, numSucChua, cboTrangThai,
                btnThem, btnSua, btnNgung, btnTiepTuc, btnTai, btnMoi ,btnXoa
            });

            dgvBan.Dock = DockStyle.Fill;
            dgvBan.ReadOnly = true;
            dgvBan.AllowUserToAddRows = false;
            dgvBan.AllowUserToDeleteRows = false;
            dgvBan.MultiSelect = false;

            dgvBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBan.RowHeadersVisible = false;

            dgvBan.BackgroundColor = Color.FromArgb(255, 250, 242);
            dgvBan.BorderStyle = BorderStyle.None;
            dgvBan.GridColor = Color.FromArgb(225, 215, 200);
            dgvBan.RowTemplate.Height = 38;

            dgvBan.EnableHeadersVisualStyles = false;
            dgvBan.ColumnHeadersHeight = 42;

            dgvBan.ColumnHeadersDefaultCellStyle.BackColor =  Color.FromArgb(78, 52, 46);
            dgvBan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBan.ColumnHeadersDefaultCellStyle.Font =  new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvBan.DefaultCellStyle.BackColor = Color.White;
            dgvBan.DefaultCellStyle.ForeColor = Color.FromArgb(65, 45, 35);
            dgvBan.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgvBan.DefaultCellStyle.SelectionBackColor =  Color.FromArgb(215, 190, 160);
            dgvBan.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 35, 25);

            dgvBan.AlternatingRowsDefaultCellStyle.BackColor =  Color.FromArgb(248, 242, 233);
            btnThem.BackColor = Color.FromArgb(76, 140, 90);
            btnSua.BackColor = Color.FromArgb(65, 105, 140);
            btnNgung.BackColor = Color.FromArgb(150, 105, 65);
            btnTiepTuc.BackColor = Color.FromArgb(40, 150, 110);
            btnTai.BackColor = Color.FromArgb(78, 52, 46);
            btnMoi.BackColor = Color.FromArgb(120, 110, 95);
            btnXoa.BackColor = Color.FromArgb(180, 65, 60);

            KhoiTaoSoDoBan();
            Controls.Add(dgvBan);
            Controls.Add(pnlSoDo);
            Controls.Add(pnlNhap);
            Controls.Add(lblTieuDe);
        }
        private void KhoiTaoSoDoBan()
        {
            pnlSoDo.Dock = DockStyle.Top;
            pnlSoDo.Height = 180;
            pnlSoDo.Padding = new Padding(15);
            pnlSoDo.AutoScroll = true;
            pnlSoDo.WrapContents = true;
            pnlSoDo.BackColor = Color.FromArgb(245, 239, 230);
        }
        private void VeSoDoBan(DataTable table)
        {
            pnlSoDo.Controls.Clear();

            foreach (DataRow row in table.Rows)
            {
                string tenBan = row["TenBan"].ToString();
                string trangThai = row["TrangThai"].ToString();

                Color mau;

                if (trangThai == "Trống")
                    mau = Color.FromArgb(65, 150, 85);
                else if (trangThai == "Có khách")
                    mau = Color.FromArgb(200, 65, 55);
                else
                    mau = Color.Gray;

                Panel ban = new Panel();
                ban.Size = new Size(120, 120);
                ban.Margin = new Padding(12);
                ban.BackColor = Color.White;
                ban.BorderStyle = BorderStyle.FixedSingle;

                ban.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode =
                        System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    using (SolidBrush brush = new SolidBrush(mau))
                    {
                        // Ghế
                        g.FillEllipse(brush, 42, 5, 30, 13);
                        g.FillEllipse(brush, 42, 55, 30, 13);
                        g.FillEllipse(brush, 15, 25, 13, 25);
                        g.FillEllipse(brush, 87, 25, 13, 25);

                        // Mặt bàn
                        g.FillRectangle(brush, 30, 20, 55, 35);
                    }

                    using (Font f = new Font("Segoe UI", 9, FontStyle.Bold))
                    using (SolidBrush textBrush = new SolidBrush(mau))
                    using (StringFormat sf = new StringFormat())
                    {
                        sf.Alignment = StringAlignment.Center;

                        g.DrawString(tenBan, f, textBrush,
                            new RectangleF(0, 75, 120, 20), sf);

                        g.DrawString(trangThai, f, textBrush,
                            new RectangleF(0, 95, 120, 20), sf);
                    }
                };

                pnlSoDo.Controls.Add(ban);
            }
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
            btn.SetBounds(x, y, 140, 40);
            btn.BackColor = Color.FromArgb(78, 52, 46);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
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
                        VeSoDoBan(table);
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
            string khuVuc = Convert.ToString(row.Cells["KhuVuc"].Value);

            if (cboKhuVuc.Items.Contains(khuVuc))
                cboKhuVuc.SelectedItem = khuVuc;
            else
                cboKhuVuc.SelectedIndex = 0;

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
            if (string.IsNullOrWhiteSpace(cboKhuVuc.Text))
            {
                if (cboKhuVuc.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn khu vực.");
                    cboKhuVuc.Focus();
                    return false;
                }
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
            cmd.Parameters.Add("@KhuVuc", SqlDbType.NVarChar, 50).Value = cboKhuVuc.Text;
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
        private void TiepTucSuDungBan()
        {
            if (maBanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn cần tiếp tục sử dụng.");
                return;
            }

            if (cboTrangThai.Text != "Ngừng sử dụng")
            {
                MessageBox.Show("Chỉ có thể tiếp tục sử dụng bàn đang ngừng sử dụng.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có muốn tiếp tục sử dụng bàn " + txtTenBan.Text + " không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE BanAn
                           SET TrangThai = N'Trống'
                           WHERE MaBan = @MaBan";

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

                MessageBox.Show("Bàn đã được tiếp tục sử dụng!");

                TaiDanhSachBan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tiếp tục sử dụng bàn: " + ex.Message);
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
            cboKhuVuc.SelectedIndex = 0;
            numSucChua.Value = 4;
            cboTrangThai.SelectedIndex = 0;
            dgvBan.ClearSelection();
        }
    }
}
