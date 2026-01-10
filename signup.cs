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
    public partial class signup : Form
    {
        public signup()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Signup();
        }
        public void Signup()
        {
            Dao dao = new Dao();
            string sql = String.Format("INSERT INTO users VALUES('{0}','{1}','{2}')", textBox1.Text, textBox2.Text, textBox3.Text);
            int n = dao.Execute(sql);
            if (n > 0)
            {
                MessageBox.Show("signup successful");
            }
            else
            {
                MessageBox.Show("sighup failed");
            }
        }
    }
}
