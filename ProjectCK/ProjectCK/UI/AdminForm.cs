using System;
using System.Windows.Forms;

namespace ProjectDBMS.UI
{
    public partial class AdminForm : Form
    {
        private string currentUsername;

        public AdminForm()
        {
            InitializeComponent();
        }

        // Hàm load UserControl vào mainPanel
        private void LoadControl(UserControl uc)
        {
            mainPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(uc);
        }

        // ================== Sự kiện nút ==================

        private void btnThongTin_Click(object sender, EventArgs e)
        {
            //LoadControl(new UcThongTinCaNhan(currentUsername));
        }

        private void btnGiaoVien_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcGiaoVien());
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcMonHoc());
        }

        private void btnLopHoc_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcLopHoc());
        }

        private void btnPhanCong_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcPhanCong());
        }

        private void btnRole_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcRole());
        }

        private void btnUserLogin_Click(object sender, EventArgs e)
        {
          //  LoadControl(new UcUserLogin());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
