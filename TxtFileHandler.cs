using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    internal class TxtFileHandler : IFileHandler
    {
        public List<MuonSach> DocFileMuonSach(string path)
        {

            List<MuonSach> ds = new List<MuonSach>();

            foreach (var rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Xác định phần chi tiết [[...]]
                int idxChiTiet = line.IndexOf("[[");
                if (idxChiTiet < 0) continue;

                string infoPart = line.Substring(0, idxChiTiet).Trim();
                string chiTietPart = line.Substring(idxChiTiet).Trim();

                // Phần thông tin hóa đơn
                string[] parts = infoPart.Split(',');

                // Format: ID, TenNguoiMuon, SDT, NgayMuon, NgayTra, NgayTraThucTe, chiTiet
                if (parts.Length < 6) continue;

                // Parse ngày
                DateTime ngayMuon = DateTime.ParseExact(parts[3].Trim(), "yyyy-MM-dd", null);
                DateTime ngayTra = DateTime.ParseExact(parts[4].Trim(), "yyyy-MM-dd", null);
                DateTime? ngayTraThucTe = parts[5].Trim() == "null"
                    ? (DateTime?)null
                    : DateTime.ParseExact(parts[5].Trim(), "yyyy-MM-dd", null);

                // Tạo đối tượng hóa đơn (phiếu mượn)
                MuonSach hd = new MuonSach
                {
                    ID = int.Parse(parts[0].Trim()),
                    TenNguoiMuon = parts[1].Trim().Trim('"'),
                    SDT = parts[2].Trim().Trim('"'),
                    NgayMuon = ngayMuon,
                    NgayTra = ngayTra,
                    NgayTraThucTe = ngayTraThucTe,
                    ctm = new List<ChiTietMuon>()
                };

                // Xử lý phần chi tiết [[id,"ten",trangthai],[id,"ten",trangthai],...]
                string chiTietClean = chiTietPart.Trim('[', ']');
                string[] chiTietItems = chiTietClean.Split(new string[] { "],[" }, StringSplitOptions.None);

                foreach (var item in chiTietItems)
                {
                    string[] c = item.Split(',');
                    if (c.Length < 3) continue;

                    ChiTietMuon ct = new ChiTietMuon
                    {
                        MaMuon = hd.ID,
                        IdSach = int.Parse(c[0].Trim()),
                        TenSach = c[1].Trim().Trim('"'),
                        TrangThai = int.Parse(c[2].Trim())
                    };
                    hd.ctm.Add(ct);
                }

                ds.Add(hd);
                
            }

            return ds;
        }

        public List<Sach> DocFileSach(string path)
        {
            List<Sach> ds= new List<Sach>();
            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Tách dữ liệu theo tab
                    string[] s = line.Split(',');

                    Sach sach = new Sach()
                    {
                        ID = int.Parse(s[0]),
                        TenSach = s[1],
                        MaTL = int.Parse(s[2]),
                        NamXB = DateTime.Parse(s[3]),
                        TacGia = s[4],
                        NguonGoc = s[5],
                        Tang = int.Parse(s[6]),
                        TrangThai = int.Parse(s[7]),
                        MaCD = int.Parse(s[8]),
                        NgayTraSach = string.IsNullOrWhiteSpace(s[9]) ? (DateTime?)null : DateTime.Parse(s[9]),
                        Hinh = s[10],
                        GiaMua = int.Parse(s[11]),

                    };

                    ds.Add(sach);
                }

            }
            return ds;

        }
        public List<ChuDe> DocFileChuDe(string path)
        {
            List<ChuDe> ds = new List<ChuDe>();
            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Tách dữ liệu theo tab
                    string[] s = line.Split('\t');

                    ChuDe cd = new ChuDe()
                    {
                        MaCD   = int.Parse(s[0]),
                        Ten = s[1],
                        MoTa = s[2],
                        
                    };

                    ds.Add(cd);
                }

            }
            return ds;

        }

        public List<TheLoai> DocFileTheLoai(string path)
        {
            List<TheLoai> ds = new List<TheLoai>();
            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Tách dữ liệu theo tab
                    string[] s = line.Split('\t');

                    TheLoai tl = new TheLoai()
                    {
                        MaTL = int.Parse(s[0]),
                        TenTL = s[1],
                        MoTa = s[2],

                    };

                    ds.Add(tl);
                }

            }
            return ds;

        }

        public List<Tang> DocFileTang(string path)
        {
            List<Tang> ds = new List<Tang>();
            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Tách dữ liệu theo tab
                    string[] s = line.Split('\t');

                    Tang t = new Tang()
                    {
                        SoTang = int.Parse(s[0]),
                        TenTang = s[1],
                        

                    };

                    ds.Add(t);
                }

            }
            return ds;

        }

        public static List<TaiKhoan> DocFileTaiKhoan(string path)
        {
            List<TaiKhoan> ds = new List<TaiKhoan>();

            if (!File.Exists(path))
                return ds;

            foreach (string line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('\t');

                // các trường chính
                int ma = int.Parse(parts[0]);
                string tenDN = parts[1];
                string mk = parts[2];
                string hoTen = parts[3];
                string sdt = parts[4];
                string quyen = parts[5];
                bool kichHoat = bool.Parse(parts[6]);
                DateTime ngayTao = DateTime.Parse(parts[7]);

                // lịch sử đăng nhập
                List<DateTime> history = new List<DateTime>();
                if (parts.Length > 8 && !string.IsNullOrWhiteSpace(parts[8]))
                {
                    string[] times = parts[8].Split('|');
                    foreach (var t in times)
                    {
                        if (DateTime.TryParse(t, out DateTime dt))
                            history.Add(dt);
                    }
                }

                ds.Add(new TaiKhoan
                {
                    MaTaiKhoan = ma,
                    TenDangNhap = tenDN,
                    MatKhau = mk,
                    HoTen = hoTen,
                    SDT = sdt,
                    QuyenHan = quyen,
                    KichHoat = kichHoat,
                    NgayTao = ngayTao,
                    dsLanDangNhap = history
                });
            }
            return ds;
        }

        public static void GhiFileTaiKhoan(string path, List<TaiKhoan> ds)
        {
            using (StreamWriter sw = new StreamWriter(path, false))
            {
                foreach (var tk in ds)
                {
                    sw.WriteLine(tk.ToString());
                }
            }
        }
        public void GhiFileMuonSach(string path, List<MuonSach> ds)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (var hd in ds)
                {
                    // Biến danh sách chi tiết mượn (ctm) thành chuỗi
                    // Dạng [[IdSach,"TenSach",TrangThai], [IdSach,"TenSach",TrangThai], ...]
                    string chiTietStr = "[[" + string.Join("],[", hd.ctm.Select(c =>
                        $"{c.IdSach},\"{c.TenSach}\",{c.TrangThai}")) + "]]";

                    // Nếu ngày trả thực tế của hóa đơn null → ghi là "null"
                    string ngayTraThucTeStr = hd.NgayTraThucTe.HasValue
                        ? hd.NgayTraThucTe.Value.ToString("yyyy-MM-dd")
                        : "null";

                    // Gộp dữ liệu của hóa đơn
                    string line =
                        $"{hd.ID}," +
                        $"\"{hd.TenNguoiMuon}\"," +
                        $"\"{hd.SDT}\"," +
                        $"{hd.NgayMuon:yyyy-MM-dd}," +
                        $"{hd.NgayTra:yyyy-MM-dd}," +
                        $"{ngayTraThucTeStr}," +
                        $"{chiTietStr}";

                    sw.WriteLine(line);
                }
            }
        }

        public void GhiFileSach(string path, List<Sach> ds)
        {
            string contend = "";
            for (int i = 0; i < ds.Count-1; i++)
            {
                contend+= ds[i].ToString()+"\n";
            }
            contend+= ds[ds.Count-1].ToString();
            File.WriteAllText(path, contend);
        }
        public void GhiFileChuDe(string path, List<ChuDe> ds)
        {
            string contend = "";
            for (int i = 0; i < ds.Count - 1; i++)
            {
                contend += ds[i].ToString() + "\n";
            }
            contend += ds[ds.Count - 1].ToString();
            File.WriteAllText(path, contend);
        }

        public void GhiFileTheLoai(string path, List<TheLoai> ds)
        {
            string contend = "";
            for (int i = 0; i < ds.Count - 1; i++)
            {
                contend += ds[i].ToString() + "\n";
            }
            contend += ds[ds.Count - 1].ToString();
            File.WriteAllText(path, contend);
        }
        public void GhiFileTang(string path, List<Tang> ds)
        {
            string contend = "";
            for (int i = 0; i < ds.Count - 1; i++)
            {
                contend += ds[i].ToString() + "\n";
            }
            contend += ds[ds.Count - 1].ToString();
            File.WriteAllText(path, contend);
        }

        
    }
}
