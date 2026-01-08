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
    public partial class admin2_add : Form
    {
        public admin2_add()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            addbook();
        }
        public void addbook()
        {
            Dao dao = new Dao();
            string sql = $"insert into books values('{textBox1.Text}','{textBox2.Text}','{textBox3.Text}','{textBox4.Text}')";
            int n = dao.Execute(sql);
            if (n > 0)
            {
                MessageBox.Show("Book added successfully!");
            }
            else
            {
                MessageBox.Show("Failed to add book.");

            }
        }
    }
}
