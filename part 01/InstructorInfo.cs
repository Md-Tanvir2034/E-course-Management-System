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
    public partial class InstructorInfo : Form
    {

        string username;
        string fullname;

        public InstructorInfo(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;
        }

        private void InstructorInfo_Load(object sender, EventArgs e)
        {
            LoadInstructorInfo();
        }

        private void LoadInstructorInfo()
        {
            using (SqlConnection con =
                new SqlConnection(DatabaseCon.ConnectionString))
            {
                try
                {
                    string query =
                        "SELECT FullName, Username, Phone, Role " +
                        "FROM Users WHERE Username=@username";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@username",
                        username);

                    con.Open();

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblName.Text =
                            "Name: " +
                            reader["FullName"].ToString();

                        lblUsername.Text =
                            "Username: " +
                            reader["Username"].ToString();

                        lblPhone.Text =
                            "Phone: " +
                            reader["Phone"].ToString();

                        lblRole.Text =
                            "Role: " +
                            reader["Role"].ToString();

                        txtFullName.Text =
                            reader["FullName"].ToString();

                        txtPhone.Text =
                            reader["Phone"].ToString();
                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&  !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {

            if (txtPhone.Text.Length != 11)
            {
                MessageBox.Show(
                    "Phone number must be 11 digits!");

                return;
            }

            using (SqlConnection con =
                new SqlConnection(DatabaseCon.ConnectionString))
            {
                try
                {
                    string query =
                        "UPDATE Users " +
                        "SET FullName=@name, Phone=@phone " +
                        "WHERE Username=@username";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name",
                        txtFullName.Text);

                    cmd.Parameters.AddWithValue("@phone",
                        txtPhone.Text);

                    cmd.Parameters.AddWithValue("@username",
                        username);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show(
                        "Information Updated!");

                    LoadInstructorInfo();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Instructor ins1 = new Instructor(username, fullname);
            ins1.Show();

            this.Hide();
        }
    }
}
