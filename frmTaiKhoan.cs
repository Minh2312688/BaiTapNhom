using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
   
    public partial class frmTaiKhoan : Form
    {
       public  QuanLyTaiKhoan qltk;
        public TaiKhoan tk;
        
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        void DieuChinhDoRongCotLvSach()
        {
            if (lvTaiKhoan.Items.Count < 0)
                lvTaiKhoan.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            else

                for (int i = 0; i < lvTaiKhoan.Columns.Count; i++)
                {
                    int contentWidth = lvTaiKhoan.Columns[i].Width;

                    lvTaiKhoan.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize);

                    int headerWidth = lvTaiKhoan.Columns[i].Width;

                    lvTaiKhoan.Columns[i].Width = Math.Max(contentWidth, headerWidth);
                }

        }
        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
           HienThiDanhSach(qltk);
            DieuChinhDoRongCotLvSach();
        }
        public void ThemTaiKhoan(TaiKhoan tk)
        {
            ListViewItem lvi=new ListViewItem(tk.MaTaiKhoan.ToString());
            lvi.SubItems.Add(tk.HoTen);
            lvi.SubItems.Add(tk.SDT);
            lvi.SubItems.Add(tk.QuyenHan);
            lvi.SubItems.Add(tk.TenDangNhap);
            lvi.SubItems.Add(tk.MatKhau);
            if (tk.dsLanDangNhap.Count==0)
            {
                lvi.SubItems.Add("Chưa đăng nhập");
            }
            else
            {
                lvi.SubItems.Add(tk.dsLanDangNhap[tk.dsLanDangNhap.Count - 1].ToString());
            }

            if (tk.KichHoat)
            {
                lvi.SubItems.Add("Đã kích hoạt");

            }
            else
            {
                lvi.SubItems.Add("Không kích hoạt");

            }


            lvTaiKhoan.Items.Add(lvi);
            DieuChinhDoRongCotLvSach();

        }
        public TaiKhoan GetTaiKhoanLV(ListViewItem lvi)
        {
            TaiKhoan taiKhoan = new TaiKhoan();
            taiKhoan.MaTaiKhoan = int.Parse(lvi.SubItems[0].Text);
           taiKhoan.HoTen= lvi.SubItems[1].Text;
           taiKhoan.SDT= lvi.SubItems[2].Text;
            taiKhoan.QuyenHan = lvi.SubItems[3].Text;
            taiKhoan.TenDangNhap = lvi.SubItems[4].Text;
            taiKhoan.MatKhau = lvi.SubItems[5].Text;
            return taiKhoan;

        }
        public void HienThiDanhSach(QuanLyTaiKhoan ql)
        {
            lvTaiKhoan.Items.Clear();
            foreach (TaiKhoan item in ql.dsTaiKhoan)
            {
                ThemTaiKhoan(item);
            }
            tsslSoLuong.Text=lvTaiKhoan.Items.Count.ToString();
        }

       
        int SoSanhTheoID(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;
            return tk.MaTaiKhoan.ToString().CompareTo(a.ToString());
        }
        int SoSanhTheoHoTen(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;
            return tk.HoTen.ToString().CompareTo(a);
        }
        int SoSanhTheoSDT(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;
            return tk.SDT.ToString().CompareTo(a);
        }
        int SoSanhTheoTenDN(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;
            return tk.TenDangNhap.ToString().CompareTo(a);
        }
        void XoaTaiKhoan()
        {
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvTaiKhoan.SelectedItems)
                {
                    qltk.Xoa(int.Parse(item.SubItems[0].Text));
                }
            }
            HienThiDanhSach(qltk);
        }
       
        void XemTaiKhoan()
        {
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lvTaiKhoan.SelectedItems[0];
                TaiKhoan tk = GetTaiKhoanLV(lvi);
                var form = new frmThongTinTK();
                form.tk = tk;
                form.btnLuu.Visible = false;
                form.btnCancel.Visible = false;
                form.chbHienMK.Visible = false;
                form.HienThiThongTinLenConTrol();
                form.ShowDialog();

            }
        }

        void ThemTaiKhoan()
        {
            
                TaiKhoan tk = new TaiKhoan();
                var form = new frmThongTinTK();
            
                form.ShowDialog();
            if (form.kq==DialogResult.OK)
            {
                tk = form.tk;
                qltk.ThemTaiKhoan(tk);
                HienThiDanhSach(qltk);
            }
               

        }
        void SuaTaiKhoan()
        {


            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lvTaiKhoan.SelectedItems[0];
                TaiKhoan tk = GetTaiKhoanLV(lvi);
                var form = new frmThongTinTK();
                form.tk = tk;
                form.HienThiThongTinLenConTrol();
                form.ShowDialog();
                tk= form.tk;
                qltk.Sua(tk);
            }
            HienThiDanhSach(qltk);

        }
        void ResetMatKhau()
        {
            TaiKhoan taiKhoan ;
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvTaiKhoan.SelectedItems)
                {
                    taiKhoan = new TaiKhoan();
                    taiKhoan = GetTaiKhoanLV(item);
                    taiKhoan.ResetMK();
                    qltk.Sua(taiKhoan);
                }
            }
            HienThiDanhSach(qltk);

        }
        private void tsmiXoa_Click(object sender, EventArgs e)
        {
            XoaTaiKhoan();
        }

        private void tsmiXem_Click(object sender, EventArgs e)
        {
            XemTaiKhoan();
        }

        private void tsmiThem_Click(object sender, EventArgs e)
        {
            ThemTaiKhoan();
        }

        private void tsmiSua_Click(object sender, EventArgs e)
        {
            SuaTaiKhoan();
        }

       
        private void lvTaiKhoan_DoubleClick(object sender, EventArgs e)
        {
            XemTaiKhoan();
        }

        private void tsmiResetMK_Click(object sender, EventArgs e)
        {
            ResetMatKhau();

        }
        int SoSanh2TaiKhoanTheoHoTen(object a,object b)
        {
            TaiKhoan tk1= (TaiKhoan)b;
            TaiKhoan tk2 = (TaiKhoan)a;
           return tk1.HoTen.CompareTo(tk2.HoTen);

        }
        int SoSanh2TaiKhoanTheoTenDN(object a, object b)
        {
            TaiKhoan tk1 = (TaiKhoan)b;
            TaiKhoan tk2 = (TaiKhoan)a;
            return tk1.TenDangNhap.CompareTo(tk2.TenDangNhap);

        }
        private void tsmiSXHoTen_Click(object sender, EventArgs e)
        {
            qltk.SapXep(SoSanh2TaiKhoanTheoHoTen);
            HienThiDanhSach(qltk);
        }

        private void tsmiSXTenDN_Click(object sender, EventArgs e)
        {
            qltk.SapXep(SoSanh2TaiKhoanTheoTenDN);
            HienThiDanhSach(qltk);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            QuanLyTaiKhoan kq=new QuanLyTaiKhoan();
               
            if (!string.IsNullOrEmpty(this.txtTim.Text))
            {
                kq = qltk.TimTheoTuKhoa(this.txtTim.Text);
                if (kq.dsTaiKhoan.Count > 0)
                {
                    MessageBox.Show("Tìm được " + kq.dsTaiKhoan.Count + " tài khoản");
                    HienThiDanhSach(kq);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy");
                    HienThiDanhSach(qltk);
                }
            }
        }

        

        private void tsmiUser_Click(object sender, EventArgs e)
        {
            if (lvTaiKhoan.SelectedItems.Count>0)
            {
                foreach (ListViewItem item in lvTaiKhoan.SelectedItems)
                {
                    TaiKhoan taiKhoan =GetTaiKhoanLV(item);
                    taiKhoan.QuyenHan = "User";
                    qltk.Sua(taiKhoan);
                }
                HienThiDanhSach(qltk);
            }
        }

        private void tsmiAdmin_Click(object sender, EventArgs e)
        {
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvTaiKhoan.SelectedItems)
                {
                    TaiKhoan taiKhoan = GetTaiKhoanLV(item);
                    taiKhoan.QuyenHan = "Admin";
                    qltk.Sua(taiKhoan);
                }
                HienThiDanhSach(qltk);
            }
        }

        private void frmTaiKhoan_FormClosed(object sender, FormClosedEventArgs e)
        {
            string projectPath = Directory.GetParent(System.Windows.Forms.Application.StartupPath).Parent.FullName;
            string filePath = Path.Combine(projectPath, "DSTaiKhoan.txt");


            TxtFileHandler.GhiFileTaiKhoan(filePath,qltk.dsTaiKhoan);
        }
        void KichHoat()
        {
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvTaiKhoan.SelectedItems)
                {
                    qltk.KichHoat(int.Parse(item.SubItems[0].Text),true);
                }
            }
            HienThiDanhSach(qltk);
        }
        private void tsmiKichHoat_Click(object sender, EventArgs e)
        {
            KichHoat();
        }

        
    }
}
