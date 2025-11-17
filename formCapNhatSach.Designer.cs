namespace BaiTapNhom
{
    partial class formCapNhatSach
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.txtTacGia = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pbHinh = new System.Windows.Forms.PictureBox();
            this.txtHinh = new System.Windows.Forms.TextBox();
            this.btnChonHinh = new System.Windows.Forms.Button();
            this.ofdHinh = new System.Windows.Forms.OpenFileDialog();
            this.cbNguonGoc = new System.Windows.Forms.ComboBox();
            this.cbChuDe = new System.Windows.Forms.ComboBox();
            this.TipGoiY = new System.Windows.Forms.ToolTip(this.components);
            this.cbTang = new System.Windows.Forms.ComboBox();
            this.cbTheLoai = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtNguoiChoMuon = new System.Windows.Forms.TextBox();
            this.nudMua = new System.Windows.Forms.NumericUpDown();
            this.dtpNgayTra = new System.Windows.Forms.DateTimePicker();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.dtpNamXB = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTrangThaiTra = new System.Windows.Forms.Label();
            this.cbTrangThaiTra = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbHinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMua)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(312, 124);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên sách";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(766, 189);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Chủ đề";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(766, 129);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tầng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(767, 66);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 22);
            this.label5.TabIndex = 4;
            this.label5.Text = "Giá bán";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(312, 317);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 22);
            this.label6.TabIndex = 5;
            this.label6.Text = "Nguồn gốc";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(766, 263);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 22);
            this.label7.TabIndex = 6;
            this.label7.Text = "Tác giả";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(312, 250);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 22);
            this.label8.TabIndex = 7;
            this.label8.Text = "Năm xuất bản";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(312, 191);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 22);
            this.label9.TabIndex = 8;
            this.label9.Text = "Thể loại";
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(432, 115);
            this.txtTenSach.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(299, 30);
            this.txtTenSach.TabIndex = 10;
            // 
            // txtTacGia
            // 
            this.txtTacGia.Location = new System.Drawing.Point(918, 255);
            this.txtTacGia.Margin = new System.Windows.Forms.Padding(4);
            this.txtTacGia.Name = "txtTacGia";
            this.txtTacGia.Size = new System.Drawing.Size(274, 30);
            this.txtTacGia.TabIndex = 18;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ForeColor = System.Drawing.Color.Black;
            this.btnOK.Location = new System.Drawing.Point(432, 417);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(79, 32);
            this.btnOK.TabIndex = 22;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(636, 417);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(95, 32);
            this.btnCancel.TabIndex = 23;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(432, 53);
            this.txtID.Margin = new System.Windows.Forms.Padding(4);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(299, 30);
            this.txtID.TabIndex = 50;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(314, 61);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(30, 22);
            this.label11.TabIndex = 49;
            this.label11.Text = "ID";
            // 
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThoat.ForeColor = System.Drawing.Color.Black;
            this.btnThoat.Location = new System.Drawing.Point(534, 417);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(81, 32);
            this.btnThoat.TabIndex = 51;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pbHinh);
            this.groupBox1.Location = new System.Drawing.Point(34, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(241, 262);
            this.groupBox1.TabIndex = 52;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hình ảnh";
            // 
            // pbHinh
            // 
            this.pbHinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbHinh.Location = new System.Drawing.Point(3, 26);
            this.pbHinh.Name = "pbHinh";
            this.pbHinh.Size = new System.Drawing.Size(235, 233);
            this.pbHinh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbHinh.TabIndex = 0;
            this.pbHinh.TabStop = false;
            // 
            // txtHinh
            // 
            this.txtHinh.Location = new System.Drawing.Point(37, 317);
            this.txtHinh.Name = "txtHinh";
            this.txtHinh.ReadOnly = true;
            this.txtHinh.Size = new System.Drawing.Size(190, 30);
            this.txtHinh.TabIndex = 53;
            this.txtHinh.TextChanged += new System.EventHandler(this.txtHinh_TextChanged);
            // 
            // btnChonHinh
            // 
            this.btnChonHinh.AutoSize = true;
            this.btnChonHinh.ForeColor = System.Drawing.Color.Black;
            this.btnChonHinh.Location = new System.Drawing.Point(233, 317);
            this.btnChonHinh.Name = "btnChonHinh";
            this.btnChonHinh.Size = new System.Drawing.Size(39, 32);
            this.btnChonHinh.TabIndex = 54;
            this.btnChonHinh.Text = "...";
            this.TipGoiY.SetToolTip(this.btnChonHinh, "Chọn hình");
            this.btnChonHinh.UseVisualStyleBackColor = true;
            this.btnChonHinh.Click += new System.EventHandler(this.btnChonHinh_Click);
            // 
            // ofdHinh
            // 
            this.ofdHinh.FileName = "Chọn hình";
            this.ofdHinh.Filter = "\"Image File(*.bmp;*.jpg;*.png)|*.bmp;*.jpg;*.png";
            // 
            // cbNguonGoc
            // 
            this.cbNguonGoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNguonGoc.FormattingEnabled = true;
            this.cbNguonGoc.Items.AddRange(new object[] {
            "Sỡ hữu cá nhân",
            "Mượn từ người khác"});
            this.cbNguonGoc.Location = new System.Drawing.Point(432, 309);
            this.cbNguonGoc.Name = "cbNguonGoc";
            this.cbNguonGoc.Size = new System.Drawing.Size(299, 30);
            this.cbNguonGoc.TabIndex = 55;
            this.cbNguonGoc.SelectedIndexChanged += new System.EventHandler(this.cbNguonGoc_SelectedIndexChanged);
            // 
            // cbChuDe
            // 
            this.cbChuDe.FormattingEnabled = true;
            this.cbChuDe.Location = new System.Drawing.Point(918, 187);
            this.cbChuDe.Name = "cbChuDe";
            this.cbChuDe.Size = new System.Drawing.Size(274, 30);
            this.cbChuDe.TabIndex = 55;
            // 
            // cbTang
            // 
            this.cbTang.FormattingEnabled = true;
            this.cbTang.Location = new System.Drawing.Point(918, 120);
            this.cbTang.Name = "cbTang";
            this.cbTang.Size = new System.Drawing.Size(274, 30);
            this.cbTang.TabIndex = 55;
            // 
            // cbTheLoai
            // 
            this.cbTheLoai.FormattingEnabled = true;
            this.cbTheLoai.Location = new System.Drawing.Point(432, 183);
            this.cbTheLoai.Name = "cbTheLoai";
            this.cbTheLoai.Size = new System.Drawing.Size(299, 30);
            this.cbTheLoai.TabIndex = 55;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(766, 317);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(144, 22);
            this.label12.TabIndex = 9;
            this.label12.Text = "Người cho mượn";
            // 
            // txtNguoiChoMuon
            // 
            this.txtNguoiChoMuon.Location = new System.Drawing.Point(918, 309);
            this.txtNguoiChoMuon.Margin = new System.Windows.Forms.Padding(4);
            this.txtNguoiChoMuon.Name = "txtNguoiChoMuon";
            this.txtNguoiChoMuon.Size = new System.Drawing.Size(274, 30);
            this.txtNguoiChoMuon.TabIndex = 24;
            // 
            // nudMua
            // 
            this.nudMua.Location = new System.Drawing.Point(918, 65);
            this.nudMua.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudMua.Name = "nudMua";
            this.nudMua.Size = new System.Drawing.Size(274, 30);
            this.nudMua.TabIndex = 56;
            // 
            // dtpNgayTra
            // 
            this.dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayTra.Location = new System.Drawing.Point(918, 368);
            this.dtpNgayTra.Name = "dtpNgayTra";
            this.dtpNgayTra.Size = new System.Drawing.Size(274, 30);
            this.dtpNgayTra.TabIndex = 57;
            // 
            // lblNgayTra
            // 
            this.lblNgayTra.AutoSize = true;
            this.lblNgayTra.Location = new System.Drawing.Point(766, 376);
            this.lblNgayTra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.Size = new System.Drawing.Size(77, 22);
            this.lblNgayTra.TabIndex = 9;
            this.lblNgayTra.Text = "Ngày trả";
            // 
            // dtpNamXB
            // 
            this.dtpNamXB.CustomFormat = "dd/MM/yyyy";
            this.dtpNamXB.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNamXB.Location = new System.Drawing.Point(432, 244);
            this.dtpNamXB.Name = "dtpNamXB";
            this.dtpNamXB.Size = new System.Drawing.Size(299, 30);
            this.dtpNamXB.TabIndex = 57;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(501, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(257, 32);
            this.label4.TabIndex = 58;
            this.label4.Text = "THÔNG TIN SÁCH";
            // 
            // lblTrangThaiTra
            // 
            this.lblTrangThaiTra.AutoSize = true;
            this.lblTrangThaiTra.Location = new System.Drawing.Point(312, 376);
            this.lblTrangThaiTra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiTra.Name = "lblTrangThaiTra";
            this.lblTrangThaiTra.Size = new System.Drawing.Size(89, 22);
            this.lblTrangThaiTra.TabIndex = 5;
            this.lblTrangThaiTra.Text = "Trạng thái";
            this.lblTrangThaiTra.Visible = false;
            // 
            // cbTrangThaiTra
            // 
            this.cbTrangThaiTra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrangThaiTra.FormattingEnabled = true;
            this.cbTrangThaiTra.Items.AddRange(new object[] {
            "Chưa trả",
            "Đã trả"});
            this.cbTrangThaiTra.Location = new System.Drawing.Point(432, 368);
            this.cbTrangThaiTra.Name = "cbTrangThaiTra";
            this.cbTrangThaiTra.Size = new System.Drawing.Size(299, 30);
            this.cbTrangThaiTra.TabIndex = 55;
            this.cbTrangThaiTra.Visible = false;
            this.cbTrangThaiTra.SelectedIndexChanged += new System.EventHandler(this.cbNguonGoc_SelectedIndexChanged);
            // 
            // formCapNhatSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1242, 487);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpNamXB);
            this.Controls.Add(this.dtpNgayTra);
            this.Controls.Add(this.nudMua);
            this.Controls.Add(this.cbTheLoai);
            this.Controls.Add(this.cbTang);
            this.Controls.Add(this.cbChuDe);
            this.Controls.Add(this.cbTrangThaiTra);
            this.Controls.Add(this.cbNguonGoc);
            this.Controls.Add(this.btnChonHinh);
            this.Controls.Add(this.txtHinh);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtNguoiChoMuon);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.txtTacGia);
            this.Controls.Add(this.txtTenSach);
            this.Controls.Add(this.lblNgayTra);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblTrangThaiTra);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Honeydew;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "formCapNhatSach";
            this.Text = "Thêm và sửa sách                                                                 " +
    "                                                                              ";
            this.Load += new System.EventHandler(this.formThemSach_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbHinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.TextBox txtTacGia;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pbHinh;
        private System.Windows.Forms.TextBox txtHinh;
        private System.Windows.Forms.Button btnChonHinh;
        private System.Windows.Forms.OpenFileDialog ofdHinh;
        public System.Windows.Forms.Button btnOK;
        public System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cbNguonGoc;
        private System.Windows.Forms.ComboBox cbChuDe;
        private System.Windows.Forms.ToolTip TipGoiY;
        private System.Windows.Forms.ComboBox cbTang;
        private System.Windows.Forms.ComboBox cbTheLoai;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtNguoiChoMuon;
        private System.Windows.Forms.NumericUpDown nudMua;
        private System.Windows.Forms.DateTimePicker dtpNgayTra;
        private System.Windows.Forms.Label lblNgayTra;
        private System.Windows.Forms.DateTimePicker dtpNamXB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTrangThaiTra;
        private System.Windows.Forms.ComboBox cbTrangThaiTra;
    }
}