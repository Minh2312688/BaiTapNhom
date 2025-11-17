using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace BaiTapNhom
{
    public class XMLFileHandler : IFileHandler
    {
        public List<MuonSach> DocFileMuonSach(string path)
        {
            List<MuonSach> ds = new List<MuonSach>();
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(path);

            var nodeList = xmlDoc.DocumentElement.SelectNodes("/ArrayOfMuonSach/MuonSach");
            foreach (XmlNode node in nodeList)
            {
                int ID = Convert.ToInt32(node.SelectSingleNode("ID").InnerText);
                var tenNguoiMuon = node.SelectSingleNode("TenNguoiMuon").InnerText;
                var sDT = node.SelectSingleNode("SDT").InnerText;
                DateTime ngayMuon = Convert.ToDateTime(node.SelectSingleNode("NgayMuon").InnerText);
                DateTime ngayTra = Convert.ToDateTime(node.SelectSingleNode("NgayTra").InnerText);
                int TrangThai = Convert.ToInt32(node.SelectSingleNode("TrangThai").InnerText);

                DateTime? ngayTraThucTe = null;
                var ngayTraThucTeNode = node.SelectSingleNode("NgayTraThucTe");
                if (ngayTraThucTeNode != null && ngayTraThucTeNode.Attributes["xsi:nil"]?.Value != "true")
                {
                    ngayTraThucTe = Convert.ToDateTime(ngayTraThucTeNode.InnerText);
                }
              

                MuonSach hd = new MuonSach();
                hd.ID = ID;
                hd.SDT = sDT;
                hd.TenNguoiMuon = tenNguoiMuon;
                hd.NgayMuon = ngayMuon;
                hd.NgayTra = ngayTra;
                hd.TrangThai = TrangThai;
                hd.NgayTraThucTe = ngayTraThucTe;
                hd.ctm = new List<ChiTietMuon>();
                
                var nodeCTM = node.SelectNodes("ctm/ChiTietMuon");
                foreach (XmlNode node2 in nodeCTM)
                {
                    int IDCT = Convert.ToInt32(node2.SelectSingleNode("IdSach").InnerText);
                    var tenSach = node2.SelectSingleNode("TenSach").InnerText;
                    int TrangThaiCT = Convert.ToInt32(node2.SelectSingleNode("TrangThai").InnerText);

                    ChiTietMuon ctm = new ChiTietMuon();
                    ctm.MaMuon=hd.ID;
                    ctm.IdSach = IDCT;
                    ctm.TenSach = tenSach;
                    ctm.TrangThai = TrangThaiCT;

                    hd.ctm.Add(ctm);
                }

                ds.Add(hd);
            }
            return ds;

        }

        public List<Sach> DocFileSach(string path)
        {
            List<Sach> ds = new List<Sach>();
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(path);

            var nodeList = xmlDoc.DocumentElement.SelectNodes("/ArrayOfSach/Sach");
            foreach (XmlNode node in nodeList)
            {
                int ID= Convert.ToInt32(  node.SelectSingleNode("ID").InnerText);
                var TenSach= node.SelectSingleNode("TenSach").InnerText;
                int TheLoai =int.Parse( node.SelectSingleNode("MaTL").InnerText);
                var NamXB = DateTime.Parse(node.SelectSingleNode("NamXB").InnerText);
                var TacGia = node.SelectSingleNode("TacGia").InnerText;
                var NguonGoc = node.SelectSingleNode("NguonGoc").InnerText;
                int GiaMua = Convert.ToInt32(node.SelectSingleNode("GiaMua").InnerText);
                int Tang = Convert.ToInt32(node.SelectSingleNode("Tang").InnerText);
                int TrangThai = Convert.ToInt32( node.SelectSingleNode("TrangThai").InnerText);
                int ChuDe = int.Parse(node.SelectSingleNode("MaCD").InnerText);
                string Hinh = null;
                if (node.SelectSingleNode("Hinh") != null)
                {
                    Hinh = node.SelectSingleNode("Hinh").InnerText;
                }
                DateTime? ngayTra = null;

                var ngayTraSachNode = node.SelectSingleNode("NgayTraSach");
                if (ngayTraSachNode != null && ngayTraSachNode.Attributes["xsi:nil"]?.Value != "true")
                {
                    ngayTra = Convert.ToDateTime(node.SelectSingleNode("NgayTraSach").Value);
                }
                

                Sach sach = new Sach
                    (
                    ID,TenSach,TheLoai,NamXB,TacGia,NguonGoc,Tang, TrangThai,ChuDe,Hinh,ngayTra,GiaMua
                    );
                   
                ds.Add(sach);

            }
            return ds;
        }

        public void GhiFileMuonSach(string path, List<MuonSach> ds)
        {
            var serializer = new XmlSerializer(typeof(List<MuonSach>));
            using (var writer = new StreamWriter(path))
            {
                serializer.Serialize(writer, ds, null);
                writer.Close();
            }
        }

        public void GhiFileSach(string path, List<Sach> ds)
        {
            
            var serializer = new XmlSerializer(typeof(List<Sach>));
            using (var writer = new StreamWriter(path))
            {
                serializer.Serialize(writer, ds,null);
                writer.Close();
            }
        }
    }
}
