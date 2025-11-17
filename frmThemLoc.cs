using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BaiTapNhom
{
    public enum PhanLoai
    {
        ChuDe,
        TheLoai,
        Tang
    }

    public enum ThaoTac
    {
        Xem,
        Them,
        Sua
    }
    public partial class frmThemLoc : Form
    {
       public  QuanLyPhanLoai qltt= new QuanLyPhanLoai();
        public PhanLoai loai { get; set; }
        public ThaoTac thaoTac { get; set; }
       public object doiTuong{ get; set; }

        TxtFileHandler txt=new TxtFileHandler();


        public frmThemLoc()
        {
            InitializeComponent();
        }

        void HienThiFormTheoPhanLoai()
        {
            switch (loai)
            {
                case PhanLoai.ChuDe:

                    this.Text = "Thông Tin Chủ Đề";
                    lblTen.Text = "Tên Chủ Đề:";
                    lblMa.Text = "Mã Chủ Đề:";
                    break;
                case PhanLoai.TheLoai:
                    this.Text = "Thông Tin Thể Loại";
                    lblTen.Text = "Tên Thể Loại:";
                    lblMa.Text = "Mã Thể Loại:";
                    
                    break;
                case PhanLoai.Tang:
                    this.Text = "Thông Tin tầng";
                    lblTen.Text = "Tên tầng:";
                    lblMa.Text = "Số tầng:";
                    txtMoTa.Visible=false;
                    break;
                default:
                    break;
            }
        }

        void HienThiFormTheoThaoTac()
        {
            string tieude = "";
            this.txtMa.ReadOnly = true;
            switch (thaoTac)
            {
                case ThaoTac.Them:
                    tieude = "NHẬP THÔNG TIN ";
                    if (loai==PhanLoai.ChuDe)
                    {
                        tieude += "CHỦ ĐỀ";
                        txtMa.Text = qltt.TaoMaChuDe().ToString();
                    }
                    else
                    {
                        if (loai==PhanLoai.TheLoai)
                        {
                            tieude += "THỂ LOẠI";

                            txtMa.Text = qltt.TaoMaTheLoai().ToString();
                        }
                        else
                        {
                            tieude += "TẦNG CHỨA SÁCH";

                            txtMa.Text = qltt.TaoMaTang().ToString();
                        }
                    }
                    lblTieuDe.Text = tieude;
                        break;
                case ThaoTac.Xem:
                    tieude = "XEM THÔNG TIN ";
                    lblTieuDe.Text = tieude;


                    HienThiThongTin();
                    this.btnLuu.Visible = false;
                    this.btnCancel.Visible = false;
                    break;
                case ThaoTac.Sua:
                    tieude = "SỬA THÔNG TIN ";
                    lblTieuDe.Text =tieude;
                    HienThiThongTin();
                    break;
                default:
                    break;
            }
        }

        void HienThiThongTin()
        {
            switch (loai)
            {
                case PhanLoai.ChuDe:
                    lblTieuDe.Text += "CHỦ ĐỀ";
                    ChuDe cd =  (ChuDe)doiTuong;
                    txtMa.Text = cd.MaCD.ToString();
                    txtTen.Text = cd.Ten;
                    txtMoTa.Text = cd.MoTa;
                    break;
                case PhanLoai.TheLoai:
                    lblTieuDe.Text += "THỂ LOẠI";

                    TheLoai tl = (TheLoai)doiTuong;
                    txtMa.Text = tl.MaTL.ToString();
                    txtTen.Text = tl.TenTL;
                    txtMoTa.Text = tl.MoTa;
                    break;
                case PhanLoai.Tang:
                    lblTieuDe.Text += "TẦNG";

                    Tang t = (Tang)doiTuong;
                    txtMa.Text = t.SoTang.ToString();
                    txtTen.Text = t.TenTang;
                    break;
                default:
                    break;
            }
        }

        object GetInfo()
        {
            switch (loai)
            {
                case PhanLoai.ChuDe:
                    ChuDe cd = new ChuDe();
                     cd.MaCD=int.Parse(txtMa.Text);
                    cd.Ten=txtTen.Text;
                    cd.MoTa=txtMoTa.Text;
                    return cd;
                case PhanLoai.TheLoai:
                    TheLoai tl = new TheLoai();
                   tl.MaTL = int.Parse(txtMa.Text);
                    tl.TenTL = txtTen.Text;
                    tl.MoTa= txtMoTa.Text;
                    return tl;
                case PhanLoai.Tang:
                    Tang t = new Tang();
                    t.SoTang = int.Parse(txtMa.Text);
                    t.TenTang = txtTen.Text;
                    return t;

                default:
                    break;
            }
            return null;
        }


        void LuuThongTin()
        {
            string projectPath = Directory.GetParent(System.Windows.Forms.Application.StartupPath).Parent.FullName;
            string filePath = "";
           
            this.DialogResult = DialogResult.OK;
            switch (thaoTac)
            {
                case ThaoTac.Them:
                    if (loai==PhanLoai.ChuDe)
                    {
                        ChuDe cd = (ChuDe)GetInfo();
                        qltt.ThemChuDe(cd);
                        filePath = Path.Combine(projectPath, "DSChuDe.txt");
                        txt.GhiFileChuDe(filePath,qltt.chuDeList);
                    }
                    else
                    {
                        if (loai == PhanLoai.TheLoai)
                        {
                            TheLoai tl = (TheLoai)GetInfo();

                            qltt.ThemTheLoai(tl);
                            filePath = Path.Combine(projectPath, "DSTheLoai.txt");
                            txt.GhiFileTheLoai(filePath, qltt.TheLoai);
                        }
                        else
                        {
                            Tang t = (Tang)GetInfo();

                            qltt.ThemTang(t);
                            filePath = Path.Combine(projectPath, "DSTang.txt");
                            txt.GhiFileTang(filePath, qltt.TangList);

                        }
                    }
                    break;
                
                case ThaoTac.Sua:
                    if (doiTuong is ChuDe)
                    {
                        ChuDe cd = (ChuDe)GetInfo();
                        qltt.SuaChuDe(cd);
                    }
                    else
                    {
                        if (doiTuong is TheLoai)
                        {
                            TheLoai tl = (TheLoai)GetInfo();
                            qltt.SuaTheLoai(tl);
                        }
                        else
                        {
                            Tang t = (Tang)GetInfo();
                            qltt.SuaTang(t);
                        }
                    }

                    break;
                default:
                    break;

            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        bool KiemTraThongTinNhap()
        {
            if (string.IsNullOrEmpty(txtTen.Text))
            {
                switch (loai)
                {
                    case PhanLoai.ChuDe:
                        MessageBox.Show("Tên chủ đề không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                    case PhanLoai.TheLoai:
                        MessageBox.Show("Tên thể loại không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    case PhanLoai.Tang:
                        MessageBox.Show("Số tầng không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;

                    default:
                        break;
                }
            }
            
            return true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (KiemTraThongTinNhap())
            {
                LuuThongTin();

            }
            this.Close();
        }

        private void frmThemLoc_Load(object sender, EventArgs e)
        {
            HienThiFormTheoPhanLoai();
            HienThiFormTheoThaoTac();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtMa.ResetText();
            txtMoTa.ResetText();
            txtTen.ResetText();
        }
    }
}
