using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BaiTapNhom
{
    public partial class frmThongKeSach : Form
    {
        public QuanLySach QuanLySach=new QuanLySach();
        public frmThongKeSach()
        {
            InitializeComponent();
        }
        void HienThiBieuDo(Dictionary<string, int> thongKe)
        {
            chartSach.Series.Clear();
            chartSach.Titles.Clear();
            chartSach.Legends.Clear();

            // Thêm legend bên phải
            Legend legend = new Legend();
            legend.Docking = Docking.Right;
            chartSach.Legends.Add(legend);

            // Tạo series Pie
            Series series = new Series("Thống kê sách");
            series.ChartType = SeriesChartType.Pie;

            foreach (var item in thongKe)
            {
                DataPoint p = new DataPoint();
                p.YValues = new double[] { item.Value };

                // Tên trong chú thích
                p.LegendText = item.Key;

                if (item.Value == 0)
                {
                    // Không hiện label 0% trên biểu đồ
                    p.Label = "";
                }
                else
                {
                    // Hiện phần trăm cho giá trị > 0
                    p.Label = "#PERCENT{P0}";
                }

                series.Points.Add(p);
            }

            chartSach.Series.Add(series);
            chartSach.Titles.Add("Biểu đồ trạng thái sách");
        }

        private void frmThongKeSach_Load(object sender, EventArgs e)
        {
            var thongKe = QuanLySach.ThongKeTheoTrangThai();
            HienThiBieuDo(thongKe);

        }
    }
}
