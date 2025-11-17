namespace BaiTapNhom
{
    partial class frmSach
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSach));
            this.ctmsSach = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiThemSach = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiXoaSach = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSuaSach = new System.Windows.Forms.ToolStripMenuItem();
            this.resetDanhSáchSáchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTimID = new System.Windows.Forms.TextBox();
            this.trvLoc = new System.Windows.Forms.TreeView();
            this.ctmsLoc = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.themToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiThemTang = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiThemTheLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiThemChuDe = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiXoaLoc = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSuaLoc = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.statusSach = new System.Windows.Forms.StatusStrip();
            this.tsmiSoLuong = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslSoLuong = new System.Windows.Forms.ToolStripStatusLabel();
            this.lvDSSach = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TenSach = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TheLoai = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NamXB = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TacGia = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NguonGoc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tang = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TrangThai = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ChuDe = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Hinh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TipGoiY = new System.Windows.Forms.ToolTip(this.components);
            this.img = new System.Windows.Forms.ImageList(this.components);
            this.ctmsSach.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.ctmsLoc.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctmsSach
            // 
            this.ctmsSach.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctmsSach.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiThemSach,
            this.tsmiXoaSach,
            this.tsmiSuaSach,
            this.resetDanhSáchSáchToolStripMenuItem});
            this.ctmsSach.Name = "contextMenuSach";
            this.ctmsSach.Size = new System.Drawing.Size(226, 136);
            // 
            // tsmiThemSach
            // 
            this.tsmiThemSach.Image = global::BaiTapNhom.Properties.Resources.plus;
            this.tsmiThemSach.Name = "tsmiThemSach";
            this.tsmiThemSach.Size = new System.Drawing.Size(225, 26);
            this.tsmiThemSach.Text = "Thêm ";
            this.tsmiThemSach.Click += new System.EventHandler(this.tsmiThemSach_Click_1);
            // 
            // tsmiXoaSach
            // 
            this.tsmiXoaSach.Image = global::BaiTapNhom.Properties.Resources.remove;
            this.tsmiXoaSach.Name = "tsmiXoaSach";
            this.tsmiXoaSach.Size = new System.Drawing.Size(225, 26);
            this.tsmiXoaSach.Text = "Xóa";
            this.tsmiXoaSach.Click += new System.EventHandler(this.tsmiXoaSach_Click_1);
            // 
            // tsmiSuaSach
            // 
            this.tsmiSuaSach.Image = global::BaiTapNhom.Properties.Resources.notebook;
            this.tsmiSuaSach.Name = "tsmiSuaSach";
            this.tsmiSuaSach.Size = new System.Drawing.Size(225, 26);
            this.tsmiSuaSach.Text = "Sửa";
            this.tsmiSuaSach.Click += new System.EventHandler(this.tsmiSuaSach_Click_1);
            // 
            // resetDanhSáchSáchToolStripMenuItem
            // 
            this.resetDanhSáchSáchToolStripMenuItem.Image = global::BaiTapNhom.Properties.Resources.reset__1_;
            this.resetDanhSáchSáchToolStripMenuItem.Name = "resetDanhSáchSáchToolStripMenuItem";
            this.resetDanhSáchSáchToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.resetDanhSáchSáchToolStripMenuItem.Text = "Reset  danh sách sách";
            this.resetDanhSáchSáchToolStripMenuItem.Click += new System.EventHandler(this.resetDanhSáchSáchToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnTim);
            this.groupBox1.Controls.Add(this.txtTimID);
            this.groupBox1.ForeColor = System.Drawing.Color.Honeydew;
            this.groupBox1.Location = new System.Drawing.Point(369, 49);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(658, 87);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm";
            // 
            // btnTim
            // 
            this.btnTim.ForeColor = System.Drawing.Color.Black;
            this.btnTim.Location = new System.Drawing.Point(489, 29);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(103, 32);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTimID_Click);
            // 
            // txtTimID
            // 
            this.txtTimID.Location = new System.Drawing.Point(21, 31);
            this.txtTimID.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimID.Name = "txtTimID";
            this.txtTimID.Size = new System.Drawing.Size(397, 30);
            this.txtTimID.TabIndex = 1;
            this.TipGoiY.SetToolTip(this.txtTimID, "Nhập tên sách, tác giả hoặc năm xuất bản");
            this.txtTimID.MouseHover += new System.EventHandler(this.txtTimID_MouseHover);
            // 
            // trvLoc
            // 
            this.trvLoc.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.trvLoc.ContextMenuStrip = this.ctmsLoc;
            this.trvLoc.ForeColor = System.Drawing.Color.Black;
            this.trvLoc.HideSelection = false;
            this.trvLoc.Location = new System.Drawing.Point(29, 49);
            this.trvLoc.Margin = new System.Windows.Forms.Padding(4);
            this.trvLoc.Name = "trvLoc";
            this.trvLoc.ShowNodeToolTips = true;
            this.trvLoc.Size = new System.Drawing.Size(294, 622);
            this.trvLoc.TabIndex = 3;
            this.trvLoc.NodeMouseHover += new System.Windows.Forms.TreeNodeMouseHoverEventHandler(this.trvLoc_NodeMouseHover);
            this.trvLoc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvLoc_AfterSelect);
            // 
            // ctmsLoc
            // 
            this.ctmsLoc.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctmsLoc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.themToolStripMenuItem,
            this.tsmiXoaLoc,
            this.tsmiSuaLoc});
            this.ctmsLoc.Name = "ctmsLoc";
            this.ctmsLoc.Size = new System.Drawing.Size(116, 76);
            // 
            // themToolStripMenuItem
            // 
            this.themToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiThemTang,
            this.tsmiThemTheLoai,
            this.tsmiThemChuDe});
            this.themToolStripMenuItem.Name = "themToolStripMenuItem";
            this.themToolStripMenuItem.Size = new System.Drawing.Size(115, 24);
            this.themToolStripMenuItem.Text = "Thêm";
            // 
            // tsmiThemTang
            // 
            this.tsmiThemTang.Name = "tsmiThemTang";
            this.tsmiThemTang.Size = new System.Drawing.Size(145, 26);
            this.tsmiThemTang.Text = "Tầng";
            this.tsmiThemTang.Click += new System.EventHandler(this.tsmiThemTang_Click);
            // 
            // tsmiThemTheLoai
            // 
            this.tsmiThemTheLoai.Name = "tsmiThemTheLoai";
            this.tsmiThemTheLoai.Size = new System.Drawing.Size(145, 26);
            this.tsmiThemTheLoai.Text = "Thể loại";
            this.tsmiThemTheLoai.Click += new System.EventHandler(this.tsmiThemTheLoai_Click);
            // 
            // tsmiThemChuDe
            // 
            this.tsmiThemChuDe.Name = "tsmiThemChuDe";
            this.tsmiThemChuDe.Size = new System.Drawing.Size(145, 26);
            this.tsmiThemChuDe.Text = "Chủ đề";
            this.tsmiThemChuDe.Click += new System.EventHandler(this.tsmiThemChuDe_Click);
            // 
            // tsmiXoaLoc
            // 
            this.tsmiXoaLoc.Name = "tsmiXoaLoc";
            this.tsmiXoaLoc.Size = new System.Drawing.Size(115, 24);
            this.tsmiXoaLoc.Text = "Xóa";
            this.tsmiXoaLoc.Click += new System.EventHandler(this.tsmiXoaLoc_Click);
            // 
            // tsmiSuaLoc
            // 
            this.tsmiSuaLoc.Name = "tsmiSuaLoc";
            this.tsmiSuaLoc.Size = new System.Drawing.Size(115, 24);
            this.tsmiSuaLoc.Text = "Sửa";
            this.tsmiSuaLoc.Click += new System.EventHandler(this.tsmiSuaLoc_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.statusSach);
            this.groupBox2.Controls.Add(this.lvDSSach);
            this.groupBox2.ForeColor = System.Drawing.Color.Honeydew;
            this.groupBox2.Location = new System.Drawing.Point(366, 155);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(661, 516);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách sách";
            // 
            // statusSach
            // 
            this.statusSach.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusSach.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusSach.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSoLuong,
            this.tsslSoLuong});
            this.statusSach.Location = new System.Drawing.Point(3, 485);
            this.statusSach.Name = "statusSach";
            this.statusSach.Size = new System.Drawing.Size(655, 28);
            this.statusSach.TabIndex = 7;
            this.statusSach.Text = "statusStrip1";
            // 
            // tsmiSoLuong
            // 
            this.tsmiSoLuong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiSoLuong.Name = "tsmiSoLuong";
            this.tsmiSoLuong.Size = new System.Drawing.Size(128, 22);
            this.tsmiSoLuong.Text = "Số lượng sách:";
            // 
            // tsslSoLuong
            // 
            this.tsslSoLuong.Name = "tsslSoLuong";
            this.tsslSoLuong.Size = new System.Drawing.Size(20, 22);
            this.tsslSoLuong.Text = "0";
            // 
            // lvDSSach
            // 
            this.lvDSSach.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.TenSach,
            this.TheLoai,
            this.NamXB,
            this.TacGia,
            this.NguonGoc,
            this.Tang,
            this.TrangThai,
            this.ChuDe,
            this.Hinh,
            this.columnHeader1});
            this.lvDSSach.ContextMenuStrip = this.ctmsSach;
            this.lvDSSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvDSSach.FullRowSelect = true;
            this.lvDSSach.GridLines = true;
            this.lvDSSach.HideSelection = false;
            this.lvDSSach.Location = new System.Drawing.Point(3, 26);
            this.lvDSSach.Margin = new System.Windows.Forms.Padding(4);
            this.lvDSSach.Name = "lvDSSach";
            this.lvDSSach.Size = new System.Drawing.Size(655, 487);
            this.lvDSSach.TabIndex = 6;
            this.lvDSSach.UseCompatibleStateImageBehavior = false;
            this.lvDSSach.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 45;
            // 
            // TenSach
            // 
            this.TenSach.Text = "Tên sách";
            this.TenSach.Width = 84;
            // 
            // TheLoai
            // 
            this.TheLoai.Text = "Thể loại";
            this.TheLoai.Width = 80;
            // 
            // NamXB
            // 
            this.NamXB.Text = "Năm xuất bản";
            this.NamXB.Width = 93;
            // 
            // TacGia
            // 
            this.TacGia.Text = "Tác giả";
            this.TacGia.Width = 87;
            // 
            // NguonGoc
            // 
            this.NguonGoc.Text = "Nguồn gốc";
            this.NguonGoc.Width = 82;
            // 
            // Tang
            // 
            this.Tang.Text = "Tầng";
            this.Tang.Width = 36;
            // 
            // TrangThai
            // 
            this.TrangThai.Text = "Trạng thái";
            this.TrangThai.Width = 90;
            // 
            // ChuDe
            // 
            this.ChuDe.Text = "Chủ đề";
            this.ChuDe.Width = 118;
            // 
            // Hinh
            // 
            this.Hinh.Text = "Hinh";
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Ngày trả sách";
            // 
            // img
            // 
            this.img.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("img.ImageStream")));
            this.img.TransparentColor = System.Drawing.Color.Transparent;
            this.img.Images.SetKeyName(0, "application.png");
            this.img.Images.SetKeyName(1, "bubble-chat.png");
            this.img.Images.SetKeyName(2, "house.png");
            // 
            // frmSach
            // 
            this.AcceptButton = this.btnTim;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1058, 727);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.trvLoc);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Aquamarine;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSach";
            this.Text = "Sách";
            this.Load += new System.EventHandler(this.formSach_Load);
            this.ctmsSach.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ctmsLoc.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusSach.ResumeLayout(false);
            this.statusSach.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip ctmsSach;
        private System.Windows.Forms.ToolStripMenuItem tsmiThemSach;
        private System.Windows.Forms.ToolStripMenuItem tsmiXoaSach;
        private System.Windows.Forms.ToolStripMenuItem tsmiSuaSach;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtTimID;
        private System.Windows.Forms.TreeView trvLoc;
        private System.Windows.Forms.ToolStripMenuItem resetDanhSáchSáchToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip ctmsLoc;
        private System.Windows.Forms.ToolStripMenuItem themToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiXoaLoc;
        private System.Windows.Forms.ToolStripMenuItem tsmiThemTang;
        private System.Windows.Forms.ToolStripMenuItem tsmiThemTheLoai;
        private System.Windows.Forms.ToolStripMenuItem tsmiThemChuDe;
        private System.Windows.Forms.ToolStripMenuItem tsmiSuaLoc;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.StatusStrip statusSach;
        private System.Windows.Forms.ToolStripStatusLabel tsmiSoLuong;
        private System.Windows.Forms.ListView lvDSSach;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader TenSach;
        private System.Windows.Forms.ColumnHeader TheLoai;
        private System.Windows.Forms.ColumnHeader NamXB;
        private System.Windows.Forms.ColumnHeader TacGia;
        private System.Windows.Forms.ColumnHeader NguonGoc;
        private System.Windows.Forms.ColumnHeader Tang;
        private System.Windows.Forms.ColumnHeader TrangThai;
        private System.Windows.Forms.ColumnHeader ChuDe;
        private System.Windows.Forms.ColumnHeader Hinh;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ToolStripStatusLabel tsslSoLuong;
        private System.Windows.Forms.ToolTip TipGoiY;
        private System.Windows.Forms.ImageList img;
    }
}