using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public static class DBHelper
    {
        private static readonly string connectionString =
            "Data Source=MSI\\MINH;Initial Catalog=QuanLyThuVienSachCaNhan;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
    public class DALHandler
    {

        public static List<Sach> GetAllSach()
        {
            List<Sach> list = new List<Sach>();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new Sach()
                    {
                        ID = rd.GetInt32(0),
                        TenSach = rd.GetString(1),
                        MaTL = rd.GetInt32(2),
                        MaCD = rd.GetInt32(3),
                        NamXB = rd.GetDateTime(4),
                        TacGia = rd.GetString(5),
                        NguonGoc = rd.GetString(6),
                        GiaMua = rd.GetInt32(7),
                        Tang = rd.GetInt32(8),
                        TrangThai = rd.GetInt32(9),
                        Hinh = rd.GetString(10),
                        NgayTraSach = rd.IsDBNull(11) ? (DateTime?)null : (DateTime?)rd.GetDateTime(11)
                    });
                }
                rd.Close();
            }

            return list;
        }

        public static List<ChuDe> GetAllChuDe()
        {
            List<ChuDe> list = new List<ChuDe>();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllChuDe", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new ChuDe(
                        rd.GetInt32(0),
                        rd.GetString(1),
                        rd.IsDBNull(2) ? "" : rd.GetString(2)
                    ));
                }
                rd.Close();
            }

            return list;
        }

        public static List<TheLoai> GetAllTheLoai()
        {
            List<TheLoai> list = new List<TheLoai>();
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllTheLoai", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new TheLoai()
                    {
                        MaTL = rd.GetInt32(0),
                        TenTL = rd.GetString(1),
                        MoTa = rd.IsDBNull(2) ? "" : rd.GetString(2)
                    });
                }
                rd.Close();
            }
            return list;
        }
        public static List<Tang> GetAllTang()
        {
            List<Tang> list = new List<Tang>();
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllTang", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new Tang()
                    {
                        SoTang = rd.GetInt32(0),
                        TenTang = rd.GetString(1)
                    });
                }
                rd.Close();
            }
            return list;
        }

        public static List<TaiKhoan> GetAllTaiKhoan()
        {
            List<TaiKhoan> list = new List<TaiKhoan>();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllTaiKhoan", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    TaiKhoan tk = new TaiKhoan()
                    {
                        MaTaiKhoan = rd.GetInt32(0),
                        TenDangNhap = rd.GetString(1),
                        MatKhau = rd.GetString(2),
                        HoTen = rd.GetString(3),
                        SDT = rd.GetString(4),
                        QuyenHan = rd.GetString(5),
                        NgayTao = rd.GetDateTime(6),
                        KichHoat = rd.GetBoolean(7)
                    };
                    list.Add(tk);
                }
                rd.Close();
            }

            return list;
        }

        public static List<MuonSach> GetAllMuonSach()
        {
            List<MuonSach> list = new List<MuonSach>();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllMuonSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new MuonSach()
                    {
                        ID = rd.GetInt32(0),
                        TenNguoiMuon = rd.GetString(1),
                        SDT = rd.GetString(2),
                        NgayMuon = rd.GetDateTime(3),
                        NgayTra = rd.GetDateTime(4),
                        NgayTraThucTe = rd.IsDBNull(5) ? (DateTime?)null : (DateTime?)rd.GetDateTime(5),
                        TrangThai = rd.GetInt32(6)
                    });
                }
                rd.Close();
            }

            return list;
        }

        public static List<ChiTietMuon> GetAllChiTietMuon()
        {
            List<ChiTietMuon> list = new List<ChiTietMuon>();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllChiTietMuon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    ChiTietMuon chiTietMuon = new ChiTietMuon();
                    chiTietMuon.MaMuon = rd.GetInt32(0);
                    chiTietMuon.IdSach=rd.GetInt32(1);
                    chiTietMuon.TenSach=rd.GetString(2);
                   
                    chiTietMuon.TrangThai= rd.GetBoolean(3) ? 1 : 0;
                    list.Add(chiTietMuon);
                    
                }
                rd.Close();
            }

            return list;
        }

        ////
        public static bool LuuSach(Sach s)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaSach", s.ID);
                cmd.Parameters.AddWithValue("@TenSach", s.TenSach);
                cmd.Parameters.AddWithValue("@MaTL", s.MaTL);
                cmd.Parameters.AddWithValue("@MaCD", s.MaCD);
                cmd.Parameters.AddWithValue("@NamXB", s.NamXB);
                cmd.Parameters.AddWithValue("@TacGia", s.TacGia);
                cmd.Parameters.AddWithValue("@NguonGoc", s.NguonGoc);
                cmd.Parameters.AddWithValue("@GiaMua", s.GiaMua);
                cmd.Parameters.AddWithValue("@Tang", s.Tang);
                cmd.Parameters.AddWithValue("@TrangThai", s.TrangThai);
                cmd.Parameters.AddWithValue("@Hinh", s.Hinh);
                cmd.Parameters.AddWithValue("@NgayTra", (object)s.NgayTraSach ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaSach(int id)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaSach", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuChuDe(ChuDe cd)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuChuDe", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaCD", cd.MaCD);
                cmd.Parameters.AddWithValue("@TenCD", cd.Ten);
                cmd.Parameters.AddWithValue("@MoTa", cd.MoTa ?? "");

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaChuDe(int maCD)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaChuDe", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaCD", maCD);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuTheLoai(TheLoai tl)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuTheLoai", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaTL", tl.MaTL);
                cmd.Parameters.AddWithValue("@TenTL", tl.TenTL);
                cmd.Parameters.AddWithValue("@MoTa", tl.MoTa ?? "");

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaTheLoai(int maTL)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaTheLoai", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaTL", maTL);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuTang(Tang tang)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuTang", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SoTang", tang.SoTang);
                cmd.Parameters.AddWithValue("@TenTang", tang.TenTang);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaTang(int soTang)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaTang", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SoTang", soTang);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuTaiKhoan(TaiKhoan tk)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuTaiKhoan", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaTK", tk.MaTaiKhoan);
                cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                cmd.Parameters.AddWithValue("@HoTen", tk.HoTen);
                cmd.Parameters.AddWithValue("@SDT", tk.SDT);
                cmd.Parameters.AddWithValue("@QuyenHan", tk.QuyenHan);
                cmd.Parameters.AddWithValue("@NgayTao", tk.NgayTao);
                cmd.Parameters.AddWithValue("@KichHoat", tk.KichHoat);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaTaiKhoan(int maTK)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaTaiKhoan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaTK", maTK);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuMuonSach(MuonSach ms)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuMuonSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaMuon", ms.ID);
                cmd.Parameters.AddWithValue("@TenNguoiMuon", ms.TenNguoiMuon);
                cmd.Parameters.AddWithValue("@SDT", ms.SDT);
                cmd.Parameters.AddWithValue("@NgayMuon", ms.NgayMuon);
                cmd.Parameters.AddWithValue("@NgayTra", ms.NgayTra);
                cmd.Parameters.AddWithValue("@NgayTraThucTe", (object)ms.NgayTraThucTe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", ms.TrangThai);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaMuonSach(int id)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaMuonSach", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMuon", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool LuuChiTietMuon(ChiTietMuon ctm)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LuuChiTietMuon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaMuon", ctm.MaMuon);
                cmd.Parameters.AddWithValue("@MaSach", ctm.IdSach);
                cmd.Parameters.AddWithValue("@TrangThai", ctm.TrangThai);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaChiTietMuon(int idMuonSach, int idSach)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_XoaChiTietMuon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaMuon", idMuonSach);
                cmd.Parameters.AddWithValue("@MaSach", idSach);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool ThemDangNhap(int maTK,DateTime lamDN)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ThemDangNhap", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaTK", maTK);
                cmd.Parameters.AddWithValue("@LanDN", lamDN);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
