using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DTO;

namespace QuanLyQuanAn.Forms
{
    public class FrmDanhMucMon : Form
    {
        private readonly MenuInventoryBUS _bus = new();
        private List<DanhMucMonDTO> _list = new();
        private TextBox txtMa = new() { ReadOnly = true, BackColor = Color.WhiteSmoke };
        private TextBox txtTen = new(), txtMoTa = new() { Multiline = true, Height = 70 }, txtTim = new() { PlaceholderText = "Tìm danh mục..." };
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
        private readonly Color _brown = Color.FromArgb(78, 52, 46), _green = Color.FromArgb(46, 125, 50);

        public FrmDanhMucMon()
        {
            Text = "QUẢN LÝ DANH MỤC ĐỒ UỐNG"; Size = new Size(960, 560); StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F); BackColor = Color.WhiteSmoke;
            BuildUI(); LoadData();
        }

        private void BuildUI()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = _brown };
            top.Controls.Add(new Label { Text = "DANH MỤC ĐỒ UỐNG", ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(15, 14), AutoSize = true });
            var btnMon = Btn("→ Sang Thực đơn", 620, 10, 150, 35, _green); btnMon.Click += (_, _) => { using var f = new FrmQuanLyMonAn(int.TryParse(txtMa.Text, out int id) ? id : 0); f.ShowDialog(); };
            var btnKho = Btn("→ Sang Kho NL", 780, 10, 150, 35, Color.Teal); btnKho.Click += (_, _) => { using var f = new FrmKhoNguyenLieu(); f.ShowDialog(); };
            top.Controls.AddRange(new Control[] { btnMon, btnKho });

            var left = new Panel { Dock = DockStyle.Left, Width = 310, BackColor = Color.White, Padding = new Padding(15) };
            AddField(left, "Mã danh mục:", txtMa, 20);
            AddField(left, "Tên danh mục (*):", txtTen, 85);
            AddField(left, "Mô tả:", txtMoTa, 150);

            var bThem = Btn("Thêm", 15, 265, 130, 36, _green);
            bThem.Click += (_, _) => Exec(() => _bus.ThemDanhMuc(new DanhMucMonDTO { TenDanhMuc = txtTen.Text.Trim(), MoTa = txtMoTa.Text.Trim() }), "Thêm thành công!");

            var bSua = Btn("Sửa", 155, 265, 130, 36, Color.RoyalBlue);
            bSua.Click += (_, _) => { if (int.TryParse(txtMa.Text, out int id)) Exec(() => _bus.SuaDanhMuc(new DanhMucMonDTO { MaDanhMuc = id, TenDanhMuc = txtTen.Text.Trim(), MoTa = txtMoTa.Text.Trim() }), "Cập nhật thành công!"); };

            var bXoa = Btn("Xóa", 15, 310, 130, 36, Color.Firebrick);
            bXoa.Click += (_, _) => { if (int.TryParse(txtMa.Text, out int id) && MessageBox.Show("Xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) Exec(() => _bus.XoaDanhMuc(id), "Đã xóa!"); };

            var bMoi = Btn("Làm mới", 155, 310, 130, 36, Color.Gray);
            bMoi.Click += (_, _) => { txtMa.Clear(); txtTen.Clear(); txtMoTa.Clear(); };

            var bXemMon = Btn("Xem món thuộc danh mục này →", 15, 365, 270, 38, _brown);
            bXemMon.Click += (_, _) => { if (int.TryParse(txtMa.Text, out int id)) { using var f = new FrmQuanLyMonAn(id); f.ShowDialog(); } else MessageBox.Show("Chọn 1 danh mục trước!"); };
            left.Controls.AddRange(new Control[] { bThem, bSua, bXoa, bMoi, bXemMon });

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            txtTim.Dock = DockStyle.Top;
            txtTim.TextChanged += (_, _) => dgv.DataSource = _list.Where(x => x.TenDanhMuc.Contains(txtTim.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            StyleGrid(dgv);
            dgv.CellClick += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is DanhMucMonDTO dm)
                { txtMa.Text = dm.MaDanhMuc.ToString(); txtTen.Text = dm.TenDanhMuc; txtMoTa.Text = dm.MoTa; }
            };
            dgv.CellDoubleClick += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is DanhMucMonDTO dm)
                { using var f = new FrmQuanLyMonAn(dm.MaDanhMuc); f.ShowDialog(); }
            };

            right.Controls.Add(dgv); right.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 }); right.Controls.Add(txtTim);
            Controls.AddRange(new Control[] { right, left, top });
        }

        private void LoadData() { _list = _bus.LayDanhSachDanhMuc(); dgv.DataSource = _list; }
        private void Exec(Action act, string msg) { try { act(); MessageBox.Show(msg); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); } }
        private static void AddField(Panel p, string lbl, Control c, int y) { p.Controls.Add(new Label { Text = lbl, Location = new Point(15, y), AutoSize = true }); c.Location = new Point(15, y + 23); c.Width = 270; p.Controls.Add(c); }
        private static Button Btn(string t, int x, int y, int w, int h, Color bg) => new() { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        private void StyleGrid(DataGridView g) { g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = _brown; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersHeight = 35; g.RowTemplate.Height = 32; }
    }
}