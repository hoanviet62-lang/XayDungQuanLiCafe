using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DTO;

namespace QuanLyQuanAn.Forms
{
    public class FrmKhoNguyenLieu : Form
    {
        private readonly MenuInventoryBUS _bus = new();
        private TextBox txtMa = new() { ReadOnly = true, BackColor = Color.WhiteSmoke }, txtTen = new(), txtNCC = new() { Text = "NCC Nguyên liệu Cafe" }, txtTim = new() { PlaceholderText = "Tìm nguyên liệu...", Width = 220 };
        private ComboBox cboDV = new() { Items = { "Kg", "Gram", "Lít", "Hộp", "Gói" }, SelectedIndex = 0 };
        private NumericUpDown numCanhBao = new() { Maximum = 1000, Value = 5 }, numSL = new() { Minimum = 1, Maximum = 100000, DecimalPlaces = 1, Value = 5 }, numGia = new() { Maximum = 50000000, Increment = 5000, ThousandsSeparator = true, Value = 50000 };
        private CheckBox chkSapHet = new() { Text = "Chỉ hiện hàng sắp hết (Tồn <= Mức cảnh báo)", ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true };
        private Label lblCanhBao = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Firebrick };
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
        private DataGridView dgvLichSu = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
        private readonly Color _brown = Color.FromArgb(78, 52, 46);

        public FrmKhoNguyenLieu()
        {
            Text = "QUẢN LÝ KHO & NHẬP NGUYÊN LIỆU"; Size = new Size(1080, 620); StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F); BackColor = Color.WhiteSmoke;
            BuildUI(); LoadData();
        }

        private void BuildUI()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = _brown };
            top.Controls.Add(new Label { Text = "KHO & NHẬP NGUYÊN LIỆU", ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(15, 14), AutoSize = true });
            var btnDM = Btn("← Danh mục", 730, 10, 150, 35, Color.Sienna); btnDM.Click += (_, _) => { using var f = new FrmDanhMucMon(); f.ShowDialog(); };
            var btnMon = Btn("← Thực đơn", 890, 10, 150, 35, Color.FromArgb(46, 125, 50)); btnMon.Click += (_, _) => { using var f = new FrmQuanLyMonAn(); f.ShowDialog(); };
            top.Controls.AddRange(new Control[] { btnDM, btnMon });

            var left = new Panel { Dock = DockStyle.Left, Width = 330, BackColor = Color.White, Padding = new Padding(15) };
            AddField(left, "Mã nguyên liệu:", txtMa, 10, 290);
            AddField(left, "Tên nguyên liệu (*):", txtTen, 68, 180);
            AddField(left, "Đơn vị:", cboDV, 68, 100, 205);
            AddField(left, "Mức cảnh báo tồn:", numCanhBao, 126, 135);

            var bThemNL = Btn("Thêm NL mới", 160, 147, 145, 30, Color.RoyalBlue);
            bThemNL.Click += (_, _) => Exec(() => _bus.ThemNguyenLieu(new NguyenLieuDTO { TenNL = txtTen.Text.Trim(), DonViTinh = cboDV.Text, SoLuongTon = 0, MucCanhBao = (double)numCanhBao.Value }), "Đã thêm NL!");

            AddField(left, "Số lượng nhập:", numSL, 195, 135);
            AddField(left, "Đơn giá nhập:", numGia, 195, 145, 160);
            AddField(left, "Nhà cung cấp:", txtNCC, 255, 290);

            var bNhap = Btn("XÁC NHẬN NHẬP KHO (+ Tồn)", 15, 320, 290, 40, Color.Teal);
            bNhap.Click += (_, _) => {
                if (!int.TryParse(txtMa.Text, out int id)) { MessageBox.Show("Chọn 1 nguyên liệu ở bảng bên phải!"); return; }
                var phieu = new PhieuNhapKhoDTO
                {
                    NhaCungCap = txtNCC.Text.Trim(),
                    ChiTiet = new List<ChiTietNhapKhoDTO> { new() { MaNL = id, TenNL = txtTen.Text, SoLuongNhap = (double)numSL.Value, DonGiaNhap = numGia.Value } }
                };
                Exec(() => _bus.NhapKho(phieu), "Nhập kho thành công!");
            };
            left.Controls.AddRange(new Control[] { bThemNL, bNhap });

            // Panel phải gồm 2 Tab: Tồn kho hiện tại & Lịch sử phiếu nhập
            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            var tabTon = new TabPage("Tồn kho Nguyên liệu") { BackColor = Color.WhiteSmoke, Padding = new Padding(10) };
            var tabLS = new TabPage("Lịch sử Phiếu nhập kho") { BackColor = Color.WhiteSmoke, Padding = new Padding(10) };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38 };
            txtTim.TextChanged += (_, _) => LoadData();
            chkSapHet.Margin = new Padding(10, 5, 0, 0);
            chkSapHet.CheckedChanged += (_, _) => LoadData();
            lblCanhBao.Margin = new Padding(15, 5, 0, 0);
            bar.Controls.AddRange(new Control[] { txtTim, chkSapHet, lblCanhBao });

            StyleGrid(dgv); StyleGrid(dgvLichSu);
            dgv.CellClick += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is NguyenLieuDTO nl)
                { txtMa.Text = nl.MaNL.ToString(); txtTen.Text = nl.TenNL; cboDV.Text = nl.DonViTinh; numCanhBao.Value = (decimal)nl.MucCanhBao; }
            };
            dgv.RowPrePaint += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is NguyenLieuDTO nl && nl.SoLuongTon <= nl.MucCanhBao)
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
            };

            tabTon.Controls.Add(dgv); tabTon.Controls.Add(bar);
            tabLS.Controls.Add(dgvLichSu);
            tabs.TabPages.AddRange(new[] { tabTon, tabLS });

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            right.Controls.Add(tabs);
            Controls.AddRange(new Control[] { right, left, top });
        }

        private void LoadData()
        {
            var ds = _bus.LayDanhSachNguyenLieu(chkSapHet.Checked);
            int soSapHet = ds.Count(x => x.SoLuongTon <= x.MucCanhBao);
            if (!string.IsNullOrWhiteSpace(txtTim.Text))
                ds = ds.Where(x => x.TenNL.Contains(txtTim.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            dgv.DataSource = ds;
            lblCanhBao.Text = soSapHet > 0 ? $"⚠ Có {soSapHet} NL sắp hết!" : "✔ Kho ổn định";
            dgvLichSu.DataSource = _bus.LayLichSuPhieuNhap();
        }

        private void Exec(Action act, string msg) { try { act(); MessageBox.Show(msg); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); } }
        private static void AddField(Panel p, string lbl, Control c, int y, int w, int x = 15) { p.Controls.Add(new Label { Text = lbl, Location = new Point(x, y), AutoSize = true }); c.Location = new Point(x, y + 22); c.Width = w; p.Controls.Add(c); }
        private static Button Btn(string t, int x, int y, int w, int h, Color bg) => new() { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        private void StyleGrid(DataGridView g) { g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = _brown; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersHeight = 35; g.RowTemplate.Height = 32; }
    }
}