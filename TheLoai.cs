using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class TheLoai
    {
        public int MaTL { get; set; }
        public string TenTL { get; set; }
        public string MoTa { get; set; }
        public TheLoai()
        {
            
        }
        public TheLoai(int maTL,string tenTL, string moTa)
        {
            MaTL = maTL;
            TenTL=tenTL;
            MoTa=moTa;
        }
        public override string ToString()
        {
            return string.Format("{0}\t{1}\t{2}", MaTL, TenTL, MoTa);

        }
    }
}
