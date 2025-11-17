using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class ChiTietMuon

    {
        public int MaMuon { get; set; }
        public int IdSach {  get; set; }
        public string TenSach { get; set; }

        public int TrangThai { get; set; }

        public ChiTietMuon  () { }
        public ChiTietMuon(int idSach, string tenSach)
        {
            IdSach = idSach;
            TenSach = tenSach;
            TrangThai = 0;//Khi thêm chi tiết mượn thì luôn luôn là đang mượn =1
        }

        public ChiTietMuon(int maHD,int idSach, string tenSach)
        {
            this.MaMuon = maHD;
            IdSach = idSach;
            TenSach = tenSach;
            TrangThai = 0;//Khi thêm chi tiết mượn thì luôn luôn là đang mượn =1
        }
        public void CapNhatTrangThai(int trangThai)
        {
            this.TrangThai= trangThai;
        }
        public override string ToString()
        {
            return base.ToString();
        }


    }
}
