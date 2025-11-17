using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public delegate int SoSanh(object a,object b);
    public class QuanLyMuonTraSach
    {
       public List<MuonSach> dsMuonSach;
        public QuanLyMuonTraSach()
        {
            dsMuonSach = new List<MuonSach>();
        }
        
        public void ThemMuonSach(MuonSach hoaDon)
        {
            if (TimMuonSachTheoID(hoaDon.ID)==null)
            {
                this.dsMuonSach.Add(hoaDon);
            }
        }
        public void DocTuFile(string filename)
        {
            string line;
            string[] s;
            MuonSach hd;

            using (var sr = new StreamReader(new FileStream(filename, FileMode.Open)))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    s = line.Split(',');
                    hd = new MuonSach();
                    hd.ID = int.Parse(s[0]);
                    hd.TenNguoiMuon = s[1];
                    hd.SDT = s[2];
                    hd.NgayMuon = DateTime.Parse(s[3]);
                    hd.NgayTra = DateTime.Parse(s[4]);
                    hd.NgayTraThucTe = string.IsNullOrWhiteSpace(s[5]) ? (DateTime?)null : DateTime.Parse(s[5]);
                    hd.TrangThai = int.Parse(s[6]);

                    this.ThemMuonSach(hd);
                }
            }
        }
        public MuonSach this[int index]
        {
            get { return dsMuonSach[index]; }
            set { dsMuonSach[index] = value; }
        }
        
       public  int  TaoIDMuonSach()
        {
            int ID = 1;
            if(this.dsMuonSach.Count == 0) 
            {
                return ID;
            }
            else ID = this.dsMuonSach.Max(x=>x.ID)+1;
            return ID;
        }
        public void CapNhatTrangThai(int trangThai,int ID)
        {
            foreach (var item in dsMuonSach)
            {
                if (item.ID == ID)
                item.CapNhatTrangThai(trangThai);
            }
        }
        public void SuaTrangThai(int ID,int trangThai)
        {
            foreach (var item in dsMuonSach)
            {
                if (item.ID==ID)
                {
                    item.CapNhatTrangThai(trangThai);
                }
            }
        }
        public void SuaMuonSach(MuonSach hd)
        {
            int i=this.dsMuonSach.FindIndex(x => x.ID == hd.ID);
            if (i!=-1)
            {
                this.dsMuonSach[i] = hd;
            }
            
        }
        public MuonSach TimMuonSachTheoID(int ID)
        {
            MuonSach i = this.dsMuonSach.Find(x => x.ID == ID);
            return i;
        }
        public QuanLyMuonTraSach TimMuonSachTheoNhieuDieuKien(string TenNguoiMuon, string sDT, DateTime ngayMuon, DateTime ngayTra, QuanLyMuonTraSach hd)
        {
            QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
            kq.dsMuonSach = hd.dsMuonSach.FindAll(x => x.TenNguoiMuon == TenNguoiMuon
            || (x.SDT == sDT & x.TenNguoiMuon == TenNguoiMuon)
            || (x.SDT == sDT & x.TenNguoiMuon == TenNguoiMuon &x.NgayMuon==ngayMuon)
            ||  (x.SDT == sDT & x.TenNguoiMuon == TenNguoiMuon & x.NgayMuon == ngayMuon &x.NgayTra==ngayTra));
            return kq;
        }
        public QuanLyMuonTraSach TimMSTheoTuKhoa(string chuoiTim)
        {
            QuanLyMuonTraSach kq = new QuanLyMuonTraSach();
            kq.dsMuonSach = this.dsMuonSach.FindAll(x => x.TenNguoiMuon.Contains(chuoiTim) || x.SDT.Contains(chuoiTim));
            return kq;
        }
        public void Sua(MuonSach a,SoSanh ss)
        {
            for (int i = 0;i<this.dsMuonSach.Count;i++)
            {
                if (ss(a.ID, this[i])==0)
                {
                    this[i] = a; 
                    break;

                }
            }
        }
        public bool Xoa(object a, SoSanh ss)
        {
            for (int i = 0; i < this.dsMuonSach.Count; i++)
            {
                if (ss(a, this[i]) == 0)
                {
                    dsMuonSach.Remove(this[i]);
                    return true;

                }
            }
            return false;
        }

        public List<NguoiMuon> LocDanhSachNguoiMuon()
        {

            var ketQua = this.dsMuonSach
            .GroupBy(hd => new { hd.TenNguoiMuon, hd.SDT })
            .Select(g => new NguoiMuon
            {
                Ten = g.Key.TenNguoiMuon,
                SoDienThoai = g.Key.SDT
            })
            .ToList();
            return ketQua;
        }

        public bool KiemTraCoMuonSach(int maSach)
        {
            return dsMuonSach.Any(x => x.ctm.Any(y => y.IdSach == maSach));
        }
    }
}
