namespace Bai00_Thongtinnhanvien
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
            lblHoten = new Label();
            lblGioitinh = new Label();
            lblNgaysinh = new Label();
            lblSothich = new Label();
            lblKetqua1 = new Label();
            lblKetqua2 = new Label();
            txtHoten = new TextBox();
            btnXacnhan = new Button();
            ckDocsach = new CheckBox();
            ckNghenhac = new CheckBox();
            ckDulich = new CheckBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            dtNgaysinh = new DateTimePicker();
            SuspendLayout();
            // 
            // lblHoten
            // 
            lblHoten.AutoSize = true;
            lblHoten.Location = new Point(27, 28);
            lblHoten.Name = "lblHoten";
            lblHoten.Size = new Size(43, 15);
            lblHoten.TabIndex = 0;
            lblHoten.Text = "Họ tên";
            lblHoten.Click += label1_Click;
            // 
            // lblGioitinh
            // 
            lblGioitinh.AutoSize = true;
            lblGioitinh.Location = new Point(27, 76);
            lblGioitinh.Name = "lblGioitinh";
            lblGioitinh.Size = new Size(52, 15);
            lblGioitinh.TabIndex = 1;
            lblGioitinh.Text = "Giới tính";
            // 
            // lblNgaysinh
            // 
            lblNgaysinh.AutoSize = true;
            lblNgaysinh.Location = new Point(27, 128);
            lblNgaysinh.Name = "lblNgaysinh";
            lblNgaysinh.Size = new Size(60, 15);
            lblNgaysinh.TabIndex = 2;
            lblNgaysinh.Text = "Ngày sinh";
            // 
            // lblSothich
            // 
            lblSothich.AutoSize = true;
            lblSothich.Location = new Point(27, 176);
            lblSothich.Name = "lblSothich";
            lblSothich.Size = new Size(50, 15);
            lblSothich.TabIndex = 3;
            lblSothich.Text = "Sở thích";
            // 
            // lblKetqua1
            // 
            lblKetqua1.AutoSize = true;
            lblKetqua1.Location = new Point(27, 361);
            lblKetqua1.Name = "lblKetqua1";
            lblKetqua1.Size = new Size(22, 15);
            lblKetqua1.TabIndex = 4;
            lblKetqua1.Text = "---";
            // 
            // lblKetqua2
            // 
            lblKetqua2.AutoSize = true;
            lblKetqua2.Location = new Point(27, 395);
            lblKetqua2.Name = "lblKetqua2";
            lblKetqua2.Size = new Size(22, 15);
            lblKetqua2.TabIndex = 5;
            lblKetqua2.Text = "---";
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(98, 25);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(230, 23);
            txtHoten.TabIndex = 6;
            // 
            // btnXacnhan
            // 
            btnXacnhan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacnhan.ForeColor = Color.FromArgb(255, 128, 128);
            btnXacnhan.Location = new Point(98, 299);
            btnXacnhan.Name = "btnXacnhan";
            btnXacnhan.Size = new Size(142, 41);
            btnXacnhan.TabIndex = 7;
            btnXacnhan.Text = "Xác nhận";
            btnXacnhan.UseVisualStyleBackColor = true;
            btnXacnhan.Click += btnXacnhan_Click;
            // 
            // ckDocsach
            // 
            ckDocsach.AutoSize = true;
            ckDocsach.Checked = true;
            ckDocsach.CheckState = CheckState.Checked;
            ckDocsach.Location = new Point(98, 176);
            ckDocsach.Name = "ckDocsach";
            ckDocsach.Size = new Size(74, 19);
            ckDocsach.TabIndex = 8;
            ckDocsach.Text = "Đọc sách";
            ckDocsach.UseVisualStyleBackColor = true;
            // 
            // ckNghenhac
            // 
            ckNghenhac.AutoSize = true;
            ckNghenhac.Checked = true;
            ckNghenhac.CheckState = CheckState.Checked;
            ckNghenhac.Location = new Point(98, 220);
            ckNghenhac.Name = "ckNghenhac";
            ckNghenhac.Size = new Size(84, 19);
            ckNghenhac.TabIndex = 9;
            ckNghenhac.Text = "Nghe nhạc";
            ckNghenhac.UseVisualStyleBackColor = true;
            // 
            // ckDulich
            // 
            ckDulich.AutoSize = true;
            ckDulich.Checked = true;
            ckDulich.CheckState = CheckState.Checked;
            ckDulich.Location = new Point(98, 259);
            ckDulich.Name = "ckDulich";
            ckDulich.Size = new Size(63, 19);
            ckDulich.TabIndex = 10;
            ckDulich.Text = "Du lịch";
            ckDulich.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(98, 76);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 11;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(235, 76);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 12;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // dtNgaysinh
            // 
            dtNgaysinh.CustomFormat = "28/09/2006";
            dtNgaysinh.Format = DateTimePickerFormat.Custom;
            dtNgaysinh.Location = new Point(98, 128);
            dtNgaysinh.Name = "dtNgaysinh";
            dtNgaysinh.Size = new Size(230, 23);
            dtNgaysinh.TabIndex = 13;
            dtNgaysinh.Value = new DateTime(2006, 9, 28, 0, 0, 0, 0);
            dtNgaysinh.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 450);
            Controls.Add(dtNgaysinh);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(ckDulich);
            Controls.Add(ckNghenhac);
            Controls.Add(ckDocsach);
            Controls.Add(btnXacnhan);
            Controls.Add(txtHoten);
            Controls.Add(lblKetqua2);
            Controls.Add(lblKetqua1);
            Controls.Add(lblSothich);
            Controls.Add(lblNgaysinh);
            Controls.Add(lblGioitinh);
            Controls.Add(lblHoten);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Thông tin cua nhân viên nè";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblKetqua1;
        private Label lblKetqua2;
        private Label label6;
        private TextBox txtHoten;
        private Button btnXacnhan;
        private CheckBox ckDocsach;
        private CheckBox ckNghenhac;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox ckDulich;
        private RadioButton rdoNam;
        private RadioButton radioButton1;
        private RadioButton rdoNu;
        private DateTimePicker dtNgaysinh;
        private Label lblHoten;
        private Label lblGioitinh;
        private Label lblNgaysinh;
        private Label lblSothich;
    }
}
