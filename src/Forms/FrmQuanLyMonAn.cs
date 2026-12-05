using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DTO;

namespace QuanLyQuanAn.Forms
{
    public class FrmQuanLyMonAn : Form
    {
        private readonly MenuInventoryBUS _bus = new();
        private readonly int _initDM;
        private TextBox txtMa = new() { ReadOnly = true, BackColor = Color.WhiteSmoke }, txtTen = new(), txtTim = new() { PlaceholderText = "Tìm tên món..." };
        private ComboBox cboDM = new() { DropDownStyle = ComboBoxStyle.DropDownList }, cboLocDM = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        private ComboBox cboDVT = new() { Items = { "Ly", "Cốc", "Đĩa", "Phần", "Chai" }, SelectedIndex = 0 };
        private ComboBox cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Còn bán", "Hết hàng" }, SelectedIndex = 0 };
        private NumericUpDown numGia = new() { Maximum = 10000000, Increment = 1000, ThousandsSeparator = true, Value = 25000 };
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
        private readonly Color _brown = Color.FromArgb(78, 52, 46), _green = Color.FromArgb(46, 125, 50);

        public FrmQuanLyMonAn(int maDM = 0)
        {
            _initDM = maDM;
            Text = "QUẢN LÝ THỰC ĐƠN & GIÁ BÁN"; Size = new Size(1060, 600); StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F); BackColor = Color.WhiteSmoke;
            BuildUI(); LoadCombos(); LoadData();
        }

        private void BuildUI()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = _brown };
            top.Controls.Add(new Label { Text = "THỰC ĐƠN & GIÁ BÁN", ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(15, 14), AutoSize = true });
            var btnDM = Btn("← Danh mục", 710, 10, 150, 35, Color.Sienna); btnDM.Click += (_, _) => { using var f = new FrmDanhMucMon(); f.ShowDialog(); LoadCombos(); LoadData(); };
            var btnKho = Btn("→ Kho NL", 870, 10, 150, 35, Color.Teal); btnKho.Click += (_, _) => { using var f = new FrmKhoNguyenLieu(); f.ShowDialog(); };
            top.Controls.AddRange(new Control[] { btnDM, btnKho });

            var left = new Panel { Dock = DockStyle.Left, Width = 330, BackColor = Color.White, Padding = new Padding(15) };
            AddField(left, "Mã món:", txtMa, 15, 290);
            AddField(left, "Tên món (*):", txtTen, 75, 290);
            AddField(left, "Danh mục (*):", cboDM, 135, 240);
            var bAddDM = Btn("+", 262, 157, 43, 29, _green); bAddDM.Click += (_, _) => { using var f = new FrmDanhMucMon(); f.ShowDialog(); LoadCombos(); };
            AddField(left, "Đơn giá (VNĐ):", numGia, 195, 165);
            AddField(left, "Đơn vị:", cboDVT, 195, 115, 190);
            AddField(left, "Trạng thái:", cboTrangThai, 255, 290);
            left.Controls.Add(bAddDM);

            var bThem = Btn("Thêm", 15, 325, 140, 36, _green);
            bThem.Click += (_, _) => Exec(() => _bus.ThemMonAn(GetDto(0)), "Đã thêm món!");

            var bSua = Btn("Sửa", 165, 325, 140, 36, Color.RoyalBlue);
            bSua.Click += (_, _) => { if (int.TryParse(txtMa.Text, out int id)) Exec(() => _bus.SuaMonAn(GetDto(id)), "Đã cập nhật!"); };

            var bXoa = Btn("Xóa", 15, 370, 140, 36, Color.Firebrick);
            bXoa.Click += (_, _) => { if (int.TryParse(txtMa.Text, out int id) && MessageBox.Show("Xóa món này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) Exec(() => _bus.XoaMonAn(id), "Đã xóa!"); };

            var bMoi = Btn("Làm mới", 165, 370, 140, 36, Color.Gray);
            bMoi.Click += (_, _) => { txtMa.Clear(); txtTen.Clear(); numGia.Value = 25000; cboTrangThai.SelectedIndex = 0; };
            left.Controls.AddRange(new Control[] { bThem, bSua, bXoa, bMoi });

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38 };
            cboLocDM.SelectedIndexChanged += (_, _) => LoadData();
            txtTim.Width = 220; txtTim.TextChanged += (_, _) => LoadData();
            filterBar.Controls.AddRange(new Control[] { new Label { Text = "Lọc DM:", AutoSize = true, Margin = new Padding(0, 6, 5, 0) }, cboLocDM, txtTim });

            StyleGrid(dgv);
            dgv.CellClick += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is MonAnDTO m)
                {
                    txtMa.Text = m.MaMon.ToString(); txtTen.Text = m.TenMon; cboDM.SelectedValue = m.MaDanhMuc;
                    numGia.Value = Math.Min(numGia.Maximum, m.DonGia); cboDVT.Text = m.DonViTinh; cboTrangThai.Text = m.TrangThai;
                }
            };

            right.Controls.Add(dgv); right.Controls.Add(filterBar);
            Controls.AddRange(new Control[] { right, left, top });
        }

        private MonAnDTO GetDto(int id) => new()
        {
            MaMon = id, TenMon = txtTen.Text.Trim(), MaDanhMuc = Convert.ToInt32(cboDM.SelectedValue),
            DonGia = numGia.Value, DonViTinh = cboDVT.Text.Trim(), TrangThai = cboTrangThai.Text
        };

        private void LoadCombos()
        {
            var list = _bus.LayDanhSachDanhMuc();
            cboDM.DataSource = list; cboDM.DisplayMember = "TenDanhMuc"; cboDM.ValueMember = "MaDanhMuc";
            var listLoc = _bus.LayDanhSachDanhMuc();
            listLoc.Insert(0, new DanhMucMonDTO { MaDanhMuc = 0, TenDanhMuc = "-- Tất cả --" });
            cboLocDM.DataSource = listLoc; cboLocDM.DisplayMember = "TenDanhMuc"; cboLocDM.ValueMember = "MaDanhMuc";
            if (_initDM > 0) { cboLocDM.SelectedValue = _initDM; cboDM.SelectedValue = _initDM; }
        }

        private void LoadData()
        {
            int maDM = int.TryParse($"{cboLocDM.SelectedValue}", out int id) ? id : 0;
            dgv.DataSource = _bus.LayDanhSachMonAn(maDM, txtTim.Text.Trim());
            if (dgv.Columns.Contains("MaDanhMuc")) dgv.Columns["MaDanhMuc"].Visible = false;
            if (dgv.Columns.Contains("DonGia")) dgv.Columns["DonGia"].DefaultCellStyle.Format = "N0";
        }

        private void Exec(Action act, string msg) { try { act(); MessageBox.Show(msg); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); } }
        private static void AddField(Panel p, string lbl, Control c, int y, int w, int x = 15) { p.Controls.Add(new Label { Text = lbl, Location = new Point(x, y), AutoSize = true }); c.Location = new Point(x, y + 22); c.Width = w; p.Controls.Add(c); }
        private static Button Btn(string t, int x, int y, int w, int h, Color bg) => new() { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        private void StyleGrid(DataGridView g) { g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = _brown; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersHeight = 35; g.RowTemplate.Height = 32; }
    }
}