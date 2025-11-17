using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class QuanLyTaiKhoan
    {
        public List<TaiKhoan> dsTaiKhoan;

        public QuanLyTaiKhoan()
        {
            dsTaiKhoan = new List<TaiKhoan>();
            TaiKhoan tk = new TaiKhoan();
            tk.HoTen = "Dương Văn Minh";
            tk.SDT = "0352183984";
            tk.TenDangNhap = "Admin";
            tk.MatKhau = "Admin";
            tk.QuyenHan = "Admin";
            tk.KichHoat = true;
            ThemTaiKhoan(tk);
        }

        public TaiKhoan this[int index]
        {
            get { return dsTaiKhoan[index]; }
            set { dsTaiKhoan[index] = value; }
        }
        public int TaoIDTaiKhoan()
        {
            int ID = 1;
            if (dsTaiKhoan.Count == 0)
            {
                return ID;
            }
            else
            {
                ID = dsTaiKhoan.Max(x => x.MaTaiKhoan) + 1;

            }
            return ID;
        }
        public void NhapCD()
        {
            ThemTaiKhoan(new TaiKhoan
            {
                TenDangNhap = "user1",
                MatKhau = "pass1",
                HoTen = "Nguyễn Văn A",
                SDT = "0912345678",
                QuyenHan = "User",
                dsLanDangNhap = new List<DateTime> { DateTime.Now },
                KichHoat = true,

            });
            ThemTaiKhoan(new TaiKhoan
            {
                TenDangNhap = "tranthib",
                MatKhau = "abc@123",
                HoTen = "Trần Thị B",
                SDT = "0912345678",
                QuyenHan = "User",
                KichHoat = true,
                dsLanDangNhap = new List<DateTime>
                {
                    DateTime.Parse("2025-08-25"),
                    DateTime.Parse("2025-09-10")
                } });
            ThemTaiKhoan(new TaiKhoan
            {
                TenDangNhap = "leminhc",
                MatKhau = "leminh2025",
                HoTen = "Lê Minh C",
                SDT = "0923456789",
                QuyenHan = "User",
                KichHoat = true,
                dsLanDangNhap = new List<DateTime>
             {
                 DateTime.Parse("2025-09-05"),
                 DateTime.Parse("2025-09-17")
             }
            });
            ThemTaiKhoan(new TaiKhoan
            {
                TenDangNhap = "phamthid",
                MatKhau = "pass@456",
                HoTen = "Phạm Thị D",
                SDT = "0934567890",
                QuyenHan = "User",
                KichHoat = true,
                dsLanDangNhap = new List<DateTime>
                {
                    DateTime.Parse("2025-09-12"),
                    DateTime.Parse("2025-09-18")
                }
            });
            ThemTaiKhoan(new TaiKhoan
            {
                TenDangNhap = "hoangvanh",
                MatKhau = "hoang123",
                HoTen = "Hoàng Văn H",
                SDT = "0945678901",
                QuyenHan = "User",
                KichHoat = true,
                dsLanDangNhap = new List<DateTime>
                     {
                         DateTime.Parse("2025-09-01"),
                         DateTime.Parse("2025-09-19")
                     }
            });

        }
        public void ThemTaiKhoan(TaiKhoan taiKhoan)
        {
            taiKhoan.MaTaiKhoan = TaoIDTaiKhoan();
            dsTaiKhoan.Add(taiKhoan);
        }
        public QuanLyTaiKhoan TimTheoTuKhoa(string chuoitim)
        {
            QuanLyTaiKhoan kq = new QuanLyTaiKhoan();
            for (int i = 0; i < dsTaiKhoan.Count; i++)
            {
                if (this[i].HoTen.Contains(chuoitim)
                    || this[i].SDT.Contains(chuoitim)
                    || this[i].TenDangNhap.Contains(chuoitim))
                {
                    kq.ThemTaiKhoan(this[i]);
                }
            }
            return kq;

        }

        public TaiKhoan TimTKDN(string chuoiTim1, string chuoiTim2, SoSanh ss1, SoSanh ss2)
        {
            TaiKhoan tk = new TaiKhoan();

            for (int i = 0; i < dsTaiKhoan.Count; i++)
            {
                if (ss1(chuoiTim1, this[i]) == 0 && ss2(chuoiTim2, this[i]) == 0 && this[i].KichHoat == true)
                {
                    this[i].dsLanDangNhap.Add(DateTime.Now);
                    tk = this[i];
                    return tk;
                }
            }
            return null;

        }
        public TaiKhoan TimTKDeKhoiPhuc(string hoten, string tenDN, string SDT)
        {
            TaiKhoan tk = new TaiKhoan();

            tk = dsTaiKhoan.Find(x => x.HoTen == hoten && x.TenDangNhap == tenDN && x.SDT == SDT);
            return tk;

        }
        public void Sua(TaiKhoan tk)
        {
            int index = dsTaiKhoan.FindIndex(x => x.MaTaiKhoan == tk.MaTaiKhoan);
            dsTaiKhoan[index] = tk;
        }
        public void Xoa(int ma)
        {
            int index = dsTaiKhoan.FindIndex(x => x.MaTaiKhoan == ma);
            dsTaiKhoan[index].KichHoat = false;
        }

        public void KichHoat(int ma, bool kichHoat)
        {
            int index = dsTaiKhoan.FindIndex(x => x.MaTaiKhoan == ma);
            dsTaiKhoan[index].KichHoat = kichHoat;
        }
        public void SapXep(SoSanh ss)
        {
            for (int i = 0; i < dsTaiKhoan.Count - 1; i++)
            {
                for (int j = i + 1; j < dsTaiKhoan.Count; j++)
                {
                    if (ss(this[j], this[i]) == 1)
                    {
                        TaiKhoan tmp = this[i];
                        this[i] = this[j];
                        this[j] = tmp;
                    }
                }

            }
        }

        public void ThemDangNhap(int maTK,DateTime lanDangNhap)
        {
            int index = dsTaiKhoan.FindIndex(x => x.MaTaiKhoan == maTK);
            dsTaiKhoan[index].dsLanDangNhap.Add(lanDangNhap);

        }
    }
}
