using MySql.Data.MySqlClient;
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
    public partial class admin2 : Form
    {

        public static string id;
        public admin2()
        {
            InitializeComponent();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.Close();
            admin2_add a = new admin2_add();
            a.ShowDialog();
        }

        private void admin2_Load(object sender, EventArgs e)
        {
            ShowTable();
        }
        public void ShowTable()
        {
            dataGridView1.Rows.Clear();// Clear existing rows  
            Dao dao = new Dao();
            string sql = "select * from books";
            MySqlDataReader reader = dao.read(sql);
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString());
            }
            reader.Close();
            dao.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult dr = MessageBox.Show("confirm to delete?", "tip", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.OK)
                {
                    Dao dao = new Dao();
                    string sql = $"delete from books where id='{id}'";
                    int n = dao.Execute(sql);
                    if (n > 0)
                    {
                        MessageBox.Show("delete successful");
                        ShowTable();
                    }
                    else
                    {
                        MessageBox.Show("delete failed");
                    }
                    dao.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void dataGridView1_Click(object sender, EventArgs e)
        {
            id = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            label2.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            admin2_change ac = new admin2_change(dataGridView1.SelectedRows[0].Cells[0].Value.ToString(),
                dataGridView1.SelectedRows[0].Cells[1].Value.ToString(),
                dataGridView1.SelectedRows[0].Cells[2].Value.ToString(),
                dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
            ac.ShowDialog();
            ShowTable();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            QueryId();
            


        }
        public void QueryId()
        {
            dataGridView1.Rows.Clear();
            Dao dao = new Dao();
            string sql = $"select * from books where id like '%{textBox1.Text}%'";
            MySqlDataReader reader = dao.read(sql);
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString());
            }
            reader.Close();
            dao.Close();
        }
        public void QueryName()
        {
            dataGridView1.Rows.Clear();
            Dao dao = new Dao();
            string sql = $"select * from books where name like '%{textBox2.Text}%'";
            MySqlDataReader reader = dao.read(sql);
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString());
            }
            reader.Close();
            dao.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            QueryName();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowTable();
        }
    }
}
