namespace MayTinh4PhepTinh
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
            btnCong = new Button();
            lblKetQua = new Label();
            label4 = new Label();
            lstLichSu = new ListBox();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            pictureBox1 = new PictureBox();
            btnXoaLichSu = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 113);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 168);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 0;
            label2.Text = "Số thứ 2:";
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCong.Location = new Point(40, 232);
            btnCong.Name = "btnCong";
            btnCong.RightToLeft = RightToLeft.No;
            btnCong.Size = new Size(94, 47);
            btnCong.TabIndex = 1;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPheptinh_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = Color.Blue;
            lblKetQua.Location = new Point(58, 331);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(27, 20);
            lblKetQua.TabIndex = 2;
            lblKetQua.Text = "---";
            lblKetQua.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 377);
            label4.Name = "label4";
            label4.Size = new Size(132, 20);
            label4.TabIndex = 3;
            label4.Text = "Lịch sử thanh toán:";
            label4.Click += label4_Click;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(58, 409);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(420, 104);
            lstLichSu.TabIndex = 4;
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(139, 113);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(370, 27);
            txtSo1.TabIndex = 5;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(139, 168);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(370, 27);
            txtSo2.TabIndex = 5;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTru.Location = new Point(162, 232);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(94, 47);
            btnTru.TabIndex = 1;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPheptinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhan.Location = new Point(292, 232);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(94, 47);
            btnNhan.TabIndex = 1;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPheptinh_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChia.Location = new Point(415, 232);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(94, 47);
            btnChia.TabIndex = 1;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPheptinh_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(223, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(123, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(358, 530);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(120, 35);
            btnXoaLichSu.TabIndex = 7;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 585);
            Controls.Add(btnXoaLichSu);
            Controls.Add(pictureBox1);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(lstLichSu);
            Controls.Add(label4);
            Controls.Add(lblKetQua);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Máy tính 4 phép tính";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnCong;
        private Label lblKetQua;
        private Label label4;
        private ListBox lstLichSu;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private PictureBox pictureBox1;
        private Button btnXoaLichSu;
    }
}
