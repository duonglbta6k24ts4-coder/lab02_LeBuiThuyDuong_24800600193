namespace Bai01_Xaydungmaytinh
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
            lblSothu1 = new Label();
            lblSothu2 = new Label();
            lstLichsu = new ListBox();
            this.txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            lblKetqua = new Label();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoalichsu = new Button();
            lblLichsu = new Label();
            SuspendLayout();
            // 
            // lblSothu1
            // 
            lblSothu1.AutoSize = true;
            lblSothu1.Location = new Point(29, 39);
            lblSothu1.Name = "lblSothu1";
            lblSothu1.Size = new Size(50, 15);
            lblSothu1.TabIndex = 0;
            lblSothu1.Text = "Số thứ 1";
            // 
            // lblSothu2
            // 
            lblSothu2.AutoSize = true;
            lblSothu2.Location = new Point(29, 95);
            lblSothu2.Name = "lblSothu2";
            lblSothu2.Size = new Size(50, 15);
            lblSothu2.TabIndex = 1;
            lblSothu2.Text = "Số thứ 2";
            // 
            // lstLichsu
            // 
            lstLichsu.FormattingEnabled = true;
            lstLichsu.Location = new Point(29, 344);
            lstLichsu.Name = "lstLichsu";
            lstLichsu.Size = new Size(431, 94);
            lstLichsu.TabIndex = 2;
            lstLichsu.SelectedIndexChanged += lstLichsu_SelectedIndexChanged;
            // 
            // txtSo1
            // 
            this.txtSo1.Location = new Point(106, 39);
            this.txtSo1.Name = "txtSo1";
            this.txtSo1.Size = new Size(354, 23);
            this.txtSo1.TabIndex = 3;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(106, 95);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(354, 23);
            txtSo2.TabIndex = 4;
            // 
            // lblKetqua
            // 
            lblKetqua.AutoSize = true;
            lblKetqua.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetqua.ForeColor = Color.Blue;
            lblKetqua.Location = new Point(29, 259);
            lblKetqua.Name = "lblKetqua";
            lblKetqua.Size = new Size(80, 21);
            lblKetqua.TabIndex = 5;
            lblKetqua.Text = "Kết quả : ";
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCong.Location = new Point(29, 171);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(75, 49);
            btnCong.TabIndex = 6;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPheptinh_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTru.Location = new Point(147, 171);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(75, 49);
            btnTru.TabIndex = 7;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPheptinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhan.Location = new Point(262, 171);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(75, 49);
            btnNhan.TabIndex = 8;
            btnNhan.Text = "×";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPheptinh_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChia.Location = new Point(385, 171);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(75, 49);
            btnChia.TabIndex = 9;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPheptinh_Click;
            // 
            // btnXoalichsu
            // 
            btnXoalichsu.Location = new Point(365, 251);
            btnXoalichsu.Name = "btnXoalichsu";
            btnXoalichsu.Size = new Size(95, 23);
            btnXoalichsu.TabIndex = 10;
            btnXoalichsu.Text = "Xóa lịch sử";
            btnXoalichsu.UseVisualStyleBackColor = true;
            btnXoalichsu.Click += btnXoalichsu_Click;
            // 
            // lblLichsu
            // 
            lblLichsu.AutoSize = true;
            lblLichsu.Location = new Point(29, 308);
            lblLichsu.Name = "lblLichsu";
            lblLichsu.Size = new Size(95, 15);
            lblLichsu.TabIndex = 11;
            lblLichsu.Text = "Lịch sử tính toán";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 450);
            Controls.Add(lblLichsu);
            Controls.Add(btnXoalichsu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(lblKetqua);
            Controls.Add(txtSo2);
            Controls.Add(this.txtSo1);
            Controls.Add(lstLichsu);
            Controls.Add(lblSothu2);
            Controls.Add(lblSothu1);
            Name = "Form1";
            Text = "Máy tính 4 phép tính";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSothu1;
        private Label lblSothu2;
        private ListBox lstLichsu;
        private TextBox txtSo1;
        private TextBox txtSothu1;
        private TextBox txtSo2;
        private Label lblKetqua;
        private ListBox listBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button btnChia;
        private Button btnXoalichsu;
        private Label lblLichsu;
    }
}
