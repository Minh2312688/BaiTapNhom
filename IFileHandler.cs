using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapNhom
{
    public interface IFileHandler
    {
        List<Sach> DocFileSach(string path);
        void GhiFileSach(string path, List<Sach> ds);

        List<MuonSach> DocFileMuonSach(string path);
        void GhiFileMuonSach(string path,  List<MuonSach> ds);



    }
}
