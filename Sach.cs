using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
    public class Sach
    {
        public int ID { get; set; }
        public string TenSach { get; set; }
        public int MaTL { get; set; }
        public DateTime NamXB { get; set; }
        public string TacGia { get; set; }
        public string NguonGoc { get; set; }
        public int Tang { get; set; }
        public int TrangThai { get; set; }
        public int MaCD { get; set; }
        public string Hinh { get; set; }

        public int GiaMua { get; set; }
        public DateTime? NgayTraSach { get; set; }
        public Sach()
        {

        }
        public Sach(int iD, string tenSach, int maTL, DateTime namXB, string tacGia, string nguonGoc, int tang,  int trangThai, int maCD, string hinh, DateTime? ngayTraSach, int giaMua)
        {
            ID = iD;
            TenSach = tenSach;
            MaTL = maTL;
            NamXB = namXB;
            TacGia = tacGia;
            NguonGoc = nguonGoc;
            Tang = tang;
            TrangThai = trangThai;
            MaCD = maCD;
            Hinh = hinh;
            NgayTraSach = ngayTraSach;
            GiaMua = giaMua;
        }
        public Sach(int iD, string tenSach, int maTL, DateTime namXB, string tacGia, string nguonGoc, int tang, int macD, DateTime? ngayTraSach,int giaMua)
        {
            ID = iD;
            TenSach = tenSach;
            MaTL = maTL;
            NamXB = namXB;
            TacGia = tacGia;
            NguonGoc = nguonGoc;
            Tang = tang;
            MaCD = macD;
            NgayTraSach = ngayTraSach;
            GiaMua=giaMua;
        }
        public Sach(int iD, string tenSach, int maTL, DateTime namXB, string tacGia, string nguonGoc, int tang, int maCD,int giaMua)
        {
            ID = iD;
            TenSach = tenSach;
            MaTL = maTL;
            NamXB = namXB;
            TacGia = tacGia;
            NguonGoc = nguonGoc;
            Tang = tang;
            MaCD = maCD;
            GiaMua = giaMua;
        }

        public void  CapNhatTrangThai(int trangThai)
        {
            TrangThai= trangThai;
        }
        public override string ToString()
        {
            return string.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}",
                ID,TenSach,MaTL,NamXB,TacGia,NguonGoc,Tang,TrangThai,MaCD,NgayTraSach,Hinh,GiaMua);
        }
    }
}
