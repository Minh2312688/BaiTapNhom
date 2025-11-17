using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BaiTapNhom
{
	public partial class formThongTinHoaDon : Form
	{
		

		public QuanLyMuonTraSach qlhd = new QuanLyMuonTraSach();
        QuanLyMuonTraSach kq=new QuanLyMuonTraSach();
		public formThongTinHoaDon()
		{
			InitializeComponent();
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
        void ThemMuonSach(MuonSach hd)
		{
            ListViewItem lvi = new ListViewItem(hd.ID.ToString());
            lvi.SubItems.Add(hd.TenNguoiMuon);
            lvi.SubItems.Add(hd.SDT);
            lvi.SubItems.Add(hd.NgayMuon.ToString("dd/MM/yyyy HH:mm:ss"));
            lvi.SubItems.Add(hd.NgayTra.ToString("dd/MM/yyyy HH:mm:ss"));

            if (hd.TrangThai == 0 && DateTime.Now > hd.NgayTra)
            {
                lvi.SubItems.Add("Quá hạn");
                lvi.UseItemStyleForSubItems = true;
                lvi.BackColor = Color.Yellow;
            }
            else
                lvi.SubItems.Add(hd.NgayTraThucTe?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Không có");
            if (hd.TrangThai == 0)
            {
                lvi.SubItems.Add("Đang mượn sách");

            }
            else
            {
               lvi.SubItems.Add("Đã trả sách ");
            }
            lvi.Tag=hd;
            this.lvMuonSach.Items.Add(lvi);
        }
        MuonSach GetMuonSachLV(ListViewItem lvi)
        {
            MuonSach hd = new MuonSach();

            // Giả sử các chỉ số SubItem đúng theo thứ tự bạn đã thêm ở hàm ThemHoaDon
            hd.ID = int.Parse(lvi.SubItems[0].Text);
            hd.TenNguoiMuon = lvi.SubItems[1].Text;
            hd.SDT = lvi.SubItems[2].Text;

            // Ngày mượn
            hd.NgayMuon = DateTime.Parse(lvi.SubItems[3].Text);

            // Ngày trả (có thể trống nếu chưa trả)
            if (!string.IsNullOrWhiteSpace(lvi.SubItems[4].Text))
                hd.NgayTra = DateTime.Parse(lvi.SubItems[4].Text);

            // Ngày trả thực tế (có thể rỗng)
            if (!string.IsNullOrWhiteSpace(lvi.SubItems[5].Text))
                hd.NgayTraThucTe = DateTime.Parse(lvi.SubItems[5].Text);
            else
                hd.NgayTraThucTe = DateTime.Now; // Hoặc một giá trị mặc định

            // Tiền
            

            // Trạng thái
            string trangThaiText = lvi.SubItems[8].Text;
            if (trangThaiText == "Chưa thanh toán")
                hd.TrangThai = 0;
            else if (trangThaiText == "Đã thanh toán tiền mượn")
                hd.TrangThai = 1;
            else
                hd.TrangThai = 2;

            return hd;
        }
        private void HienThiLenListView(QuanLyMuonTraSach ql)
		{
			lvMuonSach.Items.Clear();

			foreach (MuonSach hd in ql.dsMuonSach)
			{
				ThemMuonSach(hd);




			}
            DieuChinhDoRongCotLvMuonSach();

		}

		private void formThongTinHoaDon_Load(object sender, EventArgs e)
		{
            kq = qlhd;
			HienThiLenListView(qlhd);
		}

		

		

		

		private void btnLoc_Click(object sender, EventArgs e)
		{
			DateTime ngayMuonLoc = dtpNgayM.Value;
			DateTime ngayTraLoc = dtpNgayT.Value;

            // Duyệt từng hóa đơn trong danh sách gốc
            kq.dsMuonSach=kq.dsMuonSach.FindAll(hd => hd.NgayMuon >= ngayMuonLoc && hd.NgayTra <= ngayTraLoc);


            // Hiển thị danh sách đã lọc lên ListView
            if (kq.dsMuonSach.Count > 0)
            {
                HienThiLenListView(kq);
            }


            

		}




		private void btnTim_Click(object sender, EventArgs e)
		{
			string tuKhoa = txtTim.Text.Trim();
			kq = qlhd.TimMSTheoTuKhoa(tuKhoa);
            if (kq.dsMuonSach.Count>0)
            {
                HienThiLenListView(kq);
            }
			
		}

		


		private void SapXepHoaDon<TKey>(Func<MuonSach, TKey> keySelector, bool tangDan = true)
		{

            // Tao mot danh sach moi de luu ket qua da sap xep

            // Neu tangDan = true thi sap xep tang dan
            if (tangDan)
			{
				qlhd.dsMuonSach=qlhd.dsMuonSach.OrderBy(keySelector).ToList();
			}
			// Nguoc lai neu tangDan = false thi sap xep giam dan
			else
			{
			qlhd.dsMuonSach=qlhd.dsMuonSach.OrderByDescending(keySelector).ToList();
			}
			// Goi lai ham hien thi co san
			HienThiLenListView(qlhd);


		}

       
        int SoSanhTheoMaHD(object a, object b)
        {
            MuonSach hd = (MuonSach)b;
            return hd.ID.CompareTo(a);
        }
        private void xoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lvMuonSach.SelectedItems.Count>0)
            {
                foreach (ListViewItem item in lvMuonSach.Items)
                {

                    bool ketQua = qlhd.Xoa(int.Parse(item.SubItems[0].Text), SoSanhTheoMaHD);
                    if (ketQua)
                    {
                        MessageBox.Show("Đã xóa hóa đơn có ID = " + item.SubItems[0].Text);
                        HienThiLenListView(qlhd); // Hiển thị lại danh sách sau khi xóa
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn cần xóa!");
                    }
                }
            }
           
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
            }
        }
       
       

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();    
        }
        

        private void tsmiSapTangTen_Click(object sender, EventArgs e)
        {
            SapXepHoaDon(hd => hd.TenNguoiMuon, true);
        }

        private void tsmiSapGiamTen_Click(object sender, EventArgs e)
        {
            SapXepHoaDon(hd => hd.TenNguoiMuon, false);

        }


        

        
      
        
        private void resetDanhSáchHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
            HienThiLenListView(qlhd);
        }

        private void txtTim_MouseHover(object sender, EventArgs e)
        {
            // Tính kích thước nội dung hiển thị
            Size textSize = TextRenderer.MeasureText(txtTim.Text, txtTim.Font);

            if (textSize.Width > txtTim.ClientSize.Width)
            {
                ttGoiY.SetToolTip(txtTim, txtTim.Text);
            }
            else
            {
                ttGoiY.SetToolTip(txtTim,"Nhập số điện thoại hoặc tên" ); 
            }
        }

        private void theoTổngTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tsmiSapTangTT_Click(object sender, EventArgs e)
        {
            SapXepHoaDon(hd => hd.NgayMuon, true);

        }

        private void tsmiSapGiamTT_Click(object sender, EventArgs e)
        {
            SapXepHoaDon(hd => hd.NgayMuon, false);

        }

        private void tsmiXemChiTietSachMuon_Click(object sender, EventArgs e)
        {
            if (lvMuonSach.SelectedItems.Count == 0) return;
            frmChiTietSachMuon frm=new frmChiTietSachMuon();
            MuonSach ms =lvMuonSach.SelectedItems[0].Tag as MuonSach;
            frm.ChiTietMuons = ms.ctm;
            frm.FormClosed += Frm_FormClosed;
            this.Hide();
            frm.ShowDialog();

        }

        private void Frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
                }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTim.Text.Trim();
            kq = qlhd.TimMSTheoTuKhoa(tuKhoa);
            if (kq.dsMuonSach.Count > 0)
            {
                HienThiLenListView(kq);
            }
        }
    }
}
