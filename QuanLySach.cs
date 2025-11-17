using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public  class QuanLySach
    {
        public List<Sach> ds;
       
        public QuanLySach()
        {
            ds = new List<Sach>();
        }
        public Sach this[int index]
        {
            get { return this[index]; }
            set { this[index] = value; }
        }
        public void Them1sach(Sach sach)
        {
            this.ds.Add(sach);
        }

        public void SuaSach(Sach sach)
        {
            int index=this.ds.FindIndex(x=>x.ID==sach.ID);
           this.ds[index]=sach;
        }
        public void XoaSach(int ma)
        {
          Sach sach = ds.Find(x=>x.ID==ma);
            ds.Remove(sach);
        }
        public int TaoIDSach()
        {
            int ID = 1;
            if (ds.Count == 0)
            {
                return ID;
            }
            else ID=ds.Max(x => x.ID)+1;
            return ID;


        }
        public void NhapCD()
        {
            Them1sach(new Sach(1, "Đắc Nhân Tâm", 1, new DateTime(2020, 1, 1), "Dale Carnegie", "Sở hữu cá nhân", 1, 1, 20000));
            Them1sach(new Sach(2, "Tuổi Trẻ Đáng Giá Bao Nhiêu", 2, new DateTime(2018, 1, 1), "Rosie Nguyễn", "Sở hữu cá nhân", 3, 4, 30000));
            Them1sach(new Sach(3, "Harry Potter và Hòn đá Phù thủy", 3, new DateTime(2003, 1, 1), "J.K. Rowling", "Sở hữu cá nhân", 2, 7, 462649));
            Them1sach(new Sach(4, "Lược sử thời gian", 4, new DateTime(2005, 1, 1), "Stephen Hawking", "Sở hữu cá nhân", 2, 8, 20000));
            Them1sach(new Sach(5, "Nhà Giả Kim", 5, new DateTime(2010, 1, 1), "Paulo Coelho", "Sở hữu cá nhân", 1, 1, 40000));
            Them1sach(new Sach(6, "Không Gia Đình", 6, new DateTime(2008, 1, 1), "Hector Malot", "Sở hữu cá nhân", 1, 15, 20000));
            Them1sach(new Sach(7, "Bí mật của Phan Thiên Ân", 7, new DateTime(2021, 1, 1), "Og Mandino", "Sở hữu cá nhân", 1, 13, 20000));
            Them1sach(new Sach(8, "Mắt Biếc", 3, new DateTime(2002, 1, 1), "Nguyễn Nhật Ánh", "Sở hữu cá nhân", 1, 14, 20000));
            Them1sach(new Sach(9, "Totto-chan bên cửa sổ", 8, new DateTime(2006, 1, 1), "Tetsuko Kuroyanagi", "Sở hữu cá nhân", 2, 17, 20000));
            Them1sach(new Sach(10, "Chiến binh cầu vồng", 8, new DateTime(2012, 1, 1), "Andrea Hirata", "Sở hữu cá nhân", 1, 10, 20000));
            Them1sach(new Sach(11, "Đồi gió hú", 3, new DateTime(1998, 1, 1), "Emily Brontë", "Sở hữu cá nhân", 1, 1, 62000));
            Them1sach(new Sach(12, "Thép đã tôi thế đấy", 8, new DateTime(2001, 1, 1), "Nikolai A. Ostrovsky", "Sở hữu cá nhân", 2, 11, 20000));
            Them1sach(new Sach(13, "Sapiens: Lược sử loài người", 4, new DateTime(2015, 1, 1), "Yuval Noah Harari", "Sở hữu cá nhân", 1, 9, 30000));
            Them1sach(new Sach(14, "1984", 9, new DateTime(1949, 1, 1), "George Orwell", "Sở hữu cá nhân", 2, 7, 100000));
            Them1sach(new Sach(15, "Cuộc cách mạng một cọng rơm", 10, new DateTime(2009, 1, 1), "Masanobu Fukuoka", "Sở hữu cá nhân", 1, 22, 20000));
            Them1sach(new Sach(16, "Tôi thấy hoa vàng trên cỏ xanh", 3, new DateTime(2010, 1, 1), "Nguyễn Nhật Ánh", "Sở hữu cá nhân", 2, 24, 45000));
            Them1sach(new Sach(17, "Dế Mèn phiêu lưu ký", 11, new DateTime(1996, 1, 1), "Tô Hoài", "Sở hữu cá nhân", 1, 23, 20000));
            Them1sach(new Sach(18, "Chiến tranh và hòa bình", 3, new DateTime(1869, 1, 1), "Lev Tolstoy", "Sở hữu cá nhân", 2, 9, 50000));
            Them1sach(new Sach(19, "Con đường thoát hạn", 12, new DateTime(2023, 1, 1), "Tony Buổi Sáng", "Sở hữu cá nhân", 2, 26, 20000));
            Them1sach(new Sach(19, "Doraemon", 12, new DateTime(2025, 10, 6), "Tony Buổi Sáng", "Minh", 1, 26, 35000));
            Them1sach(new Sach(20, "Bảy thói quen của người thành đạt", 13, new DateTime(2011, 1, 1), "Stephen R. Covey", "Sở hữu cá nhân", 2, 1,new DateTime(2025,11,25), 20000));




        }
        public Sach TimSachTheoID(int ID)
        {
            return  this.ds.Find(x => x.ID == ID);
        }
        public void CapNhatTrangThai(int trangThai,int ID) 
        { 
            foreach (Sach sach in this.ds)
            {
                if(sach.ID == ID)
                sach.CapNhatTrangThai(trangThai);
            }    
        }
        
        public QuanLySach TimSachTheoTuKhoa(string x)
        {
            QuanLySach kq= new QuanLySach();
            foreach (Sach item in ds )
            {
                if(item.TenSach.Contains(x)   
                    ||item.TacGia.Contains(x)
                    ||item.NamXB.ToString().Contains(x))
                    kq.Them1sach(item);
            }
           
            return kq;
        }

        public Sach TimSachTheoID(QuanLySach danhsach, string x)
        {
            Sach kq = new Sach();
           kq= danhsach.ds.Find(y=>y.ID.Equals(x));

            return kq;
        }

        public List<Sach> TimDSSachTheoPhanLoai(int ma,int phanLoai)
        {
            
            if (phanLoai==0)//theo chủ đề
            {
                return this.ds.FindAll(x => x.MaCD == ma);

            }
            else
            {
                if (phanLoai==1)
                {
                    return this.ds.FindAll(x => x.MaTL == ma);

                }

            }
            

            return this.ds.FindAll(x => x.Tang == ma);


        }
        public int DemSachTheoPhanLoai(int ma, int phanLoai)
        {

            if (phanLoai == 0)//theo chủ đề
            {
                return this.ds.Count(x => x.MaCD == ma);

            }
            else
            {
                if (phanLoai == 1)
                {
                    return this.ds.Count(x => x.MaTL == ma);

                }

            }


            return this.ds.Count(x => x.Tang == ma);


        }

        public bool KiemTraSachThuocPhanLoai(int loai,int ma )
        {
            switch (loai)
            {
                case 0:
                    return ds.Any(x=>x.MaCD == ma);
                case 1:
                    return ds.Any(x => x.MaTL == ma);

                case 2:
                    return ds.Any(x => x.Tang == ma);
                default:
                    break;
            }
            return false;
        }


        public Dictionary<string, int> ThongKeTheoTrangThai()
        {
            int slDaTra=ds.Count(x=>x.NgayTraSach!=null &&x.TrangThai==1);
            int slChuaTra = ds.Count(x => x.NgayTraSach != null && x.TrangThai == 0);
            int slDaMuon = ds.Count(x => x.NgayTraSach == null && x.TrangThai == 1);
            int slSanCo = ds.Count(x => x.NgayTraSach == null && x.TrangThai == 0);
            int slMat = ds.Count(x => x.NgayTraSach == null && x.TrangThai == 2);

            var result = new Dictionary<string, int>
    {
        { "Đã trả", slDaTra},
        { "Chưa trả", slChuaTra },
        { "Đã được mượn", slDaMuon },
        { "Sẵn có", slSanCo },
        { "Mất", slMat },


    };
            return result;
            
        }

    }
}
