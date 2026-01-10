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
    public partial class admin2_change : Form
    {
        public admin2_change()
        {
            InitializeComponent();
        }

        public admin2_change(string id, string name, string author, string number)
        {
            InitializeComponent();
            textBox1.Text = id;
            textBox2.Text = name;
            textBox3.Text = author;
            textBox4.Text = number;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            changebook();
        }
        public void changebook()
        {
            Dao dao = new Dao();
            string sql = $"update books set id='{textBox1.Text}',name='{textBox2.Text}',author='{textBox3.Text}',number='{textBox4.Text}' where id='{textBox1.Text}'";
            int n = dao.Execute(sql);
            if (n > 0)
            {
                MessageBox.Show("Book updated successfully!");
            }
            else
            {
                MessageBox.Show("Failed to update book.");
            }

        }
    }
}
