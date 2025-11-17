using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
    public partial class frmDangNhap : Form
    {
        QuanLyTaiKhoan ql;
        public frmDangNhap()
        {
            InitializeComponent();
        }


        int SoSanhTheoTenDN(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;

            return tk.TenDangNhap.CompareTo(a);
        }
        int SoSanhTheoMK(object a, object b)
        {
            TaiKhoan tk = (TaiKhoan)b;

            return tk.MatKhau.CompareTo(a);
        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            string chuoiTim1 = this.txtTenDN.Text;
            string chuoiTim2 = this.txtMatKhau.Text;
            if (!string.IsNullOrEmpty(chuoiTim1) && !string.IsNullOrEmpty(chuoiTim2))
            {
                TaiKhoan kq = ql.TimTKDN(chuoiTim1, chuoiTim2, SoSanhTheoTenDN, SoSanhTheoMK);
                if (kq != null)
                {
                    ql.ThemDangNhap(kq.MaTaiKhoan, DateTime.Now);
                    
                    this.Hide();
                    var form = new frmChinh();
                    form.qltk = ql;
                    if (kq.QuyenHan == "User")
                    {
                        form.tsmiAdmin.Visible = false;
                    }
                    form.tk = kq;
                    form.FormClosed += Form_FormClosed;
                    form.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Sai thông tin đăng nhập");
                }
            }

        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
        List<TaiKhoan> LoadTaiKhoanTuCSDL()
        {
            string connectionString = @"Data Source=MSI\MINH;Initial Catalog=QuanLyThuVienSachCaNhan;Integrated Security=True;";
            List<TaiKhoan> taiKhoans = new List<TaiKhoan>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // -----------------------------
                    // 1️⃣  DANH SÁCH MƯỢN TRẢ SÁCH
                    // -----------------------------
                    string query = @"sp_GetAllTaiKhoan";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dtTaiKhoan = new DataTable();
                    adapter.Fill(dtTaiKhoan);
                    for (int i = 0; i < dtTaiKhoan.Rows.Count; i++)
                    {
                        TaiKhoan tk =new TaiKhoan();
                        tk.MaTaiKhoan = int.Parse(dtTaiKhoan.Rows[i]["MaTK"].ToString());
                        tk.TenDangNhap = dtTaiKhoan.Rows[i]["TenDangNhap"].ToString();
                        tk.MatKhau = dtTaiKhoan.Rows[i]["MatKhau"].ToString();
                        tk.HoTen = dtTaiKhoan.Rows[i]["HoTen"].ToString();
                        tk.SDT = dtTaiKhoan.Rows[i]["SDT"].ToString();
                        tk.QuyenHan = dtTaiKhoan.Rows[i]["QuyenHan"].ToString();
                        tk.NgayTao = DateTime.Parse( dtTaiKhoan.Rows[i]["NgayTao"].ToString());

                        tk.KichHoat = bool.Parse(dtTaiKhoan.Rows[i]["KichHoat"].ToString());
                        taiKhoans.Add( tk );    

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return taiKhoans;
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            ql = new QuanLyTaiKhoan();
            string projectPath = Directory.GetParent(System.Windows.Forms.Application.StartupPath).Parent.FullName;
            string filePath = Path.Combine(projectPath, "DSTaiKhoan.txt");
            ql.dsTaiKhoan=TxtFileHandler.DocFileTaiKhoan(filePath);
            if (ql.dsTaiKhoan.Count==0)
            {
                LoadTaiKhoanTuCSDL();

            }

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            TaiKhoan taiKhoan = new TaiKhoan();
            var form = new frmThongTinTK();
            form.lblQuyenHan.Visible= false;
            form.cbQuyenHan.Visible = false;
            form.ShowDialog();
            if (form.kq == DialogResult.OK)
            {
                taiKhoan = form.tk;
                taiKhoan.QuyenHan = "User";
                taiKhoan.KichHoat = true;
                ql.ThemTaiKhoan(taiKhoan);
            }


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

        private void lblQuenMK_Click(object sender, EventArgs e)
        {
            var formKhoiPhuc = new frmKhoiPhucTaiKhoan();
            formKhoiPhuc.qltk = ql;
            formKhoiPhuc.FormClosed += FormKhoiPhuc_FormClosed;
            this.Hide();
            formKhoiPhuc.ShowDialog();
        }

        private void FormKhoiPhuc_FormClosed(object sender, FormClosedEventArgs e)
        {
            var frm = sender as frmKhoiPhucTaiKhoan;
            ql=frm.qltk;
            this.Show();
        }
    }
}
