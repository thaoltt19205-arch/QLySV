using QLySV.BackEnd.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLySV.FrontEnd.Addmin
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void cmdDangnhap_Click(object sender, EventArgs e)
        {
            string username = this.txtUsername.Text.Trim();
            string password = this.txtPassword.Text.Trim();
            string role = new AuthService().Login(username, password);
            if (role != null)
            {
                MessageBox.Show("Dang nhap thanh cong.\nRole: " + role);
                this.Hide();

                new MainMenu(role, username).Show();

            }
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
