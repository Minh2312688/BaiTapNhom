using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BaiTapNhom
{
    public partial class frmChinh : Form
    {
        QuanLySach qlSach = new QuanLySach();
        QuanLyMuonTraSach qlHD = new QuanLyMuonTraSach();
       
        QuanLyPhanLoai qltt= new QuanLyPhanLoai();
        public QuanLyTaiKhoan qltk;
        public TaiKhoan tk;
        MuonSach MuonSachHT = new MuonSach();
        List<ChiTietMuon> ctht=new List<ChiTietMuon>();
        //Đường dẫn file
        string pathSach;
        string pathMuonTraSach;
        //Lưu danh sách trước khi thay đổi
        List<Sach> dsSachTruoc=new List<Sach>();
        List<MuonSach> dsMuonSachTruoc = new List<MuonSach>();
        List<ChiTietMuon>dsChiTietMuonTruoc=new List<ChiTietMuon>();
        List<ChuDe>dsChuDeTruoc= new List<ChuDe>();
        List<TheLoai> dsTheLoaiTruoc = new List<TheLoai>();
        List<Tang>dsTangTruoc=new List<Tang>();

        bool nhapcsdl=false;
        public frmChinh()
        {
            InitializeComponent();
            Reset(false);
        }
        void DieuChinhDoRongCotLvSach()
        {
            if (lvSach.Items.Count < 0)
                lvSach.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            else

                for (int i = 0; i < lvSach.Columns.Count; i++)
                {
                    int contentWidth = lvSach.Columns[i].Width;

                    lvSach.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize);

                    int headerWidth = lvSach.Columns[i].Width;

                    lvSach.Columns[i].Width = Math.Max(contentWidth, headerWidth);
                }

        }

        void DieuChinhDoRongCotLvMuonSach()
        {
            if (lvMuonSach.Items.Count < 0)
                lvMuonSach.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            else
                for (int i = 0; i < lvMuonSach.Columns.Count; i++)
                {
                    int contentWidth = lvMuonSach.Columns[i].Width;

                    lvMuonSach.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize);

                    int headerWidth = lvMuonSach.Columns[i].Width;

                    lvMuonSach.Columns[i].Width = Math.Max(contentWidth, headerWidth);
                }
        }
        #region Thêm sách vào lvSach

        // Thêm dữ liệu có sẵn trong danh sách sách lên ListviewSach
        void ThemSach(Sach sach)
        {
            ListViewItem lvi = new ListViewItem(sach.ID.ToString());
            lvi.SubItems.Add(sach.TenSach);
           
            lvi.SubItems.Add(sach.NamXB.ToString());
            lvi.SubItems.Add(sach.TacGia);
            lvi.SubItems.Add(sach.NguonGoc);
            lvi.SubItems.Add(sach.Tang.ToString());

            string trangThai="";

            if (sach.NgayTraSach != null)
            {
                lvi.SubItems.Add(sach.NgayTraSach.Value.ToString("dd/MM/yyyy"));
                if (sach.TrangThai==1)
                {
                    trangThai = "Đã trả";
                }
                else
                {
                    trangThai = "Chưa trả";
                }
            }
            else
            {
                lvi.SubItems.Add("");

                if (sach.TrangThai == 1)
                {
                    trangThai = "Đã được mượn";
                }
                else
                {
                    if (sach.TrangThai==0)
                    {
                        trangThai = "Chưa được mượn";

                    }
                    else
                    {
                        trangThai = "Không có";
                    }
                }
            }
            lvi.SubItems.Add(trangThai);
            string tenCD = qltt.TimChuDe(sach.MaCD).Ten;
            lvi.SubItems.Add(tenCD);
            string tenTL = qltt.TimTheLoai(sach.MaTL).TenTL;
            lvi.SubItems.Add(tenTL);
            lvi.SubItems.Add(sach.Hinh);
            lvi.SubItems.Add(sach.GiaMua.ToString());
            lvi.Tag = sach;
            if (sach.NgayTraSach >= DateTime.Now && sach.TrangThai == 0)
            {
                lvi.UseItemStyleForSubItems = true;
                lvi.BackColor = Color.Yellow;
            }
            this.lvSach.Items.Add(lvi);

        }
        #endregion

        #region Thêm hóa đơn vào LvHoaDon
        //Thêm hóa đơn từ danh sách có sắn lên listviewHoadon
        void ThemMuonSach(MuonSach hd)
        {
            ListViewItem lvi = new ListViewItem(hd.ID.ToString());
            lvi.SubItems.Add(hd.TenNguoiMuon);
            lvi.SubItems.Add(hd.SDT);
            lvi.SubItems.Add(hd.NgayMuon.ToString("dd/MM/yyyy HH:mm:ss"));
            lvi.SubItems.Add(hd.NgayTra.ToString("dd/MM/yyyy HH:mm:ss"));

            if (hd.TrangThai==0&& DateTime.Now>hd.NgayTra)
            {
                lvi.SubItems.Add( "Quá hạn");
            }
            else
                lvi.SubItems.Add(hd.NgayTraThucTe?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Không có");
            if (hd.TrangThai == 0)
            {
                lvi.SubItems.Add("Đang mượn sách");

            }
            else
            {
                if (hd.TrangThai == 1)
                {
                    lvi.SubItems.Add("Đã trả sách");

                }
            }
            lvi.Tag=hd;

            this.lvMuonSach.Items.Add(lvi);
        }
        #endregion

        #region Load danh sách sách lên lvSach
        void HienThiDSSach(QuanLySach danhsach)
        {
            lvSach.Items.Clear();
            foreach (var sach in danhsach.ds)
            {
                ThemSach(sach);//Thêm sách vào listviewsach

            }
            DieuChinhDoRongCotLvSach();
        }
        #endregion

        #region Load danh sách hóa đơn lên lvHoaDon
        void HienThiDSMuonSach(QuanLyMuonTraSach danhsach)
        {
            lvMuonSach.Items.Clear();
            foreach (var hoadon in danhsach.dsMuonSach)
            {
                ThemMuonSach(hoadon);

            }
            DieuChinhDoRongCotLvMuonSach();
        }
        #endregion

        void ThemChiTiet(ChiTietMuon ct)
        {
            DataGridViewRow row = new DataGridViewRow();

            // Tạo cell theo đúng loại
            row.Cells.Add(new DataGridViewTextBoxCell { Value = ct.IdSach });
            row.Cells.Add(new DataGridViewTextBoxCell { Value = ct.TenSach });
            row.Cells.Add(new DataGridViewCheckBoxCell { Value = ct.TrangThai });
            row.Tag = ct;
            dgvMuonSach.Rows.Add(row);
        }
        void HienThiChiTietMuon(List<ChiTietMuon>ds)
        {
            dgvMuonSach.Rows.Clear();

            foreach (var ct in ds)
            {
                ThemChiTiet(ct);
            }
        }
        void AddDataBinding()
        {
            this.cbTenNguoiMuon.DataSource = qlHD.LocDanhSachNguoiMuon();
            this.cbTenNguoiMuon.DisplayMember = "Ten";
            this.cbTenNguoiMuon.ValueMember = "SoDienThoai";

            this.msktSDT.DataBindings.Clear();
            this.msktSDT.DataBindings.Add("Text", this.cbTenNguoiMuon, "SelectedValue");
        }

        
        #region LoadForm1
        private void Form1_Load(object sender, EventArgs e)
        {
           
            Reset(false);
           

        }
        #endregion



        #region Xóa sách mượn trong lvMuonSach
        private void XoaSachMuon()
        {
            
            if (dgvMuonSach.SelectedRows.Count > 0)
            {
                for (int i = dgvMuonSach.SelectedRows.Count - 1; i >= 0; i--)
                {
                    dgvMuonSach.Rows.Remove(dgvMuonSach.SelectedRows[i]);
                }
                HienThiDSSach(qlSach);

            }

        }
        #endregion

        void HienThiGiaoDienTheoThaoTac(bool traSach)
        {
            if (traSach)
            {
                dgvMuonSach.Columns[2].ReadOnly = false;//Chỉ cho phép đọc
                btnTraSach.Enabled = true; //cho phép thao tác với nút trả sách
                btnMuonSach.Enabled = false; //cho phép thao tác với nút mượn sách
            }
            else
            {

                dgvMuonSach.Columns[2].ReadOnly = true;//Chỉ cho phép đọc
                btnTraSach.Enabled = false; //cho phép thao tác với nút trả sách
                btnMuonSach.Enabled = true; //cho phép thao tác với nút mượn sách
            }
        }
        #region Reset hóa đơn
        void Reset(bool traSach)
        {
            txtID.Text = "";
            cbTenNguoiMuon.Text = "";
            msktSDT.ResetText();
            dtpNgayMuon.Value = DateTime.Now;
            dtpNgayTra.Value = DateTime.Now;
            dtpNgayTraThucTe.Value = DateTime.Now;
            dgvMuonSach.Rows.Clear();
            HienThiGiaoDienTheoThaoTac(traSach);
        }
        #endregion

        #region Lấy dữ liệu hóa đơn từ các control
        MuonSach GetMuonSach()
        {
            ChiTietMuon ct;
            MuonSach ms = new MuonSach();
            try
            {
                if (this.txtID.Text == "")
                {
                    ms.ID = this.qlHD.TaoIDMuonSach();
                }
                else
                {
                    ms.ID = int.Parse(txtID.Text);
                }

                this.txtID.Text = ms.ID.ToString();
                ms.TenNguoiMuon = this.cbTenNguoiMuon.Text;
                ms.SDT = this.msktSDT.Text;
                ms.NgayMuon = dtpNgayMuon.Value;
                ms.NgayTra = dtpNgayTra.Value;
                foreach (DataGridViewRow item in dgvMuonSach.Rows)
                {
                    
                    ct = new ChiTietMuon();
                    ct.MaMuon = ms.ID;
                    ct.IdSach = Convert.ToInt32(item.Cells[0].Value);
                    ct.TenSach = item.Cells[1].Value.ToString();
                    ct.TrangThai = Convert.ToInt32(item.Cells[2].Value);
                    ms.ThemChiTietMuon(ct);
                    

                }

            }
            catch (Exception)
            {

            }


            return ms;
        }
        #endregion

        #region Lưu hóa đơn  bằng cách nhập
        void LuuMuonTraSach()
        {
            MuonSach ms;
            ms = new MuonSach();
            ms = GetMuonSach();
            if (ms != null)
            {
                if (qlHD.TimMuonSachTheoID(ms.ID) ==null)
                {
                    this.qlHD.ThemMuonSach(ms);
                    this.txtID.Text = ms.ID.ToString();
                    ms.TrangThai = 0;



                }
                else
                {
                    this.qlHD.SuaMuonSach(ms);
                    ms.TrangThai = MuonSachHT.TrangThai;


                }
                CapNhatTrangThaiSach(ms.TrangThai,ctht);

            }

        }
        #endregion

        #region Thêm sách mượn
        void ThemSachMuon()
        {
            
                foreach (ListViewItem item in lvSach.SelectedItems)
                {
                    Sach sach=item.Tag as Sach;
                
                    if (sach.NguonGoc!= "Sở hữu cá nhân")
                    {

                    MessageBox.Show("Sách này được mượn từ người khác không thể cho mượn");
                    }
                    else
                    {
                        if (sach.TrangThai==1)
                            MessageBox.Show(item.SubItems[1].Text + " đã được mượn, không thể cho mượn");

                        else
                        {
                            if (sach.TrangThai==2)
                                MessageBox.Show("Không có sách " + item.SubItems[1].Text + " trong thư viện sách");
                            else
                            {
                                    if (!ctht.Any(x=>x.IdSach==sach.ID))
                                    {
                                    ChiTietMuon ct = new ChiTietMuon(sach.ID, sach.TenSach);
                                    ctht.Add(ct);
                                    ThemChiTiet(ct);

                                    }

                        }

                        }
                    }
                }
                   
            
            HienThiDSSach(qlSach);
        }
        #endregion

        #region Hiển thị hóa đơn lên các control
        void HienThiHonDonConntrol(MuonSach hd)
        {
            txtID.Text = hd.ID.ToString();
            cbTenNguoiMuon.Text = hd.TenNguoiMuon;
            msktSDT.Text = hd.SDT;
            dtpNgayMuon.Value = hd.NgayMuon;
            dtpNgayTra.Value = hd.NgayTra;
          
            HienThiChiTietMuon(hd.ctm);
            if (hd.TrangThai == 0)//Nếu đang mượn sách
            {
                btnMuonSach.Enabled = false;

            }
            else
            {
                //Nếu đã trả sách
                btnTraSach.Enabled = false;
            }
        }

        #endregion
        private void txtTimSach_TextChanged(object sender, EventArgs e)
        {
       
                if (txtTimSach.Text.Length > 0)
                {
                
                    HienThiDSSach(qlSach.TimSachTheoTuKhoa( txtTimSach.Text));
                }
                else
                {
                    HienThiDSSach(qlSach);
                }
            


        }


        private void btnchon_Click(object sender, EventArgs e)
        {

            ThemSachMuon();
        }



        private void btnxoa_Click(object sender, EventArgs e)
        {
            XoaSachMuon();
        }


       

        private void tsmiThueSach_Click(object sender, EventArgs e)
        {

            ThemSachMuon();


        }
        void TraSach()
        {
            MuonSach ms = GetMuonSach();//Tìm hóa đơn

            if (ms == null)
            {
                MessageBox.Show("Chưa cho mượn sách nên không thể trả sách!");
                return;
            }

            if (ms.TrangThai==1)
            {
                MessageBox.Show("Sách đã được trả, không thể trả sách nữa!");
                return;
            }

            XuLyTraSach(ms);
        }

       

        void XuLyTraSach(MuonSach ms)
        {
            ms.TrangThai = 1;
            CapNhatNgayTra(ms);
            qlHD.SuaMuonSach(ms);
            CapNhatTrangThaiSach(ms.TrangThai, ms.ctm);
        }

        void CapNhatNgayTra(MuonSach ms)
        {
            if (DateTime.Now > ms.NgayTra)
            {
                ms.NgayTraThucTe = DateTime.Now;
            }
        }

        void CapNhatTrangThaiSach(int trangThai, List<ChiTietMuon> dsChiTiet)
        {
            foreach (var chiTiet in dsChiTiet) // vòng lặp ngoài: danh sách chi tiết mượn
            {
                int maSach = chiTiet.IdSach;

                // Tìm row tương ứng trong DataGridView (nếu có)
                DataGridViewRow row = dgvMuonSach.Rows
                                            .Cast<DataGridViewRow>()
                                            .FirstOrDefault(r => Convert.ToInt32(r.Cells[0].Value) == maSach);

                if (trangThai == 0) // đang mượn
                {
                    if (row != null)
                    {
                        qlSach.CapNhatTrangThai(1, maSach); //
                    }
                    else {
                        qlSach.CapNhatTrangThai(0, maSach); // mặc định là có sẵn
                    }
                }
                else // trả sách
                {
                    if (row != null)
                    {
                        bool isChecked = LayGiaTriChecked(row);
                        qlSach.CapNhatTrangThai(isChecked ? 0 : 2, maSach); // 0: có sẵn, 2: không có
                    }
                    else
                    {

                        // sách không có trong Grid nhưng có trong chi tiết mượn
                        qlSach.CapNhatTrangThai(0, maSach); // mặc định là có sẵn
                    }
                }
            }
        }



        bool LayGiaTriChecked(DataGridViewRow item)
        {
            var cellValue = item.Cells[2].Value;

            if (cellValue == null || cellValue == DBNull.Value)
                return false;

            // Nếu là bool
            if (cellValue is bool b)
                return b;

            // Nếu là số 1/0 dạng int
            if (cellValue is int i)
                return i == 1;

            // Nếu là string ("1", "True", "true", "False", ...)
            string s = cellValue.ToString().Trim();

            if (s == "1") return true;
            if (s == "0") return false;
            if (bool.TryParse(s, out bool result)) return result;

            return false;
        }

        void MuonSach()
        {
            MuonSach hd;
           
                    if (MuonSachHT.TrangThai==1)
                    {
                        MessageBox.Show("Đã trả sách rồi, không thể trả sách nữa!");
                    }
                    else
                    {
                        hd = new MuonSach();
                        hd = GetMuonSach();
                        hd.TrangThai = 0;
                       
                        qlHD.SuaMuonSach(hd);
                        CapNhatTrangThaiSach(hd.TrangThai, hd.ctm);
                        HienThiDSMuonSach(qlHD);
                    }

                
                Reset(false);
            }
            private void btnThanhToan_Click(object sender, EventArgs e)
            {

            DialogResult kq = MessageBox.Show("Bạn có chắc là muốn cho mượn sách?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq == DialogResult.Yes)
                {
                if (KiemTraThongTinNhap()&&dgvMuonSach.Rows.Count>0)
                {
                    if (this.txtID.Text == "")
                    {
                        LuuMuonTraSach();
                    }
                    else
                    {

                        MuonSach();
                    }
                }
                   

                Reset(false);
                HienThiDSMuonSach(qlHD);
                HienThiDSSach(qlSach);


            }
        }

            private void txtTenNguoiMuon_TextChanged(object sender, EventArgs e)
            {

                    if (!string.IsNullOrEmpty(cbTenNguoiMuon.Text))
                    {
                        lvMuonSach.Items.Clear();
                        QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
                        kq = kq.TimMuonSachTheoNhieuDieuKien(cbTenNguoiMuon.Text, "", DateTime.Now, DateTime.Now, qlHD);


                        HienThiDSMuonSach(kq);
                    }
                    else HienThiDSMuonSach(qlHD);
                


            }

            private void txtSDT_TextChanged(object sender, EventArgs e)
            {

              
                    if (!string.IsNullOrEmpty(msktSDT.Text))
                    {
                        lvMuonSach.Items.Clear();
                        QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
                        kq = qlHD.TimMSTheoTuKhoa(msktSDT.Text);
                    if (kq.dsMuonSach.Count>0)
                    {
                        HienThiDSMuonSach(kq);
                    }
                   

                        
                    }
                    
                
            }

            private void dtpNgayMuon_ValueChanged(object sender, EventArgs e)
            {

                lvMuonSach.Items.Clear();
                QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
                kq = kq.TimMuonSachTheoNhieuDieuKien(cbTenNguoiMuon.Text, msktSDT.Text, dtpNgayMuon.Value, DateTime.Now, qlHD);
                if (kq.dsMuonSach.Count > 0)
                    HienThiDSMuonSach(kq);
                else HienThiDSMuonSach(qlHD);
            }

            private void dtpNgayTra_ValueChanged(object sender, EventArgs e)
            {

                lvMuonSach.Items.Clear();
                QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
                kq = kq.TimMuonSachTheoNhieuDieuKien(cbTenNguoiMuon.Text, msktSDT.Text, dtpNgayMuon.Value, dtpNgayTra.Value, qlHD);
                if (kq.dsMuonSach.Count > 0)
                    HienThiDSMuonSach(kq);

                else HienThiDSMuonSach(qlHD);
            }
            bool KiemTraThongTinNhap()
        {
            if (string.IsNullOrEmpty(cbTenNguoiMuon.Text.Trim()))
            {
                MessageBox.Show("Tên người mượn không được để trống", "Thông báo", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(msktSDT.Text.Trim()))
            {
                MessageBox.Show("Số điện thoại không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
            private void btnLuu_Click(object sender, EventArgs e)
            {
                if (dgvMuonSach.Rows.Count > 0)
                {
                    DialogResult kq = MessageBox.Show("Bạn có chắc là muốn lưu?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (kq == DialogResult.Yes)
                    {
                    if (KiemTraThongTinNhap())
                    {
                        LuuMuonTraSach();
                        Reset(false);
                        HienThiDSMuonSach(qlHD);
                        HienThiDSSach(qlSach);
                    }
                        
                    }

                }
                else MessageBox.Show("Lưu không thành công do chưa mượn quyển sách nào");
            }

        void XemHoaDon()
        {
            dgvMuonSach.Rows.Clear();

            if (lvMuonSach.SelectedItems.Count == 0)
                return;
            MuonSachHT = lvMuonSach.SelectedItems[0].Tag as MuonSach;
            ctht = MuonSachHT.ctm;
            if (MuonSachHT == null)
                return;

            XuLyHienThiHoaDon(MuonSachHT);
            HienThiHonDonConntrol(MuonSachHT);
        }
        void XuLyHienThiHoaDon(MuonSach hd)
        {
            if (hd.TrangThai == 1)
            {
                btnTraSach.Enabled = false; // Không thể trả sách nữa
                btnMuonSach.Enabled = false;
                DaTra.ReadOnly = false;
            }
            else
            {
                if (hd.TrangThai==0)
                {
                    DaTra.ReadOnly = true;
                }
                Reset(true); // Cho phép trả sách
            }
        }
        private void lvHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
                XemHoaDon();
        }

       


            private void xemHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
            {
                XemHoaDon();
            }

            private void tsmiChonTatCa_Click(object sender, EventArgs e)
            {
                if (dgvMuonSach.Rows.Count > 0 && dgvMuonSach.Columns[2].ReadOnly == true)
                {
                    foreach (DataGridViewRow item in dgvMuonSach.Rows)
                    {
                        item.Cells[2].Value = 1;
                    }
                }

            }

            private void cbTenNguoiMuon_TextChanged(object sender, EventArgs e)
            {
                if (!string.IsNullOrEmpty(cbTenNguoiMuon.Text))
                {
                    lvMuonSach.Items.Clear();
                    QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
                    kq = qlHD.TimMSTheoTuKhoa(cbTenNguoiMuon.Text);
                    if (kq.dsMuonSach.Count > 0)
                    {
                        HienThiDSMuonSach(kq);
                    }
                }

            
            }

          



            private void tsmiXoa3_Click(object sender, EventArgs e)
            {
                XoaSachMuon();
                

            }



            private void Form1_FormClosed(object sender, FormClosedEventArgs e)
            {
                this.Show();
            }

            

            private void tsmiAdmin_Click(object sender, EventArgs e)
            {
                var form = new frmTaiKhoan();
                this.Hide();
                form.qltk = qltk;
                form.tk = tk;
                form.FormClosed += Form_FormClosed; ;
                form.ShowDialog();
            }

            private void Form_FormClosed(object sender, FormClosedEventArgs e)
            {
                var form = sender as frmTaiKhoan;
                qltk = form.qltk;
                this.Show();
            }
            int SoSanhTheoID(object a, object b)
            {
                TaiKhoan tk = (TaiKhoan)b;
                return tk.MaTaiKhoan.CompareTo(a);
            }
            private void tsmiDoiMK_Click(object sender, EventArgs e)
            {
                var form = new frmCapNhatMK();
                this.Hide();
                form.FormClosed += Form1_FormClosed;
                form.tk = tk;
                form.ShowDialog();
                if (form.kq == DialogResult.OK)
                {
                    tk = form.tk;
                }
                qltk.Sua(tk);
            }

            private void tsmiTTTaiKhoan_Click(object sender, EventArgs e)
            {
                var form = new frmThongTinTK();
                this.Hide();
                form.tk = tk;
                form.HienThiThongTinLenConTrol();
            form.FormClosed += Form_FormClosed2; ;
                form.ShowDialog();
            }

        private void Form_FormClosed2(object sender, FormClosedEventArgs e)
        {
            frmThongTinTK form= sender as frmThongTinTK;
            tk = form.tk;
            qltk.Sua(tk);
            this.Show();
        }

        private void tsmiDangXuat_Click(object sender, EventArgs e)
        {
                this.Close();
        }

            private void tsmiQLSach_Click(object sender, EventArgs e)
            {
                var form = new frmSach();
                this.Hide();
                form.ql = qlSach;
                form.qlpl = qltt;
                form.quanLyMuonTra = qlHD;
                form.FormClosed += FormSachClose; ;
                form.ShowDialog();
            }

            private void FormSachClose(object sender, FormClosedEventArgs e)
            {
                var form = sender as frmSach;
                this.qlSach = form.ql;
                form.qlpl = qltt;
            HienThiDSSach(qlSach);

            this.Show();

        }






        int SoSanhTheoMaHD(object a,object b)
        {
            MuonSach hd= (MuonSach)b;
            return hd.ID.CompareTo(a);
        }
        private void tsmiXoaHD_Click(object sender, EventArgs e)
        {
            if (lvMuonSach.SelectedItems.Count>0)
            {
                foreach (ListViewItem item in lvMuonSach.SelectedItems)
                {
                    qlHD.Xoa(int.Parse(item.SubItems[0].Text), SoSanhTheoMaHD);

                }
                HienThiDSMuonSach(qlHD);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa");
            }
           
        }

        private void lvMuonSach_DoubleClick(object sender, EventArgs e)
        {
            
            XemHoaDon();
        }

        private void tsmiQLHD_Click(object sender, EventArgs e)
        {
            var form=new formThongTinHoaDon();
            form.qlhd = qlHD;
            form.FormClosed += Form_FormClosed1;
            this.Hide();
            form.ShowDialog();
        }

        private void Form_FormClosed1(object sender, FormClosedEventArgs e)
        {
            var form=sender as formThongTinHoaDon;
            this.qlHD= form.qlhd;
            HienThiDSMuonSach(qlHD);

            this.Show();

        }

        private void tsmiXoaTaiKhoan_Click(object sender, EventArgs e)
        {
           DialogResult kq1= MessageBox.Show("Bạn có chắc muốn xóa tài khoản", "Thông báo", MessageBoxButtons.YesNo);
            if (kq1==DialogResult.Yes)
            {
                if (tk.QuyenHan=="Admin")
                {
                   int count= qltk.dsTaiKhoan.Count(x => x.QuyenHan == "Admin");
                    if (count==1)
                    {
                        MessageBox.Show("Không thể xóa vì đây là tài khoản admin duy nhất trong danh sách tài khoản");
                    }
                    else
                    {
                        qltk.Xoa(int.Parse(tk.MaTaiKhoan.ToString()));
                    }

                }
               
            }
            
        }

        private void btnSendEmail_Click()
        {
            string email = "example@email.com";
            string subject = Uri.EscapeDataString("Liên hệ từ ứng dụng");
            string body = Uri.EscapeDataString("Xin chào, tôi muốn liên hệ về...");

            try
            {
                // Gửi email qua ứng dụng mặc định (Outlook, Mail, v.v.)
                Process.Start(new ProcessStartInfo($"mailto:{email}?subject={subject}&body={body}") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi email.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLienHeWeb_Click()
        {
            string url = "https://yourwebsite.com/lien-he"; // Thay bằng link thật

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // Bắt buộc để mở bằng trình duyệt mặc định
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở trình duyệt.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLienHeWeb1_Click()
        {
            string url = "https://youtube.com/lien-he";
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void tsmiEmail_Click(object sender, EventArgs e)
        {
            btnSendEmail_Click();
        }

       

        private void tsmiNhapSach_Click(object sender, EventArgs e)
        {
            DialogResult result = ofdMoFile.ShowDialog();
            TxtFileHandler txt = new TxtFileHandler();
            if (result == DialogResult.OK)
            {
                try
                {
                    switch (ofdMoFile.FilterIndex)
                    {
                        case 1: // Text files
                            {

                                qlSach.ds = txt.DocFileSach(ofdMoFile.FileName);
                                break;
                            }
                        case 2: // JSON files
                            {
                                JsonFileHandler json = new JsonFileHandler();
                                qlSach.ds = json.DocFileSach(ofdMoFile.FileName);
                                break;
                            }
                        case 3: // XML files
                            {
                                XMLFileHandler xml = new XMLFileHandler();
                                qlSach.ds = xml.DocFileSach(ofdMoFile.FileName);
                                break;
                            }

                    }
                    pathSach=ofdMoFile.FileName;
                    nhapcsdl=false;
                    string projectPath = Directory.GetParent(System.Windows.Forms.Application.StartupPath).Parent.FullName;
                    string filePath = Path.Combine(projectPath, "DSChuDe.txt");
                    qltt.chuDeList = txt.DocFileChuDe(Path.GetFullPath(filePath));
                    filePath = Path.Combine(projectPath, "DSTheLoai.txt");
                    qltt.TheLoai = txt.DocFileTheLoai(Path.GetFullPath(filePath));

                    filePath = Path.Combine(projectPath, "DSTang.txt");
                    qltt.TangList = txt.DocFileTang(Path.GetFullPath(filePath));


                    dsChuDeTruoc = qltt.chuDeList;
                    dsTheLoaiTruoc = qltt.TheLoai;
                    dsTangTruoc = qltt.TangList;
                    dsSachTruoc = qlSach.ds;

                    HienThiDSSach(qlSach);
                    MessageBox.Show("Nhập file sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception)
                {

                    MessageBox.Show("Nhập file sách thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }


        }

        private void tsmiNhapHD_Click(object sender, EventArgs e)
        {
            DialogResult result = ofdMoFile.ShowDialog();

            if (result == DialogResult.OK)
            {
                try
                {
                    switch (ofdMoFile.FilterIndex)
                    {
                        case 1: // Text files
                            {
                                TxtFileHandler txt = new TxtFileHandler();
                                qlHD.dsMuonSach = txt.DocFileMuonSach(ofdMoFile.FileName);

                                break;
                            }
                        case 2: // JSON files
                            {

                                JsonFileHandler json = new JsonFileHandler();
                                qlHD.dsMuonSach = json.DocFileMuonSach(ofdMoFile.FileName);
                                break;
                            }
                        case 3: // XML files
                            {
                                XMLFileHandler xml = new XMLFileHandler();
                                qlHD.dsMuonSach = xml.DocFileMuonSach(ofdMoFile.FileName);

                                break;
                            }

                    }
                    pathMuonTraSach = ofdMoFile.FileName;
                    nhapcsdl = false;

                    dsMuonSachTruoc = qlHD.dsMuonSach;
                    for (int i = 0; i < qlHD.dsMuonSach.Count; i++)
                    {
                        qlHD.dsMuonSach[i].ctm = dsChiTietMuonTruoc.FindAll(x => x.MaMuon == qlHD.dsMuonSach[i].ID);
                    }

                    HienThiDSMuonSach(qlHD);
                    MessageBox.Show("Nhập file mượn trả sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception)
                {

                    MessageBox.Show("Nhập file mượn trả sách thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }
        }

        private void tsmiXuatHD_Click(object sender, EventArgs e)
        {

            DialogResult result = saveFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                switch (saveFileDialog1.FilterIndex)
                {
                    case 1: // Text files
                        {
                            TxtFileHandler txt = new TxtFileHandler();
                            txt.GhiFileMuonSach(saveFileDialog1.FileName, qlHD.dsMuonSach);
                            break;
                        }
                    case 2: // JSON files
                        {
                            JsonFileHandler json = new JsonFileHandler();
                            json.GhiFileMuonSach(saveFileDialog1.FileName, qlHD.dsMuonSach);
                            break;
                        }
                    case 3: // XML files
                        {
                            XMLFileHandler xml = new XMLFileHandler();
                           xml.GhiFileMuonSach(saveFileDialog1.FileName,qlHD.dsMuonSach);
                            break;
                        }

                }
                

            }
        }

        private void tsmiXuatSach_Click(object sender, EventArgs e)
        {
           DialogResult result= saveFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                switch (saveFileDialog1.FilterIndex)
                {
                    case 1: // Text files
                        {
                            TxtFileHandler txt = new TxtFileHandler();
                             txt.GhiFileSach(saveFileDialog1.FileName,qlSach.ds);
                            break;
                        }
                    case 2: // JSON files
                        {
                            JsonFileHandler json = new JsonFileHandler();
                            json.GhiFileSach(saveFileDialog1.FileName, qlSach.ds);
                            break;
                        }
                    case 3: // XML files
                        {
                            XMLFileHandler xml = new XMLFileHandler();
                            xml.GhiFileSach(saveFileDialog1.FileName,qlSach.ds);
                            break;
                        }

                }
                HienThiDSSach(qlSach);

            }
        }

        
        private void btnTraSach_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc là muốn tiếp tục?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {

                TraSach();
                Reset(false);
                HienThiDSMuonSach(qlHD);
                HienThiDSSach(qlSach);
            }
        }

        

        private string connectionString = "Data Source=dulieu.db;Version=3;";
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=dulieu.db;"; // hoặc đường dẫn đầy đủ
            string query = "SELECT * FROM KhachHang";

            try
            {
                using (var conn = new SqliteConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            dgvMuonSach.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
            //SqliteConnection Kết nối tới file.db
            //SqliteCommand   Thực thi câu SQL
            //ExecuteReader() Lấy dữ liệu
            //DataTable.Load()    Chuyển dữ liệu từ reader vào bảng
            //dgvMuonSach.DataSource Hiển thị lên DataGridView
        }

        private void tsmiNhapCoSoDL_Click(object sender, EventArgs e)
        {
            try
            {
                nhapcsdl = true;
                qltt.chuDeList = DALHandler.GetAllChuDe();
                qltt.TangList = DALHandler.GetAllTang();
                qltt.TheLoai = DALHandler.GetAllTheLoai();
                qlSach.ds = DALHandler.GetAllSach();
                qlHD.dsMuonSach = DALHandler.GetAllMuonSach();
                dsChiTietMuonTruoc = DALHandler.GetAllChiTietMuon();
                AddDataBinding();
                for (int i = 0; i < qlHD.dsMuonSach.Count; i++)
                {
                    qlHD.dsMuonSach[i].ctm = dsChiTietMuonTruoc.FindAll(x => x.MaMuon == qlHD.dsMuonSach[i].ID);
                }

                dsChuDeTruoc = qltt.chuDeList.Select(c => new ChuDe
                {
                    MaCD = c.MaCD,
                }).ToList();
                dsTheLoaiTruoc = qltt.TheLoai.Select(c => new TheLoai
                {
                    MaTL = c.MaTL,
                }).ToList();
                dsTangTruoc = qltt.TangList.Select(c => new Tang
                {
                    SoTang = c.SoTang,
                }).ToList();
                dsSachTruoc = qlSach.ds.Select(c => new Sach
                {
                    ID = c.ID,
                }).ToList();
                dsMuonSachTruoc = qlHD.dsMuonSach.Select(c => new MuonSach
                {
                    ID = c.ID,
                    
                }).ToList();

                HienThiDSSach(qlSach);
                HienThiDSMuonSach(qlHD);
                MessageBox.Show("Nhập vào database thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception)
            {
                MessageBox.Show("Nhập vào database thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }

       

        private void dgvMuonSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];

            // Lấy giá trị mã sách
            int maSach = int.Parse(row.Cells[0].Value.ToString());

            int isChecked = 0;

            // Đọc CheckBox đúng cách
            if (row.Cells["DaTra"] is DataGridViewCheckBoxCell chkCell)
            {
                bool checkedValue = chkCell.Value is bool b && b;
                isChecked = checkedValue ? 1 : 0;
            }

            int index = ctht.FindIndex(x => x.IdSach == maSach);
            ctht[index].TrangThai = isChecked;
        }
        void LuuSachVaoCSDL()
        {
            foreach (Sach sach in qlSach.ds)
            {
                
                    DALHandler.LuuSach(sach);//Thêm mới
                
            }
            foreach (var item in dsSachTruoc)
            {
              
                    Sach sach=qlSach.ds.Find(x => x.ID == item.ID);
                    DALHandler.LuuSach(sach);//Thêm mới

                
            }
        }

        void LuuChuDeVaoCSDL()
        {
            foreach (ChuDe chuDe in qltt.chuDeList)
            {
                DALHandler.LuuChuDe(chuDe);


            }

            foreach (var item in dsChuDeTruoc)
            {
                if (!qltt.chuDeList.Any(x => x.MaCD == item.MaCD))
                {
                    DALHandler.XoaChuDe(item.MaCD);
                }
             
            }
        }
        void LuuTheLoaiVaoCSDL()
        {
            foreach (TheLoai theLoai in qltt.TheLoai)
            {
               
                    DALHandler.LuuTheLoai(theLoai);//Thêm mới

              
                
            }
            foreach (var item in dsTheLoaiTruoc)
            {
                if (!qltt.TheLoai.Any(x => x.MaTL == item.MaTL))
                {
                    DALHandler.XoaTheLoai(item.MaTL);

                }
            }
           
        }

        void LuuTangVaoCSDL()
        {
            foreach (Tang tang in qltt.TangList)
            {
                    DALHandler.LuuTang(tang);
              
               
            }
            foreach (var item in dsTangTruoc)
            {
                if (!qltt.TangList.Any(x=>x.SoTang==item.SoTang))
                {
                    DALHandler.XoaTang(item.SoTang);

                }
                
            }
        }
        void LuuMuonSachVaoCSDL()
        {
            // Insert or Update
            foreach (var ms in qlHD.dsMuonSach)
            {              
                    DALHandler.LuuMuonSach(ms);
               
            }

            // Delete
            MessageBox.Show(dsMuonSachTruoc.Count.ToString());
            foreach (var old in dsMuonSachTruoc)
            {
                if (!qlHD.dsMuonSach.Any(x => x.ID == old.ID))
                {

                    DALHandler.XoaMuonSach(old.ID);
                }
            }
        }

        void LuuChiTietMuonVaoCSDL()
        {
            // Gom toàn bộ chi tiết mượn
            List<ChiTietMuon> ds = new List<ChiTietMuon>();
            foreach (var ms in qlHD.dsMuonSach)
            {
                ds.AddRange(ms.ctm);

            }


            // Insert or Update
            foreach (var ct in ds)
            {
               
                    DALHandler.LuuChiTietMuon(ct);
               
            }

            // Delete
            foreach (var old in dsChiTietMuonTruoc)
            {
                if (!ds.Any(x => x.MaMuon == old.MaMuon && x.IdSach == old.IdSach))
                {
                    DALHandler.XoaChiTietMuon(old.MaMuon, old.IdSach);
                }
            }
        }
        private void tsmiLuuCSDL_Click(object sender, EventArgs e)
        {
          
            try
            {
                if(nhapcsdl)
                {

                    LuuSachVaoCSDL();
                    LuuTangVaoCSDL();
                    LuuTheLoaiVaoCSDL();
                    LuuChuDeVaoCSDL();
                    LuuMuonSachVaoCSDL();
                    LuuChiTietMuonVaoCSDL();
                    MessageBox.Show("Lưu vào database thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }    
           
                else
                {
                MessageBox.Show("Nhap dữ liệu từ file nên không thể lưu file được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
               
            }
            catch (Exception)
            {

                MessageBox.Show("Lưu vào database thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        void ReadFile(string path,bool laSach)
        {
            string ext = Path.GetExtension(path).ToLower();

            switch (ext)
            {
                case ".txt":
                    TxtFileHandler txt =new TxtFileHandler();
                    if (laSach)
                    {
                         txt.GhiFileSach(path, qlSach.ds);

                    }
                    else
                    {
                        txt.GhiFileMuonSach(path,qlHD.dsMuonSach);

                    }
                    break;
                case ".json":
                      JsonFileHandler json =new JsonFileHandler();
                    if (laSach)
                    {
                        json.GhiFileSach(path, qlSach.ds);

                    }
                    else
                    {
                        json.GhiFileMuonSach(path, qlHD.dsMuonSach);

                    }
                    break;

                case ".xml":
                    XMLFileHandler xml =new XMLFileHandler();
                    if (laSach)
                    {
                        xml.GhiFileSach(path, qlSach.ds);

                    }
                    else
                    {
                        xml.GhiFileMuonSach(path, qlHD.dsMuonSach);

                    }
                    break;
                default:
                    throw new Exception("Không hỗ trợ định dạng file này!");
            }
        }
        private void tsmiLuuFile_Click(object sender, EventArgs e)
        {
            try
            {
                bool luuSachOK = false;
                bool luuMuonTraOK = false;

                // Lưu file sách
                if (!string.IsNullOrEmpty(pathSach))
                {
                    ReadFile(pathSach, true);
                    luuSachOK = true;
                }

                // Lưu file mượn trả
                if (!string.IsNullOrEmpty(pathMuonTraSach))
                {
                    ReadFile(pathMuonTraSach, false);
                    luuMuonTraOK = true;
                }

                // Kiểm tra kết quả
                if (luuSachOK || luuMuonTraOK)
                {
                    MessageBox.Show("Lưu file thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không có file nào để lưu!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Lưu file thất bại!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void LuuTaiKhoanVaoCSDL()
        {
            foreach (var item in qltk.dsTaiKhoan)
            {
                DALHandler.LuuTaiKhoan(tk);
            }
            DALHandler.ThemDangNhap(tk.MaTaiKhoan, tk.dsLanDangNhap[tk.dsLanDangNhap.Count-1]);
        }
        private void frmChinh_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                TxtFileHandler txt = new TxtFileHandler();
                pathSach = ofdMoFile.FileName;
                string projectPath = Directory.GetParent(System.Windows.Forms.Application.StartupPath).Parent.FullName;
                string filePath = "";
                filePath = Path.Combine(projectPath, "DSTaiKhoan.txt");
                TxtFileHandler.GhiFileTaiKhoan(Path.GetFullPath(filePath), qltk.dsTaiKhoan);

                LuuTaiKhoanVaoCSDL();
            }
            catch (Exception)
            {

                throw;
            }
           
            

        }

        private void tsmiThongKe_Click(object sender, EventArgs e)
        {
            frmThongKeSach frmThongKeSach= new frmThongKeSach();
            frmThongKeSach.QuanLySach=qlSach;
            this.Hide();
            frmThongKeSach.FormClosed += FrmThongKeSach_FormClosed;
            frmThongKeSach.ShowDialog();

        }

        private void FrmThongKeSach_FormClosed(object sender, FormClosedEventArgs e)
        {
           this.Show();
        }

        private void lvMuonSach_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}

