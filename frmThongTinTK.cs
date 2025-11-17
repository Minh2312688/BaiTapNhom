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
    public partial class frmThongTinTK : Form
    {

        public TaiKhoan tk=new TaiKhoan();
        public frmThongTinTK()
        {
            InitializeComponent();
        }
        public void HienThiThongTinLenConTrol()
        {
            this.txtMaTK.Text = tk.MaTaiKhoan.ToString();
            this.txtHoTen.Text=tk.HoTen;
            this.msktSDT.Text=tk.SDT;
            this.txtTenDN.Text = tk.TenDangNhap;
            this.txtMatKhau.Text=tk.MatKhau;
            if (tk.QuyenHan == "Admin")
            {
                this.cbQuyenHan.Text = this.cbQuyenHan.Items[0].ToString();
            }
            else
            {
                this.cbQuyenHan.Text = this.cbQuyenHan.Items[1].ToString();
            }

        }
        public void Reset()
        {
            this.txtMaTK.Text = "";
            this.txtHoTen.Text = "";
            this.msktSDT.ResetText(); ;
            this.txtTenDN.Text = "";
            this.txtMatKhau.Text = "";
            this.cbQuyenHan.Text = "";

        }
        public void GetTaiKhoan()
        {
            
            tk.HoTen=this.txtHoTen.Text;
            tk.SDT= this.msktSDT.Text ;
            tk.TenDangNhap = this.txtTenDN.Text ;
            tk.MatKhau=this.txtMatKhau.Text ;
            tk.QuyenHan=this.cbQuyenHan.Text ;
            tk.KichHoat=true;
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Reset();
        }
       public  DialogResult kq=DialogResult.Cancel;
        private void btnLuu_Click(object sender, EventArgs e)
        {
            kq = DialogResult.OK;
            GetTaiKhoan();
            this.Close();
        }

       

        private void chbHienMK_CheckStateChanged(object sender, EventArgs e)
        {
            if (chbHienMK.Checked)
            {
                this.txtMatKhau.UseSystemPasswordChar = false;
            }
            else
            {
                this.txtMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void frmThongTinTK_Load(object sender, EventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
