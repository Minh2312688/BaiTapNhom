using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public  class TaiKhoan
    {
        public int MaTaiKhoan {  get; set; } 
       public string TenDangNhap {  get; set; }   
       public string MatKhau {  get; set; }
       public string HoTen { get; set; }
       public string SDT { get; set; }
        public string QuyenHan { get; set; }
        public List<DateTime> dsLanDangNhap;
        public DateTime NgayTao { get; set; }
        public bool KichHoat { get; set; }
        public DateTime this[int index]
        {
            get { return dsLanDangNhap[index]; }
            set { dsLanDangNhap[index] = value; }
        }
        public TaiKhoan()
        {
             dsLanDangNhap=new List<DateTime>();
        }
        
        public TaiKhoan(int maTaiKhoan, string tenDangNhap, string matKhau, string hoTen, string sDT, string quyenHan,bool kichHoat)
        {
            MaTaiKhoan = maTaiKhoan;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            HoTen = hoTen;
            SDT = sDT;
            QuyenHan = quyenHan;
            KichHoat = kichHoat ;
        }

        public void ResetMK()
        {
            TenDangNhap = HoTen;
            MatKhau = SDT;
        }
        public void DoiTenDangNhapVaMatKhau(string tenDN,string mk,int kieuDoi)
        {
            switch (kieuDoi)
            {
                case 0:
                    TenDangNhap = tenDN;
                    break;
                case 1:
                    MatKhau = mk;
                    break;
                case 2:
                    TenDangNhap = tenDN;
                    MatKhau = mk;
                    break;
                default:
                    break;
            }
        }

        public override string ToString()
        {
            string history = string.Join("|", dsLanDangNhap.Select(d => d.ToString("yyyy-MM-dd HH:mm:ss")));

            return $"{MaTaiKhoan}\t{TenDangNhap}\t{MatKhau}\t{HoTen}\t{SDT}\t{QuyenHan}\t{KichHoat}\t{NgayTao:yyyy-MM-dd}\t{history}";
        }
    }
}
