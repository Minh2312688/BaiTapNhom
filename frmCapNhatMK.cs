using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
    public partial class frmCapNhatMK : Form
    {
        public TaiKhoan tk;
        public frmCapNhatMK()
        {
            InitializeComponent();
        }
       public DialogResult kq=DialogResult.Cancel;
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (tk.MatKhau==this.txtMKCu.Text)
            {
                if (this.txtMKMoi.Text==this.txtNhapLai.Text)
                {
                    kq = DialogResult.OK;
                    tk.MatKhau = this.txtNhapLai.Text;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Mời nhập lại mật khẩu mới");
                }
            }
            else
            {
                MessageBox.Show("Mật khẩu không đúng!!!");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.txtNhapLai.Text = "";
            this.txtMKMoi.Text = "";
            this.txtMKCu.Text = "";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chbHienMK_CheckStateChanged(object sender, EventArgs e)
        {
            if (chbHienMK.Checked)
            {
                this.txtMKCu.UseSystemPasswordChar = false;
                this.txtMKMoi.UseSystemPasswordChar = false;
                this.txtNhapLai.UseSystemPasswordChar = false;
            }
            else
            {
                this.txtMKCu.UseSystemPasswordChar = true;
                this.txtMKMoi.UseSystemPasswordChar = true;
                this.txtNhapLai.UseSystemPasswordChar = true;
            }
        }

       
    }
}
