using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class Tang
    {
        public int SoTang { get; set; }
        public string TenTang { get; set; }
        public Tang()
        {
                
        }
        public Tang(int soTang,string tenTang)
        {
            SoTang=soTang;
            TenTang=tenTang;
        }
        public override string ToString()
        {
            return string.Format("{0}\t{1}", SoTang, TenTang);
            ;
        }
    }
}
