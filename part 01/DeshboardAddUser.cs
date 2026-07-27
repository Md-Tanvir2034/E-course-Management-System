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
using System.Configuration;

namespace part_01
{
    public partial class DeshboardAddUser : Form
    {
        string cs = ConfigurationManager
            .ConnectionStrings["MyConnection"]
            .ConnectionString;

        public int userId = 0;
        public DeshboardAddUser()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();

            admin.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            using (SqlConnection con =
            new SqlConnection(cs))
            {
                con.Open();

                if (userId == 0)
                {
                    string query =
                    "INSERT INTO Users " +
                    "(FullName, Username, Phone, Role, Password) " +
                    "VALUES (@name, @username, @phone, @role, @password)";

                    SqlCommand cmd =
                    new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue
                    ("@name", txtFullName.Text);

                    cmd.Parameters.AddWithValue
                    ("@username", txtUsername.Text);

                    cmd.Parameters.AddWithValue
                    ("@phone", txtPhone.Text);

                    cmd.Parameters.AddWithValue
                    ("@role", cmbRole.Text);

                    cmd.Parameters.AddWithValue
                    ("@password", txtPassword.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User Added Successfully");
                }
                else
                {
                    string query =
                    "UPDATE Users SET " +
                    "FullName=@name, " +
                    "Username=@username, " +
                    "Phone=@phone, " +
                    "Role=@role, " +
                    "Password=@password " +
                    "WHERE UserId=@id";

                    SqlCommand cmd =
                    new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue
                    ("@name", txtFullName.Text);

                    cmd.Parameters.AddWithValue
                    ("@username", txtUsername.Text);

                    cmd.Parameters.AddWithValue
                    ("@phone", txtPhone.Text);

                    cmd.Parameters.AddWithValue
                    ("@role", cmbRole.Text);

                    cmd.Parameters.AddWithValue
                    ("@password", txtPassword.Text);

                    cmd.Parameters.AddWithValue
                    ("@id", userId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User Updated Successfully");
                }
            }

            AdminDashboard admin =
            new AdminDashboard();

            admin.Show();

            this.Hide();
        }

        private void DeshboardAddUser_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
