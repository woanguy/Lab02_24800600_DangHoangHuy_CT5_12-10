namespace Lab02_03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblPhim = new Label();
            cboPhim = new ComboBox();
            lblManHinh = new Label();
            panelSoDoGhe = new Panel();
            pnlMauTrong = new Panel();
            lblChuThichTrong = new Label();
            pnlMauDangChon = new Panel();
            lblChuThichDangChon = new Label();
            pnlMauDaBan = new Panel();
            lblChuThichDaBan = new Label();
            lblTieuDeGhe = new Label();
            lblGheDaChon = new Label();
            lblTieuDeTien = new Label();
            lblTongTien = new Label();
            btnXacNhan = new Button();
            btnHuyChon = new Button();
            SuspendLayout();
            // 
            // lblPhim
            // 
            lblPhim.AutoSize = true;
            lblPhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhim.Location = new Point(24, 24);
            lblPhim.Name = "lblPhim";
            lblPhim.Size = new Size(42, 17);
            lblPhim.TabIndex = 0;
            lblPhim.Text = "Phim:";
            // 
            // cboPhim
            // 
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(84, 20);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(340, 25);
            cboPhim.TabIndex = 1;
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            // 
            // lblManHinh
            // 
            lblManHinh.BackColor = Color.FromArgb(226, 232, 240);
            lblManHinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblManHinh.ForeColor = Color.FromArgb(100, 110, 125);
            lblManHinh.Location = new Point(24, 68);
            lblManHinh.Name = "lblManHinh";
            lblManHinh.Size = new Size(440, 24);
            lblManHinh.TabIndex = 2;
            lblManHinh.Text = "MÀN HÌNH";
            lblManHinh.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelSoDoGhe
            // 
            panelSoDoGhe.BackColor = Color.Transparent;
            panelSoDoGhe.Location = new Point(24, 102);
            panelSoDoGhe.Name = "panelSoDoGhe";
            panelSoDoGhe.Size = new Size(448, 242);
            panelSoDoGhe.TabIndex = 3;
            // 
            // pnlMauTrong
            // 
            pnlMauTrong.BackColor = Color.White;
            pnlMauTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlMauTrong.Location = new Point(24, 425);
            pnlMauTrong.Name = "pnlMauTrong";
            pnlMauTrong.Size = new Size(18, 18);
            pnlMauTrong.TabIndex = 4;
            // 
            // lblChuThichTrong
            // 
            lblChuThichTrong.AutoSize = true;
            lblChuThichTrong.Location = new Point(48, 426);
            lblChuThichTrong.Name = "lblChuThichTrong";
            lblChuThichTrong.Size = new Size(40, 17);
            lblChuThichTrong.TabIndex = 5;
            lblChuThichTrong.Text = "Trống";
            // 
            // pnlMauDangChon
            // 
            pnlMauDangChon.BackColor = Color.Gold;
            pnlMauDangChon.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDangChon.Location = new Point(130, 425);
            pnlMauDangChon.Name = "pnlMauDangChon";
            pnlMauDangChon.Size = new Size(18, 18);
            pnlMauDangChon.TabIndex = 6;
            // 
            // lblChuThichDangChon
            // 
            lblChuThichDangChon.AutoSize = true;
            lblChuThichDangChon.Location = new Point(154, 426);
            lblChuThichDangChon.Name = "lblChuThichDangChon";
            lblChuThichDangChon.Size = new Size(64, 17);
            lblChuThichDangChon.TabIndex = 7;
            lblChuThichDangChon.Text = "Đang chọn";
            // 
            // pnlMauDaBan
            // 
            pnlMauDaBan.BackColor = Color.IndianRed;
            pnlMauDaBan.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDaBan.Location = new Point(260, 425);
            pnlMauDaBan.Name = "pnlMauDaBan";
            pnlMauDaBan.Size = new Size(18, 18);
            pnlMauDaBan.TabIndex = 8;
            // 
            // lblChuThichDaBan
            // 
            lblChuThichDaBan.AutoSize = true;
            lblChuThichDaBan.Location = new Point(284, 426);
            lblChuThichDaBan.Name = "lblChuThichDaBan";
            lblChuThichDaBan.Size = new Size(42, 17);
            lblChuThichDaBan.TabIndex = 9;
            lblChuThichDaBan.Text = "Đã bán";
            // 
            // lblTieuDeGhe
            // 
            lblTieuDeGhe.AutoSize = true;
            lblTieuDeGhe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTieuDeGhe.Location = new Point(505, 102);
            lblTieuDeGhe.Name = "lblTieuDeGhe";
            lblTieuDeGhe.Size = new Size(90, 17);
            lblTieuDeGhe.TabIndex = 10;
            lblTieuDeGhe.Text = "Ghế đã chọn:";
            // 
            // lblGheDaChon
            // 
            lblGheDaChon.AutoSize = true;
            lblGheDaChon.ForeColor = Color.FromArgb(55, 65, 81);
            lblGheDaChon.Location = new Point(505, 130);
            lblGheDaChon.MaximumSize = new Size(260, 0);
            lblGheDaChon.Name = "lblGheDaChon";
            lblGheDaChon.Size = new Size(120, 17);
            lblGheDaChon.TabIndex = 11;
            lblGheDaChon.Text = "(chưa chọn ghế nào)";
            // 
            // lblTieuDeTien
            // 
            lblTieuDeTien.AutoSize = true;
            lblTieuDeTien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTieuDeTien.Location = new Point(505, 222);
            lblTieuDeTien.Name = "lblTieuDeTien";
            lblTieuDeTien.Size = new Size(69, 17);
            lblTieuDeTien.TabIndex = 12;
            lblTieuDeTien.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(215, 58, 58);
            lblTongTien.Location = new Point(505, 248);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(36, 32);
            lblTongTien.TabIndex = 13;
            lblTongTien.Text = "0đ";
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.FromArgb(22, 138, 78);
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(505, 310);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(255, 44);
            btnXacNhan.TabIndex = 14;
            btnXacNhan.Text = "Xác nhận đặt vé";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuyChon
            // 
            btnHuyChon.BackColor = Color.FromArgb(115, 118, 122);
            btnHuyChon.FlatAppearance.BorderSize = 0;
            btnHuyChon.FlatStyle = FlatStyle.Flat;
            btnHuyChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHuyChon.ForeColor = Color.White;
            btnHuyChon.Location = new Point(505, 366);
            btnHuyChon.Name = "btnHuyChon";
            btnHuyChon.Size = new Size(255, 44);
            btnHuyChon.TabIndex = 15;
            btnHuyChon.Text = "Hủy chọn ghế";
            btnHuyChon.UseVisualStyleBackColor = false;
            btnHuyChon.Click += btnHuyChon_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 250);
            ClientSize = new Size(790, 490);
            Controls.Add(btnHuyChon);
            Controls.Add(btnXacNhan);
            Controls.Add(lblTongTien);
            Controls.Add(lblTieuDeTien);
            Controls.Add(lblGheDaChon);
            Controls.Add(lblTieuDeGhe);
            Controls.Add(lblChuThichDaBan);
            Controls.Add(pnlMauDaBan);
            Controls.Add(lblChuThichDangChon);
            Controls.Add(pnlMauDangChon);
            Controls.Add(lblChuThichTrong);
            Controls.Add(pnlMauTrong);
            Controls.Add(panelSoDoGhe);
            Controls.Add(lblManHinh);
            Controls.Add(cboPhim);
            Controls.Add(lblPhim);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đặt Vé Xem Phim";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhim;
        private ComboBox cboPhim;
        private Label lblManHinh;
        private Panel panelSoDoGhe;
        private Panel pnlMauTrong;
        private Label lblChuThichTrong;
        private Panel pnlMauDangChon;
        private Label lblChuThichDangChon;
        private Panel pnlMauDaBan;
        private Label lblChuThichDaBan;
        private Label lblTieuDeGhe;
        private Label lblGheDaChon;
        private Label lblTieuDeTien;
        private Label lblTongTien;
        private Button btnXacNhan;
        private Button btnHuyChon;
    }
}
