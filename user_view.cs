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
    public partial class user_view : Form
    {
        public user_view()
        {
            InitializeComponent();
        }

        private void user_view_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            string id = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            int number = int.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
            if (number > 0)
            {
                try
                {
                    Dao dao = new Dao();
                    string sql = $@"
INSERT INTO lend (`uid`, `bid`, `datetime`)
VALUES ('{Data.UID}', '{id}', NOW());

UPDATE books
SET number = number - 1
WHERE id = '{id}';
";

          

                    int n = dao.Execute(sql);
                    if (n > 0)
                    {
                        MessageBox.Show($"user{Data.UNAME}borrowed the book{id}");
                        ShowTable();
                    }
                    else
                    {
                        MessageBox.Show("borrow failed");
                    }
                    dao.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("book out of stock");
            }
        }
    }
}
