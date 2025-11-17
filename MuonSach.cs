using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class MuonSach
    {
        public List<ChiTietMuon> ctm;
        public int ID { get; set; }

        public string TenNguoiMuon { get; set; }
        public string SDT { get; set; }

        public DateTime NgayMuon { get; set; }
        public DateTime NgayTra { get; set; }
        public DateTime ?NgayTraThucTe { get; set; }
         public int TrangThai { get; set; }

        public MuonSach()
        {
            ctm=new List<ChiTietMuon>();
           
        }
        
        public MuonSach(List<ChiTietMuon> ctm, int iD, string tenNguoiMuon, string sDT, DateTime ngayMuon, DateTime ngayTra, DateTime? ngayTraThucTe, int trangThai)
        {
            this.ctm = ctm;
            ID = iD;
            TenNguoiMuon = tenNguoiMuon;
            SDT = sDT;
            NgayMuon = ngayMuon;
            NgayTra = ngayTra;
            NgayTraThucTe = ngayTraThucTe;
            TrangThai = trangThai;
        }

        public MuonSach(List<ChiTietMuon> ctm, string tenNguoiMuon, string sDT, DateTime ngayTra)
        {
            this.ctm = ctm;
            TenNguoiMuon = tenNguoiMuon;
            SDT = sDT;
            NgayMuon = DateTime.Now;//Ngày mượn là ngày hiện tại
            NgayTra = ngayTra;
            TrangThai = 0;//Lúc thêm hóa đơn mới thì trạng thái đang mượn sách
        }

        public MuonSach(List<ChiTietMuon> ctm, int iD, string tenNguoiMuon, string sDT, DateTime ngayMuon, DateTime ngayTra, int trangThai)
        {
            this.ctm = ctm;
            ID = iD;
            TenNguoiMuon = tenNguoiMuon;
            SDT = sDT;
            NgayMuon = ngayMuon;
            NgayTra = ngayTra;
            TrangThai = trangThai;
        }
        
        public void ThemChiTietMuon(ChiTietMuon muon)
        {
            ctm.Add(muon);
        }
        public void CapNhatTrangThai(int trangThai)
        {
            this.TrangThai=trangThai;
        }
        



    }
}
