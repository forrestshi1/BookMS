using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookMS
{
    public partial class user_back : Form
    {
        public user_back()
        {
            InitializeComponent();
            ShowUTable();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string no = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            string id = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
       
            try
            {
                Dao dao = new Dao();
                string sql = $@"
DELETE FROM lend WHERE id = '{no}';
UPDATE books SET number = number + 1 WHERE id = '{id}';
";

                int n = dao.Execute(sql);
                if (n > 0)
                {
                    MessageBox.Show("return successful");
                    ShowUTable();
                }
                else
                {
                    MessageBox.Show("return failed");
                }
                dao.Close();
            }
            catch (Exception a)
            {
                MessageBox.Show(a.Message);
            }
        }







    public void ShowUTable()
        {
            dataGridView1.Rows.Clear();// Clear existing rows  
            Dao dao = new Dao();
            string sql = "select * from lend";
            MySqlDataReader reader = dao.read(sql);
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[3]);
            }
            reader.Close();
            dao.Close();
        }
    }
}