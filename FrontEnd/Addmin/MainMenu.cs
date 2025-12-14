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
    public partial class MainMenu : Form
    {
        string _role = string.Empty;
        string _username = string.Empty;
        public MainMenu(string role, string username)
        {
            InitializeComponent();
            this._role = role;
            this._username = username;
            if (this._role != string.Empty)
            {
                if (string.Equals(role.ToLower(), "teacher"))
                    this.newUserToolStripMenuItem.Visible = false;
                else if (string.Equals(role.ToLower(), "student"))
                {
                    this.teacherToolStripMenuItem.Visible = false;
                    this.newUserToolStripMenuItem.Visible = false;
                }
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            changePassword frm = new changePassword(_username);
            frm.ShowDialog();
        }

        private void changeUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Login().ShowDialog();
        }
    }
}
