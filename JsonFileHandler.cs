using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BaiTapNhom
{
    internal class JsonFileHandler : IFileHandler
    {
        public List<MuonSach> DocFileMuonSach(string path)
        {
            List<MuonSach> ds=new List<MuonSach>();
            // Đọc toàn bộ nội dung file
            StreamReader r = new StreamReader(path);
            string json = r.ReadToEnd();

            // Chuyển chuỗi JSON thành đối tượng JObject
            var obj = (JObject)JsonConvert.DeserializeObject(json);

            // Lấy mảng "sach"
            var sachArray = obj["hoadon"].Children();

            // Duyệt từng phần tử trong mảng
            foreach (var item in sachArray)
            {
                MuonSach hd = new MuonSach();

                hd.ID = item["ID"].Value<int>();
                hd.TenNguoiMuon = item["TenNguoiMuon"].Value<string>();
                hd.SDT = item["SDT"].Value<string>();
                hd.NgayMuon  = item["NgayMuon"].Value<DateTime>();
                hd.NgayTra = item["NgayTra"].Value<DateTime>();

                hd.TrangThai = item["TrangThai"].Value<int>();

            

                // Ngày có thể null hoặc rỗng
                string ngayTraThucSu = item["NgayTraThucTe"]?.Value<string>();
                if (!string.IsNullOrWhiteSpace(ngayTraThucSu))
                {
                    if (DateTime.TryParse(ngayTraThucSu, out DateTime ngay))
                        hd.NgayTraThucTe = ngay;
                }
                else
                {
                    hd.NgayTraThucTe = null;
                }
                List<ChiTietMuon> ctm= item["ctm"].ToObject<List<ChiTietMuon>>();
                foreach (var ct in ctm)
                {
                    ct.MaMuon = hd.ID;
                }
                hd.ctm = ctm;
                // Thêm vào danh sách
                ds.Add(hd);
            }
            return ds;
        }

        public List<Sach> DocFileSach(string path)
        {
            // Khai báo danh sách lưu trữ
            List<Sach> list = new List<Sach>();

            // Đọc toàn bộ nội dung file
            StreamReader r = new StreamReader(path);
            string json = r.ReadToEnd();

            // Chuyển chuỗi JSON thành đối tượng JObject
            var obj = (JObject)JsonConvert.DeserializeObject(json);

            // Lấy mảng "sach"
            var sachArray = obj["sach"].Children();

            // Duyệt từng phần tử trong mảng
            foreach (var item in sachArray)
            {
                Sach s = new Sach();

                s.ID = item["ID"].Value<int>();
                s.TenSach = item["TenSach"].Value<string>();
                s.MaTL = item["MaTL"].Value<int>();
                s.NamXB = item["NamXB"].Value<DateTime>();
                s.TacGia = item["TacGia"].Value<string>();
                s.NguonGoc = item["NguonGoc"].Value<string>();
                s.Tang = item["Tang"].Value<int>();
                s.TrangThai = item["TrangThai"].Value<int>();
                s.MaCD = item["MaCD"].Value<int>();
                s.TrangThai =  item["TrangThai"].Value<int>();
                s.GiaMua = item["GiaMua"].Value<int>();

                // Ngày có thể null hoặc rỗng
                string ngayTraStr = item["NgayTraSach"]?.Value<string>();
                if (!string.IsNullOrWhiteSpace(ngayTraStr))
                {
                    if (DateTime.TryParse(ngayTraStr, out DateTime ngay))
                        s.NgayTraSach = ngay;
                }
                else
                {
                    s.NgayTraSach = null;
                }

                // Thêm vào danh sách
                list.Add(s);
            }
            return list;


        }

        public void GhiFileMuonSach(string path, List<MuonSach> ds)
        {
            // Tạo object bao bọc với key "sinhvien"
            var data = new { hoadon = ds };

            // Serialize toàn bộ object
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            // Ghi vào file
            File.WriteAllText(path, json);
        }

        public void GhiFileSach(string path, List<Sach> ds)
        {
            // Tạo object bao bọc với key "sach"
            var data = new { sach = ds };

            // Serialize toàn bộ object
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            // Ghi vào file
            File.WriteAllText(path, json);
        }
    }
}
