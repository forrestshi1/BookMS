using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace BookMS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radioButtonuser_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "")
            {
                login();

            }
            else
            {
                MessageBox.Show("The userid or pwd is empty");
            }
        }
        public void login()
        {
            if (radioButtonuser.Checked)
            {
                Dao dao = new Dao();
                string sql = String.Format("select * from users where id ='{0}' and password = '{1}'", textBox1.Text, textBox2.Text);
                //MessageBox.Show("successful");
                MySql.Data.MySqlClient.MySqlDataReader dc = dao.read(sql);
                if (dc.Read())
                {
                    Data.UID = dc[0].ToString();
                    Data.UNAME = dc[1].ToString();
                    user1 a = new user1();
                    this.Hide();
                    a.Show();
                    //MessageBox.Show(dc[0].ToString());
                }
                else
                {
                    MessageBox.Show("The userid or pwd is incorrect");
                }

            }
            if (radioButtonadmin.Checked)
            {
                Dao dao = new Dao();
                string sql = String.Format("select * from admin where id ='{0}' and password = '{1}'", textBox1.Text, textBox2.Text);
                //MessageBox.Show("successful");
                MySql.Data.MySqlClient.MySqlDataReader dc = dao.read(sql);
                if (dc.Read())
                {
                    Data.UID = dc[0].ToString();
                    Data.UNAME = dc[1].ToString();
                    admin a = new admin();
                    this.Hide();
                    a.Show();
                    //MessageBox.Show(dc[0].ToString());
                }
                else
                {
                    MessageBox.Show("The admin id or pwd is incorrect");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            signup su = new signup();
            su.ShowDialog();
        }
       
    }
}
