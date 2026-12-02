
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanAn.DAL;

namespace QuanLyQuanAn.Forms
{
    public class FrmThongKe : Form
    {
        private DateTimePicker dtTuNgay = new()
        {
            Format = DateTimePickerFormat.Short
        };

        private DateTimePicker dtDenNgay = new()
        {
            Format = DateTimePickerFormat.Short
        };

        private Label lblTongDoanhThu = new()
        {
            Text = "Tổng doanh thu: 0 VNĐ",
            AutoSize = true,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.DarkGreen
        };

        private DataGridView dgvDoanhThu = TaoGrid();
        private DataGridView dgvNguyenLieu = TaoGrid();
        private DataGridView dgvNhanVien = TaoGrid();

        public FrmThongKe()
        {
            Text = "Phần 3 - Báo cáo thống kê";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(245, 239, 230);

            Label lblTieuDe = new Label
            {
                Text = "BÁO CÁO VÀ THỐNG KÊ QUÁN CAFE",
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(78, 52, 46)
            };

            
var panel = new Panel
{
    Dock = DockStyle.Top,
    Height = 125,
    BackColor = Color.FromArgb(245, 239, 230)
};

Label lblTuNgay = new Label
{
    Text = "Từ ngày:",
    Location = new Point(20, 20),
    AutoSize = true
};

dtTuNgay.SetBounds(100, 15, 140, 30);

Label lblDenNgay = new Label
{
    Text = "Đến ngày:",
    Location = new Point(250, 20),
    AutoSize = true
};

dtDenNgay.SetBounds(350, 15, 140, 30);

var btnThongKe = new Button
{
    Text = "Thống kê",
    Location = new Point(520, 12),
    Size = new Size(120, 36),
    BackColor = Color.FromArgb(78, 52, 46),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
    Cursor = Cursors.Hand
};

btnThongKe.FlatAppearance.BorderSize = 0;

lblTongDoanhThu.Location = new Point(20, 65);
lblTongDoanhThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
lblTongDoanhThu.ForeColor = Color.DarkGreen;

panel.Controls.AddRange(new Control[]
{
    lblTuNgay,
    dtTuNgay,
    lblDenNgay,
    dtDenNgay,
    btnThongKe,
    lblTongDoanhThu
});


            var tabs = new TabControl
            {
                Dock = DockStyle.Fill
            };

            var tabDoanhThu = new TabPage("Doanh thu")
            {
                BackColor = Color.FromArgb(245, 239, 230)
            };

            var tabNguyenLieu = new TabPage("Nguyên liệu cần nhập")
            {
                BackColor = Color.FromArgb(245, 239, 230)
            };

            var tabNhanVien = new TabPage("Doanh thu theo nhân viên")
            {
                BackColor = Color.FromArgb(245, 239, 230)
            };

            tabs.DrawMode = TabDrawMode.Normal;
            tabs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            tabDoanhThu.Controls.Add(dgvDoanhThu);
            tabNguyenLieu.Controls.Add(dgvNguyenLieu);
            tabNhanVien.Controls.Add(dgvNhanVien);

            tabs.TabPages.Add(tabDoanhThu);
            tabs.TabPages.Add(tabNguyenLieu);
            tabs.TabPages.Add(tabNhanVien);

            Controls.Add(tabs);
            Controls.Add(panel);
            Controls.Add(lblTieuDe);

            btnThongKe.Click += (_, _) => ThongKe();

            Load += (_, _) =>
            {
                dtTuNgay.Value = DateTime.Today.AddDays(-30);
                dtDenNgay.Value = DateTime.Today;
                ThongKe();
            };
        }

        private static DataGridView TaoGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,

                BackgroundColor = Color.FromArgb(255, 250, 242),
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(225, 215, 200),
                RowTemplate = { Height = 38 },

                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(78, 52, 46);

            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(65, 45, 35);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(215, 190, 160);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(55, 35, 25);

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 242, 233);

            return dgv;
        }

        private void ThongKe()
        {
            if (dtTuNgay.Value.Date > dtDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                return;
            }

            ThongKeDoanhThu();
            ThongKeNguyenLieu();
            ThongKeTheoNhanVien();
        }

        private void ThongKeDoanhThu()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT
                        CONVERT(date, NgayLap) AS Ngay,
                        COUNT(MaHD) AS SoHoaDon,
                        SUM(TongTien - GiamGia) AS DoanhThu,
                        COUNT(DISTINCT MaNV) AS SoNhanVien
                    FROM HoaDon
                    WHERE TrangThai = N'Đã thanh toán'
                      AND NgayLap >= @tu
                      AND NgayLap < DATEADD(day, 1, @den)
                    GROUP BY CONVERT(date, NgayLap)
                    ORDER BY Ngay";

                using var cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@tu", dtTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@den", dtDenNgay.Value.Date);

                using var da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDoanhThu.DataSource = dt;

                decimal tong = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["DoanhThu"] != DBNull.Value)
                        tong += Convert.ToDecimal(row["DoanhThu"]);
                }

                lblTongDoanhThu.Text =
                    "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê doanh thu: " + ex.Message);
            }
        }

        private void ThongKeNguyenLieu()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT
                        MaNL,
                        TenNL,
                        DonViTinh,
                        SoLuongTon,
                        MucCanhBao
                    FROM NguyenLieu
                    WHERE SoLuongTon <= MucCanhBao
                    ORDER BY SoLuongTon ASC";

                using var da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNguyenLieu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê nguyên liệu: " + ex.Message);
            }
        }

        private void ThongKeTheoNhanVien()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                const string sql = @"
                    SELECT nv.MaNV AS [Mã nhân viên], nv.HoTen AS [Nhân viên],
                           nv.ChucVu AS [Chức vụ], COUNT(hd.MaHD) AS [Số hóa đơn],
                           SUM(hd.TongTien - hd.GiamGia) AS [Doanh thu thực nhận]
                    FROM NhanVien nv
                    LEFT JOIN HoaDon hd ON hd.MaNV = nv.MaNV
                        AND hd.TrangThai = N'Đã thanh toán'
                        AND hd.NgayLap >= @tu AND hd.NgayLap < DATEADD(day, 1, @den)
                    GROUP BY nv.MaNV, nv.HoTen, nv.ChucVu
                    ORDER BY SUM(hd.TongTien - hd.GiamGia) DESC";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tu", dtTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@den", dtDenNgay.Value.Date);
                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                dgvNhanVien.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê theo nhân viên: " + ex.Message);
            }
        }

    }
}
