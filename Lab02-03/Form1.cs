using System.Globalization;

namespace Lab02_03
{
    public partial class Form1 : Form
    {
        private const int GIA_VE = 80000;
        private const int SO_GHE_TOI_DA = 8;
        private const int KICH_THUOC_GHE = 48;
        private const int KHOANG_CACH = 8;
        private static readonly Color MAU_TRONG = Color.White;
        private static readonly Color MAU_DANG_CHON = Color.Gold;
        private static readonly Color MAU_DA_BAN = Color.IndianRed;

        private readonly List<Button> danhSachGheDangChon = new();
        private int phimHienTaiIndex = 0;
        private bool dangHuyDoiPhim = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboPhim.Items.AddRange(new object[]
            {
                "Avatar: Dòng Chảy Của Cát",
                "Người Nhện: Đa Vũ Trụ",
                "Elio",
                "Lật Mặt 8"
            });
            dangHuyDoiPhim = true;
            cboPhim.SelectedIndex = 0;
            phimHienTaiIndex = 0;
            dangHuyDoiPhim = false;

            string hang = "ABCDE";
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var btn = new Button
                    {
                        Text = $"{hang[r]}{c + 1}",
                        Size = new Size(KICH_THUOC_GHE, KICH_THUOC_GHE - 8),
                        Location = new Point(c * (KICH_THUOC_GHE + KHOANG_CACH), r * (KICH_THUOC_GHE - 8 + KHOANG_CACH)),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = MAU_TRONG,
                        ForeColor = Color.Black,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        Tag = "Trong"
                    };
                    btn.FlatAppearance.BorderColor = Color.DimGray;
                    btn.Click += btnGhe_Click;
                    panelSoDoGhe.Controls.Add(btn);
                }
            }
            CapNhatThongTin();
        }

        private void btnGhe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            string trangThai = (string)btn.Tag!;
            if (trangThai == "DaBan")
            {
                MessageBox.Show($"Ghế {btn.Text} đã được đặt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (trangThai == "Trong")
            {
                if (danhSachGheDangChon.Count >= SO_GHE_TOI_DA)
                {
                    MessageBox.Show("Mỗi lượt đặt tối đa 8 ghế!", "Vượt giới hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                btn.Tag = "DangChon";
                btn.BackColor = MAU_DANG_CHON;
                danhSachGheDangChon.Add(btn);
            }
            else
            {
                btn.Tag = "Trong";
                btn.BackColor = MAU_TRONG;
                danhSachGheDangChon.Remove(btn);
            }
            CapNhatThongTin();
        }

        private void CapNhatThongTin()
        {
            if (danhSachGheDangChon.Count == 0)
            {
                lblGheDaChon.Text = "(chưa chọn ghế nào)";
                lblTongTien.Text = "0đ";
                return;
            }
            lblGheDaChon.Text = string.Join(", ", danhSachGheDangChon.Select(b => b.Text));
            int tong = danhSachGheDangChon.Count * GIA_VE;
            lblTongTien.Text = $"{tong.ToString("N0", CultureInfo.InvariantCulture)}đ";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (danhSachGheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string ds = string.Join(", ", danhSachGheDangChon.Select(b => b.Text));
            string tien = (danhSachGheDangChon.Count * GIA_VE).ToString("N0", CultureInfo.InvariantCulture);
            var kq = MessageBox.Show($"Xác nhận đặt {danhSachGheDangChon.Count} ghế: {ds}\nTổng tiền: {tien}đ?",
                "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            foreach (var btn in danhSachGheDangChon)
            {
                btn.Tag = "DaBan";
                btn.BackColor = MAU_DA_BAN;
                btn.ForeColor = Color.White;
            }
            danhSachGheDangChon.Clear();
            CapNhatThongTin();
            MessageBox.Show("Đặt vé thành công! Chúc bạn xem phim vui vẻ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHuyChon_Click(object sender, EventArgs e)
        {
            foreach (var btn in panelSoDoGhe.Controls.OfType<Button>())
            {
                if ((string?)btn.Tag == "DangChon")
                {
                    btn.Tag = "Trong";
                    btn.BackColor = MAU_TRONG;
                    btn.ForeColor = Color.Black;
                }
            }
            danhSachGheDangChon.Clear();
            CapNhatThongTin();
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangHuyDoiPhim || cboPhim.SelectedIndex == phimHienTaiIndex) return;

            if (danhSachGheDangChon.Count > 0)
            {
                var kq = MessageBox.Show("Đổi phim sẽ hủy các ghế đang chọn. Tiếp tục?", "Đổi phim",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes)
                {
                    dangHuyDoiPhim = true;
                    cboPhim.SelectedIndex = phimHienTaiIndex;
                    dangHuyDoiPhim = false;
                    return;
                }
            }
            phimHienTaiIndex = cboPhim.SelectedIndex;
            foreach (var btn in panelSoDoGhe.Controls.OfType<Button>())
            {
                btn.Tag = "Trong";
                btn.BackColor = MAU_TRONG;
                btn.ForeColor = Color.Black;
            }
            danhSachGheDangChon.Clear();
            CapNhatThongTin();
        }
    }
}
