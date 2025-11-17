using System;

namespace BaiTapNhom
{
	partial class formThongTinHoaDon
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
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("");
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpNgayT = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLoc = new System.Windows.Forms.Button();
            this.dtpNgayM = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.ctmsHoaDon = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xoaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiXemChiTietSachMuon = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.theoTênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSapTangTen = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSapGiamTen = new System.Windows.Forms.ToolStripMenuItem();
            this.resetDanhSáchHóaĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lvMuonSach = new System.Windows.Forms.ListView();
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader27 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader28 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader34 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ttGoiY = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.ctmsHoaDon.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtTim);
            this.groupBox1.Location = new System.Drawing.Point(19, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Size = new System.Drawing.Size(628, 116);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(12, 52);
            this.txtTim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(473, 30);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            this.txtTim.MouseHover += new System.EventHandler(this.txtTim_MouseHover);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpNgayT);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btnLoc);
            this.groupBox2.Controls.Add(this.dtpNgayM);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(28, 157);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Size = new System.Drawing.Size(619, 148);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lọc";
            // 
            // dtpNgayT
            // 
            this.dtpNgayT.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayT.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayT.Location = new System.Drawing.Point(258, 69);
            this.dtpNgayT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpNgayT.Name = "dtpNgayT";
            this.dtpNgayT.Size = new System.Drawing.Size(165, 30);
            this.dtpNgayT.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(254, 34);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Ngày trả";
            // 
            // btnLoc
            // 
            this.btnLoc.Location = new System.Drawing.Point(499, 96);
            this.btnLoc.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(92, 37);
            this.btnLoc.TabIndex = 6;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = true;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // dtpNgayM
            // 
            this.dtpNgayM.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayM.Location = new System.Drawing.Point(28, 69);
            this.dtpNgayM.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpNgayM.Name = "dtpNgayM";
            this.dtpNgayM.Size = new System.Drawing.Size(148, 30);
            this.dtpNgayM.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày mượn ";
            // 
            // ctmsHoaDon
            // 
            this.ctmsHoaDon.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.ctmsHoaDon.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xoaToolStripMenuItem,
            this.tsmiXemChiTietSachMuon,
            this.toolStripMenuItem2,
            this.resetDanhSáchHóaĐơnToolStripMenuItem});
            this.ctmsHoaDon.Name = "contextMenuStrip1";
            this.ctmsHoaDon.Size = new System.Drawing.Size(244, 100);
            // 
            // xoaToolStripMenuItem
            // 
            this.xoaToolStripMenuItem.Name = "xoaToolStripMenuItem";
            this.xoaToolStripMenuItem.Size = new System.Drawing.Size(243, 24);
            this.xoaToolStripMenuItem.Text = "Xóa";
            this.xoaToolStripMenuItem.Click += new System.EventHandler(this.xoaToolStripMenuItem_Click);
            // 
            // tsmiXemChiTietSachMuon
            // 
            this.tsmiXemChiTietSachMuon.Name = "tsmiXemChiTietSachMuon";
            this.tsmiXemChiTietSachMuon.Size = new System.Drawing.Size(243, 24);
            this.tsmiXemChiTietSachMuon.Text = "Xem chi tiết sách mượn";
            this.tsmiXemChiTietSachMuon.Click += new System.EventHandler(this.tsmiXemChiTietSachMuon_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.theoTênToolStripMenuItem});
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(243, 24);
            this.toolStripMenuItem2.Text = "Sắp xếp";
            // 
            // theoTênToolStripMenuItem
            // 
            this.theoTênToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSapTangTen,
            this.tsmiSapGiamTen});
            this.theoTênToolStripMenuItem.Name = "theoTênToolStripMenuItem";
            this.theoTênToolStripMenuItem.Size = new System.Drawing.Size(150, 26);
            this.theoTênToolStripMenuItem.Text = "Theo tên";
            // 
            // tsmiSapTangTen
            // 
            this.tsmiSapTangTen.Name = "tsmiSapTangTen";
            this.tsmiSapTangTen.Size = new System.Drawing.Size(127, 26);
            this.tsmiSapTangTen.Text = "Tăng";
            this.tsmiSapTangTen.Click += new System.EventHandler(this.tsmiSapTangTen_Click);
            // 
            // tsmiSapGiamTen
            // 
            this.tsmiSapGiamTen.Name = "tsmiSapGiamTen";
            this.tsmiSapGiamTen.Size = new System.Drawing.Size(127, 26);
            this.tsmiSapGiamTen.Text = "Giảm";
            this.tsmiSapGiamTen.Click += new System.EventHandler(this.tsmiSapGiamTen_Click);
            // 
            // resetDanhSáchHóaĐơnToolStripMenuItem
            // 
            this.resetDanhSáchHóaĐơnToolStripMenuItem.Name = "resetDanhSáchHóaĐơnToolStripMenuItem";
            this.resetDanhSáchHóaĐơnToolStripMenuItem.Size = new System.Drawing.Size(243, 24);
            this.resetDanhSáchHóaĐơnToolStripMenuItem.Text = "Reset danh sách hóa đơn";
            this.resetDanhSáchHóaĐơnToolStripMenuItem.Click += new System.EventHandler(this.resetDanhSáchHóaĐơnToolStripMenuItem_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lvMuonSach);
            this.groupBox3.Location = new System.Drawing.Point(28, 331);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Size = new System.Drawing.Size(627, 359);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Danh sách mượn trả sách";
            // 
            // lvMuonSach
            // 
            this.lvMuonSach.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader14,
            this.columnHeader15,
            this.columnHeader27,
            this.columnHeader28,
            this.columnHeader34});
            this.lvMuonSach.ContextMenuStrip = this.ctmsHoaDon;
            this.lvMuonSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvMuonSach.FullRowSelect = true;
            this.lvMuonSach.GridLines = true;
            this.lvMuonSach.HideSelection = false;
            this.lvMuonSach.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem2});
            this.lvMuonSach.Location = new System.Drawing.Point(3, 27);
            this.lvMuonSach.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lvMuonSach.Name = "lvMuonSach";
            this.lvMuonSach.ShowItemToolTips = true;
            this.lvMuonSach.Size = new System.Drawing.Size(621, 328);
            this.lvMuonSach.TabIndex = 28;
            this.lvMuonSach.UseCompatibleStateImageBehavior = false;
            this.lvMuonSach.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "ID";
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Tên người mượn";
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Số điện thoại";
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Ngày mượn";
            // 
            // columnHeader27
            // 
            this.columnHeader27.Text = "Ngày trả";
            // 
            // columnHeader28
            // 
            this.columnHeader28.Text = "Ngày trả thực tế";
            // 
            // columnHeader34
            // 
            this.columnHeader34.Text = "Trạng thái";
            // 
            // ttGoiY
            // 
            this.ttGoiY.ShowAlways = true;
            // 
            // formThongTinHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 720);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "formThongTinHoaDon";
            this.Text = "Mượn/trả sách";
            this.Load += new System.EventHandler(this.formThongTinHoaDon_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ctmsHoaDon.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.TextBox txtTim;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.DateTimePicker dtpNgayM;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnLoc;
		private System.Windows.Forms.ContextMenuStrip ctmsHoaDon;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.DateTimePicker dtpNgayT;
        private System.Windows.Forms.ToolStripMenuItem xoaToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListView lvMuonSach;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader27;
        private System.Windows.Forms.ColumnHeader columnHeader28;
        private System.Windows.Forms.ColumnHeader columnHeader34;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem theoTênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiSapTangTen;
        private System.Windows.Forms.ToolStripMenuItem tsmiSapGiamTen;
        private System.Windows.Forms.ToolStripMenuItem resetDanhSáchHóaĐơnToolStripMenuItem;
        private System.Windows.Forms.ToolTip ttGoiY;
        private System.Windows.Forms.ToolStripMenuItem tsmiXemChiTietSachMuon;


        // ====================== DỮ LIỆU MẪU ======================

    }

}