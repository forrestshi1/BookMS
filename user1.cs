using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookMS
{
    public partial class user1 : Form
    {
        public user1()
        {
            InitializeComponent();
        }

        private void systemToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void viewAndBorrowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.Hide();
            user_view userViewForm = new user_view();
            userViewForm.ShowDialog();
        }

        private void backToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.Hide();
            user_back userBackForm = new user_back();
            userBackForm.ShowDialog();
        }
    }
}
