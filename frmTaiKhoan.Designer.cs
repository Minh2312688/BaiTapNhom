namespace BaiTapNhom
{
    partial class frmTaiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTaiKhoan));
            this.txtTim = new System.Windows.Forms.TextBox();
            this.gbTaiKhoan = new System.Windows.Forms.GroupBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslblSoLuong = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslSoLuong = new System.Windows.Forms.ToolStripStatusLabel();
            this.lvTaiKhoan = new System.Windows.Forms.ListView();
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ctmsTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiThem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSua = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiXoa = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiResetMK = new System.Windows.Forms.ToolStripMenuItem();
            this.thayDổiQuyềnHạnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiUser = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiKichHoat = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTim = new System.Windows.Forms.Button();
            this.ttGoiY = new System.Windows.Forms.ToolTip(this.components);
            this.gbTaiKhoan.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.ctmsTaiKhoan.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(15, 33);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(381, 30);
            this.txtTim.TabIndex = 1;
            this.ttGoiY.SetToolTip(this.txtTim, "Nhập họ tên, số điện thoại hoặc tên đăng nhập");
            // 
            // gbTaiKhoan
            // 
            this.gbTaiKhoan.BackColor = System.Drawing.Color.Transparent;
            this.gbTaiKhoan.Controls.Add(this.statusStrip1);
            this.gbTaiKhoan.Controls.Add(this.lvTaiKhoan);
            this.gbTaiKhoan.Location = new System.Drawing.Point(12, 97);
            this.gbTaiKhoan.Name = "gbTaiKhoan";
            this.gbTaiKhoan.Size = new System.Drawing.Size(990, 371);
            this.gbTaiKhoan.TabIndex = 2;
            this.gbTaiKhoan.TabStop = false;
            this.gbTaiKhoan.Text = "Danh sách tài khoản";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslblSoLuong,
            this.tsslSoLuong});
            this.statusStrip1.Location = new System.Drawing.Point(3, 340);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(984, 28);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsslblSoLuong
            // 
            this.tsslblSoLuong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsslblSoLuong.Name = "tsslblSoLuong";
            this.tsslblSoLuong.Size = new System.Drawing.Size(164, 22);
            this.tsslblSoLuong.Text = "Số lượng tài khoản:";
            // 
            // tsslSoLuong
            // 
            this.tsslSoLuong.Name = "tsslSoLuong";
            this.tsslSoLuong.Size = new System.Drawing.Size(20, 22);
            this.tsslSoLuong.Text = "0";
            // 
            // lvTaiKhoan
            // 
            this.lvTaiKhoan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.lvTaiKhoan.ContextMenuStrip = this.ctmsTaiKhoan;
            this.lvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvTaiKhoan.FullRowSelect = true;
            this.lvTaiKhoan.GridLines = true;
            this.lvTaiKhoan.HideSelection = false;
            this.lvTaiKhoan.Location = new System.Drawing.Point(3, 26);
            this.lvTaiKhoan.Name = "lvTaiKhoan";
            this.lvTaiKhoan.Size = new System.Drawing.Size(984, 342);
            this.lvTaiKhoan.TabIndex = 1;
            this.lvTaiKhoan.UseCompatibleStateImageBehavior = false;
            this.lvTaiKhoan.View = System.Windows.Forms.View.Details;
            this.lvTaiKhoan.DoubleClick += new System.EventHandler(this.lvTaiKhoan_DoubleClick);
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Mã tài khoản";
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Họ tên";
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Số điện thoại";
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Quyền hạn";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Tên đăng nhập";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Mật khẩu";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Lần đăng nhập gần đây";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Kích hoạt";
            // 
            // ctmsTaiKhoan
            // 
            this.ctmsTaiKhoan.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctmsTaiKhoan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiThem,
            this.tsmiSua,
            this.tsmiXoa,
            this.tsmiResetMK,
            this.thayDổiQuyềnHạnToolStripMenuItem,
            this.tsmiKichHoat});
            this.ctmsTaiKhoan.Name = "ctmsTaiKhoan";
            this.ctmsTaiKhoan.Size = new System.Drawing.Size(212, 160);
            // 
            // tsmiThem
            // 
            this.tsmiThem.Image = global::BaiTapNhom.Properties.Resources.plus;
            this.tsmiThem.Name = "tsmiThem";
            this.tsmiThem.Size = new System.Drawing.Size(211, 26);
            this.tsmiThem.Text = "Thêm";
            this.tsmiThem.Click += new System.EventHandler(this.tsmiThem_Click);
            // 
            // tsmiSua
            // 
            this.tsmiSua.Image = global::BaiTapNhom.Properties.Resources.notebook;
            this.tsmiSua.Name = "tsmiSua";
            this.tsmiSua.Size = new System.Drawing.Size(211, 26);
            this.tsmiSua.Text = "Sửa";
            this.tsmiSua.Click += new System.EventHandler(this.tsmiSua_Click);
            // 
            // tsmiXoa
            // 
            this.tsmiXoa.Image = global::BaiTapNhom.Properties.Resources.remove;
            this.tsmiXoa.Name = "tsmiXoa";
            this.tsmiXoa.Size = new System.Drawing.Size(211, 26);
            this.tsmiXoa.Text = "Xóa";
            this.tsmiXoa.Click += new System.EventHandler(this.tsmiXoa_Click);
            // 
            // tsmiResetMK
            // 
            this.tsmiResetMK.Image = global::BaiTapNhom.Properties.Resources.reset_password__1_;
            this.tsmiResetMK.Name = "tsmiResetMK";
            this.tsmiResetMK.Size = new System.Drawing.Size(211, 26);
            this.tsmiResetMK.Text = "Reset mật khẩu";
            this.tsmiResetMK.Click += new System.EventHandler(this.tsmiResetMK_Click);
            // 
            // thayDổiQuyềnHạnToolStripMenuItem
            // 
            this.thayDổiQuyềnHạnToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAdmin,
            this.tsmiUser});
            this.thayDổiQuyềnHạnToolStripMenuItem.Image = global::BaiTapNhom.Properties.Resources.change;
            this.thayDổiQuyềnHạnToolStripMenuItem.Name = "thayDổiQuyềnHạnToolStripMenuItem";
            this.thayDổiQuyềnHạnToolStripMenuItem.Size = new System.Drawing.Size(211, 26);
            this.thayDổiQuyềnHạnToolStripMenuItem.Text = "Thay đổi quyền hạn";
            // 
            // tsmiAdmin
            // 
            this.tsmiAdmin.Image = global::BaiTapNhom.Properties.Resources.software_engineer;
            this.tsmiAdmin.Name = "tsmiAdmin";
            this.tsmiAdmin.Size = new System.Drawing.Size(136, 26);
            this.tsmiAdmin.Text = "Admin";
            this.tsmiAdmin.Click += new System.EventHandler(this.tsmiAdmin_Click);
            // 
            // tsmiUser
            // 
            this.tsmiUser.Image = global::BaiTapNhom.Properties.Resources.user;
            this.tsmiUser.Name = "tsmiUser";
            this.tsmiUser.Size = new System.Drawing.Size(136, 26);
            this.tsmiUser.Text = "User";
            this.tsmiUser.Click += new System.EventHandler(this.tsmiUser_Click);
            // 
            // tsmiKichHoat
            // 
            this.tsmiKichHoat.Image = global::BaiTapNhom.Properties.Resources._switch;
            this.tsmiKichHoat.Name = "tsmiKichHoat";
            this.tsmiKichHoat.Size = new System.Drawing.Size(211, 26);
            this.tsmiKichHoat.Text = "Kích hoạt tài khoản";
            this.tsmiKichHoat.Click += new System.EventHandler(this.tsmiKichHoat_Click);
            // 
            // btnTim
            // 
            this.btnTim.AutoSize = true;
            this.btnTim.Location = new System.Drawing.Point(443, 33);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(75, 32);
            this.btnTim.TabIndex = 3;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // ttGoiY
            // 
            this.ttGoiY.ShowAlways = true;
            this.ttGoiY.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // frmTaiKhoan
            // 
            this.AcceptButton = this.btnTim;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1015, 485);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.gbTaiKhoan);
            this.Controls.Add(this.txtTim);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTaiKhoan";
            this.Text = "Quản lý tài khoản";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTaiKhoan_FormClosed);
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);
            this.gbTaiKhoan.ResumeLayout(false);
            this.gbTaiKhoan.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ctmsTaiKhoan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.GroupBox gbTaiKhoan;
        private System.Windows.Forms.ListView lvTaiKhoan;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.ToolTip ttGoiY;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblSoLuong;
        private System.Windows.Forms.ToolStripStatusLabel tsslSoLuong;
        private System.Windows.Forms.ContextMenuStrip ctmsTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem tsmiThem;
        private System.Windows.Forms.ToolStripMenuItem tsmiSua;
        private System.Windows.Forms.ToolStripMenuItem tsmiXoa;
        private System.Windows.Forms.ToolStripMenuItem tsmiResetMK;
        private System.Windows.Forms.ToolStripMenuItem thayDổiQuyềnHạnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiAdmin;
        private System.Windows.Forms.ToolStripMenuItem tsmiUser;
        private System.Windows.Forms.ToolStripMenuItem tsmiKichHoat;
        private System.Windows.Forms.ColumnHeader columnHeader5;
    }
}