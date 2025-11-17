using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
    public partial class formCapNhatSach : Form
    {
        public Sach sach=new Sach();
        public QuanLyPhanLoai tt=new QuanLyPhanLoai();
        public formCapNhatSach()
        {
            InitializeComponent();
        }

        private void formThemSach_Load(object sender, EventArgs e)
        {
            cbTang.DataSource=tt.TangList;
            cbTang.DisplayMember = "SoTang";
            
            cbTheLoai.DataSource = tt.TheLoai;
            cbTheLoai.DisplayMember = "TenTL";
            cbTheLoai.ValueMember = "MaTL";
            cbChuDe.DataSource = tt.chuDeList;
            cbChuDe.DisplayMember = "Ten";
            cbChuDe.ValueMember = "MaCD";
        }
        bool KiemTraThongTinNhap()
        {
            if (string.IsNullOrEmpty(cbNguonGoc.Text))
            {
                MessageBox.Show("Nguồn gốc sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(txtTenSach.Text))
            {
                MessageBox.Show("Tên sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            if (string.IsNullOrEmpty(nudMua.Text))
            {
                MessageBox.Show("Giá mua không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            if (string.IsNullOrEmpty(txtTacGia.Text))
            {
                MessageBox.Show("Tên tác giả không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            if (cbNguonGoc.SelectedIndex == 1)
            {
                if (string.IsNullOrEmpty(txtNguoiChoMuon.Text))
                {
                    MessageBox.Show("Tên người cho mượn sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;

                }

            }
            return true;
        }
        public void GetSach()
        {
            sach.ID = int.TryParse(txtID.Text,out int id )?id:0;
            sach.TenSach=txtTenSach.Text;
            sach.TacGia=txtTacGia.Text;
            sach.Tang = int.Parse(cbTang.Text);
            if (cbNguonGoc.SelectedIndex==0)
            {
                sach.NguonGoc = "Sỡ hữu cá nhân";
            }
            else
            {
                sach.NguonGoc=txtNguoiChoMuon.Text;
                sach.NgayTraSach = dtpNgayTra.Value;
                sach.TrangThai=cbTrangThaiTra.SelectedIndex;
            }
            sach.Hinh=txtHinh.Text;
            sach.NamXB=dtpNamXB.Value;
            sach.MaCD = int.Parse(cbChuDe.SelectedValue.ToString());
            sach.MaTL=int.Parse(cbTheLoai.SelectedValue.ToString());
            sach.GiaMua=int.Parse(nudMua.Value.ToString());

        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            // Có thể thêm check rỗng trước khi cho phép OK
            if (KiemTraThongTinNhap())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
           
        }

        public void HienThiLenControl ()
        {
            txtID.Text=sach.ID.ToString();
            txtTenSach.Text=sach.TenSach;
            cbTheLoai.SelectedValue=sach.MaTL;
            dtpNamXB.Value=sach.NamXB;
            txtTacGia.Text=sach.TacGia;
            if (sach.NguonGoc=="Sỡ hữu cá nhân")
            {
                cbNguonGoc.SelectedIndex = 0;
            }
            else
            {
                cbNguonGoc.SelectedIndex = 1;
                label12.Visible = true;
                txtNguoiChoMuon.Visible = true;
                lblTrangThaiTra.Visible= true;
                txtNguoiChoMuon.Text = sach.NguonGoc;
                cbTrangThaiTra.Visible = true;

            }
            cbChuDe.SelectedValue = sach.MaCD;
            cbTang.Text = sach.Tang.ToString();
            txtHinh.Text = sach.Hinh;
            nudMua.Value=sach.GiaMua;
            


        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Xóa tất cả thông tin trong các TextBox
            txtID.Clear();
            txtTenSach.Clear();
            cbTheLoai.SelectedIndex = 0;
            dtpNamXB.Value=DateTime.Now;
            txtTacGia.Clear();
            cbNguonGoc.SelectedIndex=0;
            dtpNgayTra.Value=DateTime.Now;
            cbTang.SelectedIndex = 0;
            cbChuDe.SelectedIndex = 0;
            nudMua.Value = 0;

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnChonHinh_Click(object sender, EventArgs e)
        {
            ofdHinh.ShowDialog();
            txtHinh.Text=ofdHinh.FileName;
        }

        private void txtHinh_TextChanged(object sender, EventArgs e)
        {
            pbHinh.ImageLocation=txtHinh.Text;
            
        }

        private void cbNguonGoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNguonGoc.Text=="Mượn từ người khác")
            {
                label12.Visible = true;
                txtNguoiChoMuon.Visible = true;
                lblNgayTra.Visible=true;
                dtpNgayTra.Visible = true;
                lblTrangThaiTra.Visible = true;
                cbTrangThaiTra.Visible = true;
            }
            else
            {
                label12.Visible = false;

                txtNguoiChoMuon.Visible = false;
                lblNgayTra.Visible = false;
                dtpNgayTra.Visible = false;
                lblTrangThaiTra.Visible = false;
                cbTrangThaiTra.Visible = false;

            }
        }
    }
}
