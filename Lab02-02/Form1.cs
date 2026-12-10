using System.ComponentModel;
using System.Globalization;

namespace Lab02_02
{
    public partial class Form1 : Form
    {
        private readonly List<SinhVien> danhSachSV = new List<SinhVien>();
        private string? maSVDangSua = null;
        private bool dangKhoiTao = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            KhoiTaoDuLieuMau();
            KhoiTaoComboBoxKhoa();
            KhoiTaoCotDataGridView();
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dangKhoiTao = false;
            CapNhatDataGridView();
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });
        }

        private void KhoiTaoComboBoxKhoa()
        {
            string[] khoa = { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Ngôn ngữ Anh", "Dược" };
            cboKhoa.Items.AddRange(khoa);
            cboKhoa.SelectedIndex = 0;
            cboLocKhoa.Items.Add("Tất cả");
            cboLocKhoa.Items.AddRange(khoa);
            cboLocKhoa.SelectedIndex = 0;
        }

        private void KhoiTaoCotDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaSV", HeaderText = "Mã SV", DataPropertyName = "MaSV" });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHoTen", HeaderText = "Họ và Tên", DataPropertyName = "HoTen" });
            var colNgaySinh = new DataGridViewTextBoxColumn { Name = "colNgaySinh", HeaderText = "Ngày sinh", DataPropertyName = "NgaySinh" };
            colNgaySinh.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvSinhVien.Columns.Add(colNgaySinh);
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGioiTinh", HeaderText = "Giới tính", DataPropertyName = "GioiTinh" });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKhoa", HeaderText = "Khoa", DataPropertyName = "Khoa" });
            var colDiem = new DataGridViewTextBoxColumn { Name = "colDiemTB", HeaderText = "Điểm TB", DataPropertyName = "DiemTB" };
            colDiem.DefaultCellStyle.NullValue = "Chưa có";
            dgvSinhVien.Columns.Add(colDiem);
        }

        private void CapNhatDataGridView()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            IEnumerable<SinhVien> query = danhSachSV;
            if (tuKhoa.Length > 0)
            {
                query = query.Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
            }
            if (cboLocKhoa.SelectedIndex > 0)
            {
                string khoa = cboLocKhoa.SelectedItem!.ToString()!;
                query = query.Where(sv => sv.Khoa == khoa);
            }
            var ketQua = query.ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = new BindingList<SinhVien>(ketQua);
            dgvSinhVien.ClearSelection();
            dgvSinhVien.CurrentCell = null;

            lblTongSo.Text = ketQua.Count != danhSachSV.Count
                ? $"Tổng số sinh viên: {ketQua.Count} / {danhSachSV.Count}"
                : $"Tổng số sinh viên: {danhSachSV.Count}";

            var thongKe = danhSachSV.GroupBy(sv => sv.Khoa).Select(g => $"{g.Key}: {g.Count()}").ToList();
            lblThongKeKhoa.Text = "Thống kê theo khoa: " + (thongKe.Count > 0 ? string.Join(" | ", thongKe) : "(trống)");
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvSinhVien.Columns[e.ColumnIndex].Name == "colDiemTB")
            {
                if (e.Value == null || e.Value == DBNull.Value)
                {
                    e.Value = "Chưa có";
                    e.FormattingApplied = true;
                }
                else if (e.Value is double d)
                {
                    e.Value = d.ToString("0.##", CultureInfo.InvariantCulture);
                    e.FormattingApplied = true;
                }
            }
        }

        private bool ValidateNhapLieu(bool kiemTraMaSV, out double? diemTB)
        {
            diemTB = null;
            if (kiemTraMaSV)
            {
                string ma = txtMaSV.Text.Trim();
                if (ma.Length == 0)
                {
                    MessageBox.Show("Vui lòng nhập mã sinh viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSV.Focus();
                    return false;
                }
                if (danhSachSV.Any(sv => sv.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSV.Focus();
                    return false;
                }
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (cboKhoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }
            string diemText = txtDiemTB.Text.Trim();
            if (diemText.Length > 0)
            {
                if (!double.TryParse(diemText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = d;
            }
            return true;
        }

        private string LayGioiTinh() => rdoNam.Checked ? "Nam" : "Nữ";

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateNhapLieu(true, out double? diemTB)) return;
            danhSachSV.Add(new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = LayGioiTinh(),
                Khoa = cboKhoa.SelectedItem!.ToString()!,
                DiemTB = diemTB
            });
            CapNhatDataGridView();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;
            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh != "Nam";
            int idx = cboKhoa.Items.IndexOf(sv.Khoa);
            if (idx >= 0) cboKhoa.SelectedIndex = idx;
            txtDiemTB.Text = sv.DiemTB?.ToString(CultureInfo.InvariantCulture) ?? "";
            maSVDangSua = sv.MaSV;
            txtMaSV.ReadOnly = true;
            txtMaSV.BackColor = SystemColors.Control;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maSVDangSua))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateNhapLieu(false, out double? diemTB)) return;
            var sv = danhSachSV.FirstOrDefault(s => s.MaSV == maSVDangSua);
            if (sv == null) return;
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value.Date;
            sv.GioiTinh = LayGioiTinh();
            sv.Khoa = cboKhoa.SelectedItem!.ToString()!;
            sv.DiemTB = diemTB;
            CapNhatDataGridView();
            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SinhVien? sv = null;
            if (!string.IsNullOrEmpty(maSVDangSua))
                sv = danhSachSV.FirstOrDefault(s => s.MaSV == maSVDangSua);
            sv ??= dgvSinhVien.CurrentRow?.DataBoundItem as SinhVien;
            if (sv == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var kq = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {sv.HoTen} ({sv.MaSV})?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                danhSachSV.Remove(sv);
                CapNhatDataGridView();
                LamMoiForm();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            txtMaSV.ReadOnly = false;
            txtMaSV.BackColor = SystemColors.Window;
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            cboKhoa.SelectedIndex = 0;
            maSVDangSua = null;
            dgvSinhVien.ClearSelection();
            dgvSinhVien.CurrentCell = null;
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) CapNhatDataGridView();
        }

        private void cboLocKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) CapNhatDataGridView();
        }
    }
}
