namespace BAI001_ThongTinCaNhan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblKetqua1 = new Label();
            txtHoten = new TextBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            dtpNgaysinh = new DateTimePicker();
            chkDocsach = new CheckBox();
            chkThethao = new CheckBox();
            chkAmnhac = new CheckBox();
            btnXacNhan = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 163);
            label1.Name = "label1";
            label1.Size = new Size(82, 19);
            label1.TabIndex = 0;
            label1.Text = "Họ và Tên:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 207);
            label2.Name = "label2";
            label2.Size = new Size(79, 19);
            label2.TabIndex = 0;
            label2.Text = "Giới Tính:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 248);
            label3.Name = "label3";
            label3.Size = new Size(83, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày Sinh:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 291);
            label4.Name = "label4";
            label4.Size = new Size(74, 19);
            label4.TabIndex = 0;
            label4.Text = "Sở Thích:";
            // 
            // lblKetqua1
            // 
            lblKetqua1.AutoSize = true;
            lblKetqua1.ForeColor = Color.Blue;
            lblKetqua1.Location = new Point(72, 491);
            lblKetqua1.Name = "lblKetqua1";
            lblKetqua1.Size = new Size(27, 19);
            lblKetqua1.TabIndex = 0;
            lblKetqua1.Text = "---";
            lblKetqua1.Click += label5_Click;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(191, 163);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(300, 27);
            txtHoten.TabIndex = 1;
            txtHoten.TextChanged += textBox1_TextChanged;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(191, 207);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 23);
            rdoNam.TabIndex = 2;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(360, 207);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(51, 23);
            rdoNu.TabIndex = 2;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // dtpNgaysinh
            // 
            dtpNgaysinh.Format = DateTimePickerFormat.Short;
            dtpNgaysinh.Location = new Point(191, 248);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(281, 27);
            dtpNgaysinh.TabIndex = 3;
            // 
            // chkDocsach
            // 
            chkDocsach.AutoSize = true;
            chkDocsach.Location = new Point(191, 291);
            chkDocsach.Name = "chkDocsach";
            chkDocsach.Size = new Size(96, 23);
            chkDocsach.TabIndex = 4;
            chkDocsach.Text = "Đọc Sách";
            chkDocsach.UseVisualStyleBackColor = true;
            // 
            // chkThethao
            // 
            chkThethao.AutoSize = true;
            chkThethao.Location = new Point(191, 331);
            chkThethao.Name = "chkThethao";
            chkThethao.Size = new Size(93, 23);
            chkThethao.TabIndex = 4;
            chkThethao.Text = "Thể Thao";
            chkThethao.UseVisualStyleBackColor = true;
            // 
            // chkAmnhac
            // 
            chkAmnhac.AutoSize = true;
            chkAmnhac.Location = new Point(191, 375);
            chkAmnhac.Name = "chkAmnhac";
            chkAmnhac.Size = new Size(94, 23);
            chkAmnhac.TabIndex = 4;
            chkAmnhac.Text = "Âm Nhạc";
            chkAmnhac.UseVisualStyleBackColor = true;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.White;
            btnXacNhan.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhan.ForeColor = Color.Blue;
            btnXacNhan.Location = new Point(216, 419);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(148, 47);
            btnXacNhan.TabIndex = 5;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(178, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(546, 598);
            Controls.Add(pictureBox1);
            Controls.Add(btnXacNhan);
            Controls.Add(chkAmnhac);
            Controls.Add(chkThethao);
            Controls.Add(chkDocsach);
            Controls.Add(dtpNgaysinh);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(txtHoten);
            Controls.Add(lblKetqua1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Thông tin nhân viên";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblKetqua1;
        private TextBox txtHoten;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private DateTimePicker dtpNgaysinh;
        private CheckBox chkDocsach;
        private CheckBox chkThethao;
        private CheckBox chkAmnhac;
        private Button btnXacNhan;
        private PictureBox pictureBox1;
    }
}
