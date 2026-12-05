using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DTO;

namespace QuanLyQuanAn.Forms
{
    public class FrmKhoNguyenLieu : Form
    {
        private readonly MenuInventoryBUS _bus = new();
        private TextBox txtMa = new() { ReadOnly = true, BackColor = Color.WhiteSmoke }, txtTen = new(), txtNCC = new() { Text = "NCC Nguyên liệu Cafe" };
        private ComboBox cboDV = new() { Items = { "Kg", "Gram", "Lít", "Hộp", "Gói" }, SelectedIndex = 0 };
        private NumericUpDown numSL = new() { Minimum = 1, Maximum = 100000, DecimalPlaces = 1, Value = 5 }, numGia = new() { Maximum = 50000000, Increment = 5000, ThousandsSeparator = true, Value = 50000 };
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
        private readonly Color _brown = Color.FromArgb(78, 52, 46);

        public FrmKhoNguyenLieu()
        {
            Text = "QUẢN LÝ KHO & NHẬP NGUYÊN LIỆU"; Size = new Size(1000, 560); StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F); BackColor = Color.WhiteSmoke;
            BuildUI(); LoadData();
        }

        private void BuildUI()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = _brown };
            top.Controls.Add(new Label { Text = "KHO & NHẬP NGUYÊN LIỆU", ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(15, 14), AutoSize = true });
            var btnDM = Btn("← Danh mục", 650, 10, 150, 35, Color.Sienna); btnDM.Click += (_, _) => { using var f = new FrmDanhMucMon(); f.ShowDialog(); };
            var btnMon = Btn("← Thực đơn", 810, 10, 150, 35, Color.FromArgb(46, 125, 50)); btnMon.Click += (_, _) => { using var f = new FrmQuanLyMonAn(); f.ShowDialog(); };
            top.Controls.AddRange(new Control[] { btnDM, btnMon });

            var left = new Panel { Dock = DockStyle.Left, Width = 330, BackColor = Color.White, Padding = new Padding(15) };
            AddField(left, "Mã nguyên liệu:", txtMa, 15, 290);
            AddField(left, "Tên nguyên liệu (*):", txtTen, 75, 180);
            AddField(left, "Đơn vị:", cboDV, 75, 100, 205);

            var bThemNL = Btn("Thêm NL mới", 15, 140, 140, 35, Color.RoyalBlue);
            bThemNL.Click += (_, _) => Exec(() => _bus.ThemNguyenLieu(new NguyenLieuDTO { TenNL = txtTen.Text.Trim(), DonViTinh = cboDV.Text, SoLuongTon = 0 }), "Đã thêm NL!");

            var bMoi = Btn("Làm mới", 165, 140, 140, 35, Color.Gray);
            bMoi.Click += (_, _) => { txtMa.Clear(); txtTen.Clear(); };

            AddField(left, "Số lượng nhập:", numSL, 200, 135);
            AddField(left, "Đơn giá nhập:", numGia, 200, 145, 160);
            AddField(left, "Nhà cung cấp:", txtNCC, 260, 290);

            var bNhap = Btn("XÁC NHẬN NHẬP KHO (+ Tồn)", 15, 325, 290, 40, Color.Teal);
            bNhap.Click += (_, _) => {
                if (!int.TryParse(txtMa.Text, out int id)) { MessageBox.Show("Chọn 1 nguyên liệu ở bảng bên phải!"); return; }
                var phieu = new PhieuNhapKhoDTO
                {
                    NhaCungCap = txtNCC.Text.Trim(),
                    ChiTiet = new List<ChiTietNhapKhoDTO> { new() { MaNL = id, TenNL = txtTen.Text, SoLuongNhap = (double)numSL.Value, DonGiaNhap = numGia.Value } }
                };
                Exec(() => _bus.NhapKho(phieu), "Nhập kho thành công!");
            };
            left.Controls.AddRange(new Control[] { bThemNL, bMoi, bNhap });

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            StyleGrid(dgv);
            dgv.CellClick += (_, e) => {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is NguyenLieuDTO nl)
                { txtMa.Text = nl.MaNL.ToString(); txtTen.Text = nl.TenNL; cboDV.Text = nl.DonViTinh; }
            };

            right.Controls.Add(dgv);
            Controls.AddRange(new Control[] { right, left, top });
        }

        private void LoadData()
        {
            dgv.DataSource = _bus.LayDanhSachNguyenLieu();
            if (dgv.Columns.Contains("MucCanhBao")) dgv.Columns["MucCanhBao"].Visible = false;
        }

        private void Exec(Action act, string msg) { try { act(); MessageBox.Show(msg); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); } }
        private static void AddField(Panel p, string lbl, Control c, int y, int w, int x = 15) { p.Controls.Add(new Label { Text = lbl, Location = new Point(x, y), AutoSize = true }); c.Location = new Point(x, y + 22); c.Width = w; p.Controls.Add(c); }
        private static Button Btn(string t, int x, int y, int w, int h, Color bg) => new() { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        private void StyleGrid(DataGridView g) { g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = _brown; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersHeight = 35; g.RowTemplate.Height = 32; }
    }
}