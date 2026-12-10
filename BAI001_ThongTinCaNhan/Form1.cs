namespace BAI001_ThongTinCaNhan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show(
                "Vui lòng nhập họ tên!",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                object value = txtHoten.Focus();
                return;
            }
            else
            {
                string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

                int tuoi = DateTime.Now.Year - dtpNgaysinh.Value.Year;
      
                List<string> soThich = new List<string>();
                if (chkDocsach.Checked) soThich.Add("Đọc sách");
                if (chkThethao.Checked) soThich.Add("Thể thao");
                if (chkAmnhac.Checked) soThich.Add("Âm nhạc");
                string chuoiSoThich = soThich.Count > 0
                ? string.Join(", ", soThich)
                : "chưa chọn sở thích nào";

                lblKetqua1.Text = $"Xin chào: Giới tính: {gioiTinh}, Họ tên: {txtHoten.Text}, Tuổi: {tuoi}.\n" +
                $"Sở thích: {chuoiSoThich}";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        { 

        }

        
    }

}
