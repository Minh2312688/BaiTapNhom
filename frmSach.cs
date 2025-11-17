using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BaiTapNhom
{
    public partial class frmSach : Form
    {
        public QuanLySach ql = new QuanLySach();
        public QuanLySach kq;
        public QuanLyPhanLoai qlpl;
        public QuanLyMuonTraSach quanLyMuonTra;
        public frmSach()
        {
            InitializeComponent();
        }

        void DieuChinhDoRongCotLvSach()
        {
            if (lvDSSach.Items.Count < 0)
                lvDSSach.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            else

                for (int i = 0; i < lvDSSach.Columns.Count; i++)
                {
                    int contentWidth = lvDSSach.Columns[i].Width;

                    lvDSSach.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize);

                    int headerWidth = lvDSSach.Columns[i].Width;

                    lvDSSach.Columns[i].Width = Math.Max(contentWidth, headerWidth);
                }

        }
        private void lvDSSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDSSach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDSSach.SelectedItems[0];

                // ví dụ: lấy tên sách khi click
                string tenSach = item.SubItems[1].Text;
            }
        }

        private void formSach_Load(object sender, EventArgs e)
        {


            HienThiSachLenListView(ql);

            HienThiTreeViewLoc(); // Gọi hàm này để hiển thị cây lọc
        }

        void ThemSach(Sach sach)
        {
            ListViewItem lvi = new ListViewItem(sach.ID.ToString());
            lvi.SubItems.Add(sach.TenSach);

            string tenTL = qlpl.TimTheLoai(sach.MaTL).TenTL;
            lvi.SubItems.Add(tenTL);
            lvi.SubItems.Add(sach.NamXB.ToString());
            lvi.SubItems.Add(sach.TacGia);
            lvi.SubItems.Add(sach.NguonGoc);
            lvi.SubItems.Add(sach.Tang.ToString());
            if (sach.TrangThai == 0)
                lvi.SubItems.Add("Sẵn có");
            else
                if (sach.TrangThai == 1)
                lvi.SubItems.Add("Đã mượn");
            else lvi.SubItems.Add("Không có");
            string tenCD = qlpl.TimChuDe(sach.MaCD).Ten;
            lvi.SubItems.Add(tenCD);
            lvi.SubItems.Add(sach.Hinh);
            if (sach.NgayTraSach != null)
            {
                lvi.SubItems.Add(sach.NgayTraSach.Value.ToString("dd/MM/yyyy"));
            }
            lvi.Tag = sach;
            this.lvDSSach.Items.Add(lvi);

        }
        private void HienThiSachLenListView(QuanLySach qls)
        {
            lvDSSach.Items.Clear(); // xóa dữ liệu cũ trước

            foreach (Sach s in qls.ds)
            {
                ThemSach(s);
            }
            tsslSoLuong.Text = lvDSSach.Items.Count.ToString();
            DieuChinhDoRongCotLvSach();
        }



        private void lvDSSach_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var item = lvDSSach.GetItemAt(e.X, e.Y);

                if (item != null) // click vào dòng có dữ liệu
                {
                    lvDSSach.SelectedItems.Clear();
                    item.Selected = true;
                    // hiện context menu với đầy đủ Thêm / Sửa / Xóa
                    ctmsSach.Show(lvDSSach, e.Location);
                }
                else // click vào khoảng trống
                {
                    // hiện context menu nhưng chỉ có Thêm
                    ctmsSach.Show(lvDSSach, e.Location);
                }
            }
        }






        #region

        #endregion

        #region tsmiThemSach
        private void tsmiThemSach_Click_1(object sender, EventArgs e)
        {
            Sach s = new Sach();
            var form = new formCapNhatSach();
            this.Hide();
            form.FormClosed += Form_FormClosed;
            form.tt = qlpl;
            form.ShowDialog();

            if (form.DialogResult == DialogResult.OK)
            {
                form.GetSach();
                s = form.sach;
                s.ID = ql.TaoIDSach();
                ql.Them1sach(s);
                HienThiSachLenListView(ql);
            }

        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {

            this.Show();
        }


        #endregion

        #region tsmiSuaSach
        private void tsmiSuaSach_Click_1(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem();
            Sach sach = new Sach();
            if (lvDSSach.SelectedItems.Count > 0)
            {
                item = lvDSSach.SelectedItems[0];
                sach =item.Tag as Sach;
                var form = new formCapNhatSach();
                form.sach = sach;
                form.tt = qlpl;
                form.FormClosed += Form_FormClosed1;
                form.HienThiLenControl();

                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {
                    form.GetSach();
                    sach = form.sach;
                    ql.SuaSach(sach);

                }

            }
            HienThiSachLenListView(ql);


        }

        private void Form_FormClosed1(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        #endregion

        #region tsmiXoaSach
        private void tsmiXoaSach_Click_1(object sender, EventArgs e)
        {
            if (lvDSSach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDSSach.SelectedItems[0];
                string tenSach = item.SubItems[1].Text;

                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa sách: " + tenSach + " ?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    foreach (ListViewItem sach in lvDSSach.SelectedItems)
                    {
                        int maSach = int.Parse(sach.SubItems[0].Text);
                        if (quanLyMuonTra.KiemTraCoMuonSach(maSach)==false)
                        {
                            ql.XoaSach(maSach);

                        }
                        
                    }
                    MessageBox.Show("Xóa sách thành công");
                }
                HienThiSachLenListView(ql);
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn sách nào để xóa!");
            }

        }

        #endregion

        #region btnTimID
        private void btnTimID_Click(object sender, EventArgs e)
        {
            // B1: KIểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtTimID.Text))
            {
                MessageBox.Show("Vui lòng nhập ID sách cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string tuKhoa = txtTimID.Text;
            QuanLySach Sach = ql.TimSachTheoTuKhoa(tuKhoa); //Hàm trả về index
            HienThiSachLenListView(Sach);



        }
        #endregion

        #region SapXepSach





        #endregion

        #region trvLoc

        // Bước 2: Hàm HienThiTreeViewLoc()
        private void HienThiTreeViewLoc()
        {
            trvLoc.Nodes.Clear();

            var rootNode = trvLoc.Nodes.Add("Tất cả");

            var chuDes = qlpl.chuDeList.OrderBy(x => x.Ten);
            var theLoais = qlpl.TheLoai.OrderBy(x => x.TenTL);
            var tangs = qlpl.TangList.OrderBy(x => x.SoTang);

            var childNode1 = rootNode.Nodes.Add("Chủ đề");
            childNode1.ImageIndex = 0;
            var childNode2 = rootNode.Nodes.Add("Thể loại");
            childNode2.ImageIndex = 1;
            var childNode3 = rootNode.Nodes.Add("Tầng");
            childNode2.ImageIndex = 2;



            foreach (var chuDe in chuDes)
            {
                var grandChildNode = childNode1.Nodes.Add(chuDe.MaCD.ToString(), chuDe.Ten);
                grandChildNode.Tag = chuDe;
            }

            foreach (var theLoai in theLoais)
            {
                var grandChildNode = childNode2.Nodes.Add(theLoai.MaTL.ToString(), theLoai.TenTL);
                grandChildNode.Tag = theLoai;
            }

            foreach (var tang in tangs)
            {
                var grandChildNode = childNode3.Nodes.Add(tang.SoTang.ToString(), tang.SoTang.ToString());
                grandChildNode.Tag = tang;
            }
            // Mở rộng toàn bộ tree nếu muốn
            trvLoc.ExpandAll();
            trvLoc.SelectedNode = rootNode;
            
        }


        void HienThiSachTheoNode(TreeNode node)
        {
            if (node == null) return;

            QuanLySach ketqua = new QuanLySach();


            if (node.Level == 2)
            {
                if (node.Parent.Text == "Chủ đề") //tương ứng vs node chủ đề
                {
                    ChuDe cd = node.Tag as ChuDe;
                    int maCD = cd.MaCD;
                    ketqua.ds = ql.TimDSSachTheoPhanLoai(maCD, 0);
                }
                else
                {
                    if (node.Parent.Text == "Thể loại")
                    {
                        TheLoai cd = node.Tag as TheLoai;
                        int maTL = cd.MaTL;
                        ketqua.ds = ql.TimDSSachTheoPhanLoai(maTL, 1);
                    }
                    else
                    {
                        if (node.Parent.Text == "Tầng")
                        {
                            Tang t = node.Tag as Tang;
                            int so = t.SoTang;
                            ketqua.ds = ql.TimDSSachTheoPhanLoai(so, 2);
                        }
                    }

                }
                HienThiSachLenListView(ketqua);

            }
            else
            {
                HienThiSachLenListView(ql);
                return;
            }




        }
        // Bước 3: Xử lý sự kiện AfterSelect
        private void trvLoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            HienThiSachTheoNode(e.Node);
        }



        private void txtTimID_MouseHover(object sender, EventArgs e)
        {
            // Tính kích thước nội dung hiển thị
            Size textSize = TextRenderer.MeasureText(txtTimID.Text, txtTimID.Font);

            if (textSize.Width > txtTimID.ClientSize.Width)
            {
                TipGoiY.SetToolTip(txtTimID, txtTimID.Text);
            }

        }

        private void tsmiThemTang_Click(object sender, EventArgs e)
        {
            var form = new frmThemLoc();
            form.qltt = qlpl;

            form.FormClosed += Form_FormClosed;
            form.loai = PhanLoai.Tang;
            form.thaoTac = ThaoTac.Them;
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                qlpl = form.qltt;
                MessageBox.Show("Thêm thành công");
                HienThiTreeViewLoc();
            }
        }

        private void tsmiThemChuDe_Click(object sender, EventArgs e)
        {
            var form = new frmThemLoc();
            form.qltt = qlpl;
            form.FormClosed += Form_FormClosed;
            form.loai = PhanLoai.ChuDe;
            form.thaoTac = ThaoTac.Them;
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                qlpl = form.qltt;

                MessageBox.Show("Thêm thành công");
                HienThiTreeViewLoc();
            }
        }

        private void tsmiThemTheLoai_Click(object sender, EventArgs e)
        {
            var form = new frmThemLoc();
            form.qltt = qlpl;

            form.FormClosed += Form_FormClosed;
            form.loai = PhanLoai.TheLoai;
            form.thaoTac = ThaoTac.Them;
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                qlpl = form.qltt;
                MessageBox.Show("Thêm thành công");
                HienThiTreeViewLoc();
            }
        }

        private void tsmiSuaLoc_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = trvLoc.SelectedNode;

            if (selectedNode == null)
            {
                MessageBox.Show("Vui lòng chọn một node.");
                return;
            }

            // 🧩 Kiểm tra xem có phải node con không
            if (selectedNode.Parent != null)
            {
                var form = new frmThemLoc();
                form.qltt = qlpl;

                form.FormClosed += Form_FormClosed;
                form.thaoTac = ThaoTac.Sua;
                TreeNode parentNode = selectedNode.Parent; // ✅ Node cha
                object dt;
                switch (parentNode.Text)
                {
                    case "Chủ đề":
                        form.loai = PhanLoai.ChuDe;
                        dt = new ChuDe();

                        dt = selectedNode.Tag as ChuDe;
                        form.doiTuong = dt;
                        form.ShowDialog();
                        break;
                    case "Thể loại":
                        form.loai = PhanLoai.TheLoai;
                        dt = new TheLoai();
                        dt = selectedNode.Tag as ChuDe;
                        form.doiTuong = dt;

                        form.ShowDialog();

                        break;
                    case "Tầng":
                        form.loai = PhanLoai.Tang;
                        dt = new Tang();
                        dt = selectedNode.Tag as Tang;
                        form.doiTuong = dt;

                        form.ShowDialog();
                        break;
                    default:
                        return;
                }
                if (form.DialogResult == DialogResult.OK)
                {
                    MessageBox.Show("Sửa thành công");
                    HienThiTreeViewLoc();
                }

            }
            else
            {
                MessageBox.Show("Node này không có cha (là node gốc).");
            }
        }
        void DemSach(TreeNode node)
        {
            if (node == null) return;

            int ketqua = 0;

            if (node.Level == 2)
            {
                switch (node.Parent.Text)
                {
                    case "Chủ đề":
                        if (node.Tag is ChuDe cd)
                            ketqua = ql.DemSachTheoPhanLoai(cd.MaCD, 0);
                        break;

                    case "Thể loại":
                        if (node.Tag is TheLoai tl)
                            ketqua = ql.DemSachTheoPhanLoai(tl.MaTL, 1);
                        break;

                    case "Tầng":
                        if (node.Tag is Tang t)
                            ketqua = ql.DemSachTheoPhanLoai(t.SoTang, 2);
                        break;
                }
            }
            else
            {
                ketqua = ql.ds.Count;
            }

            node.ToolTipText = $"{ketqua} quyển sách";
        }



        private void trvLoc_NodeMouseHover(object sender, TreeNodeMouseHoverEventArgs e)
        {

            DemSach(e.Node);
        }




        // Bước 4: Hàm hiển thị danh sách đã lọc
        // hàm này dùng chung khi+ muốn hiển thị danh sách bất kỳ lên ListView:

        // Kết quả: Khi  click vào TreeView:
        // Ví dụ click: Lọc theo > Thể loại > Tiểu thuyết
        // Kết quả: Tất cả các sách có TheLoai == "Tiểu thuyết" sẽ được hiển thị trong ListView.


        #endregion

        private void tsmiXoaLoc_Click(object sender, EventArgs e)
        {
            var node = trvLoc.SelectedNode;
            if (node == null) return;

            QuanLySach ketqua = new QuanLySach();


            if (node.Level == 2)
            {
                if (node.Parent.Text == "Chủ đề") //tương ứng vs node chủ đề
                {
                    ChuDe cd = node.Tag as ChuDe;
                    if (!ql.KiemTraSachThuocPhanLoai(0,cd.MaCD))
                    {
                        MessageBox.Show(cd.MaCD.ToString());
                        qlpl.XoaChuDe(cd);

                    }
                }
                else
                {
                    if (node.Parent.Text == "Thể loại")
                    {
                        TheLoai cd = node.Tag as TheLoai;
                        if (!ql.KiemTraSachThuocPhanLoai(1, cd.MaTL))
                        {
                            qlpl.XoaTheLoai(cd);
                        }
                    }
                    else
                    {
                        if (node.Parent.Text == "Tầng")
                        {

                            Tang t = node.Tag as Tang;
                            if (!ql.KiemTraSachThuocPhanLoai(2, t.SoTang))
                            {
                                qlpl.XoaTang(t);
                            }
                        }
                    }

                }
                HienThiTreeViewLoc();

            }
            


        }

        private void resetDanhSáchSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HienThiSachLenListView(ql);
        }
    }
}