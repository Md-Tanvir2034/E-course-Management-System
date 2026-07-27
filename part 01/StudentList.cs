using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace part_01
{
    public partial class StudentList : Form
    {
        string username;
        string fullname;
        public StudentList(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

            LoadStudents();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadStudents()
        {
            using (SqlConnection con =
                   new SqlConnection(DatabaseCon.ConnectionString))
            {
                try
                {
                    con.Open();

                    string query =
                        "SELECT UserId, FullName, Username, Phone, Role " +
                        "FROM Users WHERE Role='Student'";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void StudentList_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_Click(object sender, EventArgs e)
        {
            Instructor ins = new Instructor(username, fullname);

            ins.Show();

            this.Hide();
        }
    }
}
