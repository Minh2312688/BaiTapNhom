using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapNhom
{
    public partial class frmChiTietSachMuon : Form
    {
        public frmChiTietSachMuon()
        {
            InitializeComponent();
        }
        public List<ChiTietMuon>ChiTietMuons=new List<ChiTietMuon>();

        private void frmChiTietSachMuon_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource=ChiTietMuons;
        }
    }
}
