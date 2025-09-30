using ProjectDBMS.DAL;
using System;
using System.Windows.Forms;

namespace ProjectDBMS.UI
{
    public partial class UcMonHoc : UserControl
    {
        private readonly MonHocDAL dal = new MonHocDAL();

        public UcMonHoc()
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
            var f = new FrmMonHocEdit();
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["MonHocID"].Value);
            var f = new FrmMonHocEdit(id);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["MonHocID"].Value);

            if (MessageBox.Show("Xóa môn học này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.Delete(id);
                LoadData();
            }
        }
    }
}
