using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public class ChuDe
    {
        public int MaCD { get; set; }
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public ChuDe() { }
        public ChuDe(int macd,string ten, string moTa="")
        {
            MaCD = macd;
            Ten = ten;
            MoTa = moTa;

        }
        public override string ToString()
        {
            return string.Format("{0}\t{1}\t{2}",MaCD,Ten,MoTa);
        }
       
    }
}
