using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Status;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace BaiTapNhom
{
    public class QuanLyPhanLoai
    {
        public List<ChuDe> chuDeList;
        public List<Tang> TangList;
        public List<TheLoai> TheLoai;
        public QuanLyPhanLoai()
        {
            chuDeList = new List<ChuDe>();
            TangList = new List<Tang>();
            TheLoai = new List<TheLoai>();
        }
        
       
        public void SuaTheLoai(TheLoai tl)
        {
            int index = TheLoai.FindIndex(x => x.MaTL == tl.MaTL);

            TheLoai[index] = tl;
        }
        public void SuaTang(Tang t)
        {
            int index = TangList.FindIndex(x => x.SoTang == t.SoTang);

            TangList[index] = t;
        }

        public void SuaChuDe(ChuDe chude)
        {
            int index = chuDeList.FindIndex(x => x.MaCD == chude.MaCD);

            chuDeList[index] = chude;
        }
        public void ThemChuDe(ChuDe chude)
        {
            chuDeList.Add(chude);
        }
        public void ThemTheLoai(TheLoai tl)
        {
            TheLoai.Add(tl);
        }
        public void ThemTang(Tang t)
        {
            TangList.Add(t);
        }

        public void XoaTheLoai(TheLoai tl)
        {
            TheLoai.Remove(tl);
        }
        public void XoaTang(Tang t)
        {
            TangList.Remove(t);
        }

        public void XoaChuDe(ChuDe chude)
        {
            chuDeList.Remove(chude);
        }
        public void NhapChuDe()
        {
            ThemChuDe(new ChuDe(1,"Phát triển bản thân", "Các sách giúp hoàn thiện bản thân, cải thiện lối sống, thói quen và tư duy tích cực."));
            ThemChuDe(new ChuDe(2,"Kỹ năng sống", "Cung cấp kỹ năng thực tiễn như giao tiếp, quản lý thời gian, ra quyết định… trong đời sống."));
            ThemChuDe(new ChuDe(3,"Tâm lý", "Phân tích hành vi, cảm xúc, động lực và các vấn đề tâm lý cá nhân hoặc xã hội."));
            ThemChuDe(new ChuDe(4,"Giới trẻ", "Tập trung vào những trải nghiệm, thách thức và định hướng sống của thanh thiếu niên."));
            ThemChuDe(new ChuDe(5,"Tiểu thuyết", "Các tác phẩm hư cấu với cốt truyện phong phú, thuộc nhiều thể loại như tình cảm, phiêu lưu, kinh điển…"));
            ThemChuDe(new ChuDe(6,"Văn học", "Tác phẩm mang giá trị nghệ thuật cao, thường gắn liền với văn hóa, truyền thống và cảm xúc."));
            ThemChuDe(new ChuDe(7,"Fantasy (Kỳ ảo)", "Tác phẩm hư cấu chứa yếu tố phép thuật, sinh vật huyền bí, thế giới tưởng tượng."));
            ThemChuDe(new ChuDe(8,"Khoa học", "Trình bày kiến thức khoa học tự nhiên, vũ trụ, công nghệ… giúp nâng cao tư duy logic."));
            ThemChuDe(new ChuDe(9,"Lịch sử", "Ghi lại và phân tích các sự kiện, nhân vật và quá trình phát triển của xã hội loài người."));
            ThemChuDe(new ChuDe(10,"Triết lý", "Gợi mở tư duy sâu sắc về bản chất cuộc sống, con người và thế giới."));
            ThemChuDe(new ChuDe(11,"Cuộc sống", "Những bài học, triết lý thực tế, đôi khi giản dị nhưng mang ý nghĩa sâu xa về đời sống."));
            ThemChuDe(new ChuDe(12,"Tư duy", "Phát triển năng lực suy nghĩ, phân tích, sáng tạo và giải quyết vấn đề."));
            ThemChuDe(new ChuDe(13,"Truyền cảm hứng", "Truyền động lực, niềm tin và thái độ tích cực giúp người đọc hành động và thay đổi."));
            ThemChuDe(new ChuDe(14,"Tình yêu", "Khai thác khía cạnh lãng mạn, cảm xúc và các mối quan hệ yêu đương."));
            ThemChuDe(new ChuDe(15,"Tình cảm", "Bao gồm tình thân, tình bạn, nhân ái, cảm xúc con người nói chung."));
            ThemChuDe(new ChuDe(16,"Tự truyện", "Ghi lại cuộc đời thật của tác giả hoặc người nổi tiếng với nhiều bài học sâu sắc."));
            ThemChuDe(new ChuDe(17,"Giáo dục", "Chia sẻ kinh nghiệm, phương pháp hoặc triết lý giáo dục hiệu quả."));
            ThemChuDe(new ChuDe(18,"Lý tưởng sống", "Tập trung vào hoài bão, mục tiêu sống, và hành trình theo đuổi đam mê."));
            ThemChuDe(new ChuDe(19,"Chính trị", "Phân tích hệ thống quyền lực, tư tưởng chính trị, và các vấn đề xã hội."));
            ThemChuDe(new ChuDe(20,"Tương lai u ám (Dystopia)", "Miêu tả thế giới giả tưởng mang tính phê phán xã hội, thường là áp bức, độc tài."));
            ThemChuDe(new ChuDe(21,"Nông nghiệp", "Tập trung vào trồng trọt, chăn nuôi, triết lý canh tác và sản xuất nông nghiệp bền vững."));
            ThemChuDe(new ChuDe(22,"Sinh thái", "Bảo vệ môi trường, lối sống xanh, và sự kết nối giữa con người và thiên nhiên."));
            ThemChuDe(new ChuDe(23,"Thiếu nhi", "Dành cho trẻ nhỏ, thường dễ hiểu, gần gũi, có tính giáo dục và nuôi dưỡng tâm hồn."));
            ThemChuDe(new ChuDe(24,"Tuổi thơ", "Gợi lại những kỷ niệm, cảm xúc và không gian thời thơ ấu, thường mang tính hoài niệm."));
            ThemChuDe(new ChuDe(25,"Tài chính", "Quản lý tiền bạc, tiết kiệm, đầu tư, lập kế hoạch tài chính cá nhân."));
            ThemChuDe(new ChuDe(26,"Khởi nghiệp", "Hướng dẫn và chia sẻ kinh nghiệm lập nghiệp, xây dựng doanh nghiệp, tư duy kinh doanh."));


        }
        public void NhapTheLoai()
        {
            ThemTheLoai(new TheLoai(1,"Kỹ năng sống",""));
            ThemTheLoai(new TheLoai(2,"Tâm lý", ""));
            ThemTheLoai(new TheLoai(3,"Tiểu thuyết", ""));
            ThemTheLoai(new TheLoai(4,"Khoa học", ""));
            ThemTheLoai(new TheLoai(5,"Triết lý", ""));
            ThemTheLoai(new TheLoai(6,"Văn học", ""));
            ThemTheLoai(new TheLoai(7,"Tư duy", ""));
            ThemTheLoai(new TheLoai(8,"Tự truyện", ""));
            ThemTheLoai(new TheLoai(9,"Chính trị", ""));
            ThemTheLoai(new TheLoai(10,"Nông nghiệp", ""));
            ThemTheLoai(new TheLoai(11,"Thiếu nhi", ""));
            ThemTheLoai(new TheLoai(12,"Tài chính", ""));
            ThemTheLoai(new TheLoai(13,"Kỹ năng sống", ""));

        }
        public void NhapTang()
        {
            ThemTang(new Tang(1, "Tầng 1"));
            ThemTang(new Tang(2, "Tầng 2"));
            ThemTang(new Tang(3, "Tầng 3"));
            ThemTang(new Tang(4, "Tầng 4"));
            ThemTang(new Tang(5, "Tầng 5"));


        }
        public Tang TimTang(int tang)
        {
          return TangList.Find(x=>x.SoTang==tang);
        }
        public ChuDe TimChuDe(int maCD)
        {
          return  chuDeList.Find(x => x.MaCD == maCD);
        }
        public TheLoai TimTheLoai(int maTL)
        {
           return TheLoai.Find(x => x.MaTL == maTL);
        }

      

        // 🧮 Hàm sinh mã tự động cho ChuDe
        public int TaoMaChuDe()
        {
            if (chuDeList.Count == 0)
                return 1;
            return chuDeList.Max(cd => cd.MaCD) + 1;
        }

        // 🧮 Hàm sinh mã tự động cho Tang
        public int TaoMaTang()
        {
            if (TangList.Count == 0)
                return 1;
            return TangList.Max(t => t.SoTang) + 1;
        }

        // 🧮 Hàm sinh mã tự động cho TheLoai
        public int TaoMaTheLoai()
        {
            if (TheLoai.Count == 0)
                return 1;
            return TheLoai.Max(tl => tl.MaTL) + 1;
        }
    }
}
