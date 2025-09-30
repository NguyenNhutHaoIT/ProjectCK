using ProjectDBMS.DAL;
using System;
using System.Windows.Forms;

namespace ProjectDBMS.UI
{
    public partial class UcGiaoVien : UserControl
    {
        private readonly GiaoVienDAL dal = new GiaoVienDAL();

        public UcGiaoVien()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgv.DataSource = dal.GetAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        private void btnThem_Click(object sender, EventArgs e)
        {
            var f = new FrmGiaoVienEdit();
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["GiaoVienID"].Value);
            var f = new FrmGiaoVienEdit(id);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["GiaoVienID"].Value);

            if (MessageBox.Show("Xóa giáo viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.Delete(id);
                LoadData();
            }
        }
    }
}
