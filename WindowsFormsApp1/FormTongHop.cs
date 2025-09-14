using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class FormTongHop : Form
    {
        private readonly LocalData local = new LocalData();

        private TabControl tabs;

        // Tab Nhập
        private ComboBox cbNhapMien;
        private DateTimePicker dtpNhapNgay;
        private DataGridView dgvNhap;
        private Button btnNhapLuuMoi, btnNhapCapNhat, btnNhapXoa, btnNhapLamMoi;

        // Tab Nạp file
        private TextBox txtFolder;
        private Button btnChonFolder, btnNapFolder, btnNapLamMoi;
        private DataGridView dgvFile;

        // Tab Tra cứu
        private RadioButton rdOffline, rdOnline;
        private ComboBox cbTraMien;
        private DateTimePicker dtpTraNgay;
        private Button btnTraCuu;
        private DataGridView dgvTra;

        // Tab Vé
        private RadioButton rdVeOffline, rdVeOnline;
        private ComboBox cbVeMien;
        private DateTimePicker dtpVeNgay;
        private TextBox txtVe;
        private Button btnVeTraCuu, btnVeLamMoi;
        private DataGridView dgvVe;

        public FormTongHop()
        {
            this.Text = "Xo So - Nhap, Nap file, Tra cuu, Kiem tra ve";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1100, 680);

            BuildUI();
            WireEvents();
        }

        private void BuildUI()
        {
            tabs = new TabControl { Left = 10, Top = 10, Width = this.ClientSize.Width - 20, Height = this.ClientSize.Height - 20, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            var tabNhap = new TabPage("Nhap tay");
            var tabFile = new TabPage("Nap file");
            var tabTra = new TabPage("Tra cuu");
            var tabVe = new TabPage("Tra ve");
            tabs.TabPages.AddRange(new[] { tabNhap, tabFile, tabTra, tabVe });
            this.Controls.Add(tabs);

            // Tab Nhập
            cbNhapMien = new ComboBox { Left = 10, Top = 10, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbNhapMien.Items.AddRange(new[] { "Bac", "Trung", "Nam" }); cbNhapMien.SelectedIndex = 0;
            dtpNhapNgay = new DateTimePicker { Left = 140, Top = 10, Width = 140, Format = DateTimePickerFormat.Short };

            dgvNhap = new DataGridView
            {
                Left = 10,
                Top = 45,
                Width = tabNhap.Width - 20,
                Height = tabNhap.Height - 110,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            var colGiai = new DataGridViewComboBoxColumn { Name = "Giai", HeaderText = "Giai", DataSource = WindowsFormsApp1.PrizeMap.ORDER_10.ToList() };
            var colSo = new DataGridViewTextBoxColumn { Name = "So", HeaderText = "So (cach nhau boi , hoac khoang trang)" };
            dgvNhap.Columns.Add(colGiai); dgvNhap.Columns.Add(colSo);

            btnNhapLuuMoi = new Button { Left = 10, Top = tabNhap.Height - 55, Width = 120, Text = "Luu moi", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnNhapCapNhat = new Button { Left = 140, Top = tabNhap.Height - 55, Width = 120, Text = "Cap nhat", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnNhapXoa = new Button { Left = 270, Top = tabNhap.Height - 55, Width = 120, Text = "Xoa ngay", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnNhapLamMoi = new Button { Left = 400, Top = tabNhap.Height - 55, Width = 120, Text = "Lam moi", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            tabNhap.Controls.AddRange(new Control[] { cbNhapMien, dtpNhapNgay, dgvNhap, btnNhapLuuMoi, btnNhapCapNhat, btnNhapXoa, btnNhapLamMoi });

            // Tab Nạp file
            txtFolder = new TextBox { Left = 10, Top = 12, Width = tabFile.Width - 140, ReadOnly = true, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            btnChonFolder = new Button { Left = tabFile.Width - 120, Top = 10, Width = 100, Text = "Chon thu muc", Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnNapFolder = new Button { Left = 10, Top = 45, Width = 120, Text = "Nap file" };
            btnNapLamMoi = new Button { Left = 140, Top = 45, Width = 120, Text = "Lam moi" };
            dgvFile = new DataGridView
            {
                Left = 10,
                Top = 80,
                Width = tabFile.Width - 20,
                Height = tabFile.Height - 100,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };
            dgvFile.Columns.Add("FileName", "Ten File");
            dgvFile.Columns.Add("Mien", "Mien");
            dgvFile.Columns.Add("Ngay", "Ngay");
            dgvFile.Columns.Add("TrangThai", "Trang thai");
            dgvFile.Columns.Add("GhiChu", "Ghi chu");
            tabFile.Controls.AddRange(new Control[] { txtFolder, btnChonFolder, btnNapFolder, btnNapLamMoi, dgvFile });

            // Tab Tra cứu
            rdOffline = new RadioButton { Left = 10, Top = 10, Width = 120, Checked = true, Text = "Nguon: Offline" };
            rdOnline = new RadioButton { Left = 140, Top = 10, Width = 180, Text = "Nguon: RSS (MinhNgoc)" };
            cbTraMien = new ComboBox { Left = 330, Top = 10, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTraMien.Items.AddRange(new[] { "Bac", "Trung", "Nam" }); cbTraMien.SelectedIndex = 0;
            dtpTraNgay = new DateTimePicker { Left = 460, Top = 10, Width = 140, Format = DateTimePickerFormat.Short };
            btnTraCuu = new Button { Left = 610, Top = 10, Width = 120, Height = 26, Text = "Tra cuu" };
            dgvTra = new DataGridView
            {
                Left = 10,
                Top = 45,
                Width = tabTra.Width - 20,
                Height = tabTra.Height - 60,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };
            dgvTra.Columns.Add("Giai", "Giai");
            dgvTra.Columns.Add("SoTrung", "So trung");
            tabTra.Controls.AddRange(new Control[] { rdOffline, rdOnline, cbTraMien, dtpTraNgay, btnTraCuu, dgvTra });

            // Tab Vé
            rdVeOffline = new RadioButton { Left = 10, Top = 10, Width = 120, Checked = true, Text = "Nguon: Offline" };
            rdVeOnline = new RadioButton { Left = 140, Top = 10, Width = 180, Text = "Nguon: RSS (MinhNgoc)" };
            cbVeMien = new ComboBox { Left = 330, Top = 10, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbVeMien.Items.AddRange(new[] { "Bac", "Trung", "Nam" }); cbVeMien.SelectedIndex = 0;
            dtpVeNgay = new DateTimePicker { Left = 460, Top = 10, Width = 140, Format = DateTimePickerFormat.Short };
            txtVe = new TextBox { Left = 610, Top = 10, Width = 120, Text = "Nhap so ve", ForeColor = Color.Gray };
            txtVe.GotFocus += (s, e) => { if (txtVe.ForeColor == Color.Gray) { txtVe.Text = ""; txtVe.ForeColor = Color.Black; } };
            txtVe.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtVe.Text)) { txtVe.Text = "Nhap so ve"; txtVe.ForeColor = Color.Gray; } };
            btnVeTraCuu = new Button { Left = 740, Top = 10, Width = 120, Height = 26, Text = "Kiem tra" };
            btnVeLamMoi = new Button { Left = 870, Top = 10, Width = 120, Height = 26, Text = "Lam moi" };
            dgvVe = new DataGridView
            {
                Left = 10,
                Top = 45,
                Width = tabVe.Width - 20,
                Height = tabVe.Height - 60,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };
            dgvVe.Columns.Add("Giai", "Giai");
            dgvVe.Columns.Add("SoTrung", "So trung");
            dgvVe.Columns.Add("KetQua", "Ket qua");
            tabVe.Controls.AddRange(new Control[] { rdVeOffline, rdVeOnline, cbVeMien, dtpVeNgay, txtVe, btnVeTraCuu, btnVeLamMoi, dgvVe });
        }

        private void WireEvents()
        {
            btnNhapLuuMoi.Click += (s, e) => SaveManual(false);
            btnNhapCapNhat.Click += (s, e) => SaveManual(true);
            btnNhapXoa.Click += (s, e) => DeleteManual();
            btnNhapLamMoi.Click += (s, e) => dgvNhap.Rows.Clear();

            btnChonFolder.Click += (s, e) => { using (var dlg = new FolderBrowserDialog()) if (dlg.ShowDialog() == DialogResult.OK) txtFolder.Text = dlg.SelectedPath; };
            btnNapLamMoi.Click += (s, e) => { txtFolder.Clear(); dgvFile.Rows.Clear(); };
            btnNapFolder.Click += (s, e) => ImportFolder(txtFolder.Text.Trim());

            btnTraCuu.Click += async (s, e) => await DoTraCuuAsync();
            btnVeTraCuu.Click += async (s, e) => await DoCheckTicketAsync();
            btnVeLamMoi.Click += (s, e) => { txtVe.Text = "Nhap so ve"; txtVe.ForeColor = Color.Gray; dgvVe.Rows.Clear(); };
        }

        // ===== Nhập tay =====
        private Dictionary<string, List<string>> ReadManualGrid()
        {
            var dict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (DataGridViewRow r in dgvNhap.Rows)
            {
                if (r.IsNewRow) continue;
                var g = r.Cells["Giai"].Value;
                var s = r.Cells["So"].Value;
                if (g == null || s == null) continue;

                string prize = g.ToString().Trim();
                var nums = Regex.Matches(s.ToString(), @"\b\d{2,6}\b")
                                .Cast<Match>().Select(m => m.Value).ToList();
                if (nums.Count == 0) continue;
                if (!dict.ContainsKey(prize)) dict[prize] = new List<string>();
                dict[prize].AddRange(nums);
            }
            return dict;
        }

        private void SaveManual(bool overwrite)
        {
            string region = cbNhapMien.SelectedItem?.ToString() ?? "Bac";
            DateTime date = dtpNhapNgay.Value.Date;
            var data = ReadManualGrid();
            var ok = local.Save(region, date, data, overwrite);
            MessageBox.Show(ok ? (overwrite ? "Cap nhat OK" : "Luu moi OK")
                               : (overwrite ? "Khong co de cap nhat" : "Da co ngay nay, chon Cap nhat"));
        }

        private void DeleteManual()
        {
            string region = cbNhapMien.SelectedItem?.ToString() ?? "Bac";
            DateTime date = dtpNhapNgay.Value.Date;
            var ok = local.Delete(region, date);
            MessageBox.Show(ok ? "Da xoa" : "Khong co du lieu de xoa");
        }

        // ===== Nạp file =====
        private void ImportFolder(string folder)
        {
            dgvFile.Rows.Clear();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Thu muc khong ton tai!"); return;
            }
            string[] files = Directory.GetFiles(folder, "*.txt");
            foreach (var file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                string region = "", dateStr = "", status = "Thanh cong", note = "";
                try
                {
                    var parts = name.Split('_');
                    if (parts.Length != 2) { status = "Loi"; note = "Ten file khong hop le (Mien_yyyy-MM-dd)"; }
                    else
                    {
                        region = parts[0]; dateStr = parts[1];
                        DateTime date;
                        if (!DateTime.TryParseExact(dateStr, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out date)) { status = "Loi"; note = "Ngay sai dinh dang"; }
                        else
                        {
                            var data = new Dictionary<string, List<string>>();
                            foreach (var line in File.ReadAllLines(file))
                            {
                                if (string.IsNullOrWhiteSpace(line)) continue;
                                var gp = line.Split(':');
                                if (gp.Length == 2)
                                {
                                    string prize = gp[0].Trim();
                                    var nums = gp[1].Split(new char[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                    data[prize] = nums;
                                }
                            }
                            var ok = local.Save(region, date, data, false);
                            if (!ok) { status = "Bo qua"; note = "Da co ngay nay"; }
                        }
                    }
                }
                catch (Exception ex) { status = "Loi"; note = ex.Message; }
                dgvFile.Rows.Add(name, region, dateStr, status, note);
            }
            MessageBox.Show("Nap xong!");
        }

        // ===== Tra cứu (luôn in 10 hàng) =====
        private async Task DoTraCuuAsync()
        {
            dgvTra.Rows.Clear();
            string region = cbTraMien.SelectedItem?.ToString() ?? "Bac";
            DateTime date = dtpTraNgay.Value.Date;

            try
            {
                Dictionary<string, List<string>> data;
                if (rdOffline.Checked)
                {
                    data = local.Get(region, date);
                    if (data == null) { MessageBox.Show("Chua co du lieu offline ngay nay!"); return; }
                }
                else
                {
                    data = await RssProvider.GetByDateAsync(region, date);
                    if (data == null || data.Count == 0) { MessageBox.Show("RSS khong co du lieu ngay nay!"); return; }
                }

                foreach (var g in WindowsFormsApp1.PrizeMap.ORDER_10)
                {
                    var list = (data != null && data.ContainsKey(g)) ? data[g] : new List<string>();
                    dgvTra.Rows.Add(g, string.Join(" | ", list));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tra cuu: " + ex.Message);
            }
        }

        // ===== Tra vé (luôn in 10 hàng) =====
        private async Task DoCheckTicketAsync()
        {
            dgvVe.Rows.Clear();
            string region = cbVeMien.SelectedItem?.ToString() ?? "Bac";
            DateTime date = dtpVeNgay.Value.Date;
            string ticket = (txtVe.Text ?? "").Trim();
            if (string.IsNullOrEmpty(ticket) || txtVe.ForeColor == Color.Gray) { MessageBox.Show("Nhap so ve!"); return; }

            try
            {
                Dictionary<string, List<string>> data;
                if (rdVeOffline.Checked)
                {
                    data = local.Get(region, date);
                    if (data == null) { MessageBox.Show("Chua co du lieu offline ngay nay!"); return; }
                }
                else
                {
                    data = await RssProvider.GetByDateAsync(region, date);
                    if (data == null || data.Count == 0) { MessageBox.Show("RSS khong co du lieu ngay nay!"); return; }
                }

                foreach (var g in WindowsFormsApp1.PrizeMap.ORDER_10)
                {
                    var list = (data != null && data.ContainsKey(g)) ? data[g] : new List<string>();
                    string ketQua = list.Contains(ticket) ? "Trung" : "Khong trung";
                    dgvVe.Rows.Add(g, string.Join(" | ", list), ketQua);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi kiem tra ve: " + ex.Message);
            }
        }
    }
}
