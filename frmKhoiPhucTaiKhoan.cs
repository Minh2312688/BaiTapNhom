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
    public partial class frmKhoiPhucTaiKhoan : Form
    {
        public QuanLyTaiKhoan qltk = new QuanLyTaiKhoan();
        public frmKhoiPhucTaiKhoan()
        {
            InitializeComponent();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtHoTen.Text = "";
            txtMKMoi.Text = "";
            txtNhapLai.Text = "";
            txtTenDN.Text = "";
            txtSDT.Text = "";
            chkHienMK.Checked = false;
        }

        private void chkHienMK_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMK.Checked)
            {
                this.txtMKMoi.UseSystemPasswordChar = false;
                this.txtNhapLai.UseSystemPasswordChar = false;
            }
            else
            {
                this.txtMKMoi.UseSystemPasswordChar = true;
                this.txtNhapLai.UseSystemPasswordChar = true;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string hoten = txtHoTen.Text.Trim();
            string tenDN = txtTenDN.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            TaiKhoan tk = qltk.TimTKDeKhoiPhuc(hoten, tenDN, sdt);
            if (tk != null)
            {
                string mkMoi = txtMKMoi.Text;
                string nhapLai = txtNhapLai.Text;
                if (nhapLai == mkMoi)
                {
                    tk.MatKhau = mkMoi;
                    MessageBox.Show("Khôi phục mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else

                    MessageBox.Show("Mật khẩu mới và mật khẩu nhập lại không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
           
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    } 
}
