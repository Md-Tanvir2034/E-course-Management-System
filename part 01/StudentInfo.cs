using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace part_01
{
    public partial class StudentInfo : Form
    {
        string username;
        string fullname;
        public StudentInfo(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

            LoadStudentInfo();
        }

        private void StudentInfo_Load(object sender, EventArgs e)
        {

        }

        private void LoadStudentInfo()
        {
            using (SqlConnection con =
                new SqlConnection(DatabaseCon.ConnectionString))
            {
                try
                {
                    con.Open();

                    string query =
                        "SELECT FullName, Username, Phone, Role, CreatedAt " +
                        "FROM Users WHERE Username=@username";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@username", username);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblName.Text =
                            "Name: " + reader["FullName"].ToString();

                        lblUsername.Text =
                            "Username: " + reader["Username"].ToString();

                        lblPhone.Text =
                            "Phone: " + reader["Phone"].ToString();

                        lblRole.Text =
                            "Role: " + reader["Role"].ToString();

                        lblDate.Text =
                            "Created At: " +
                            Convert.ToDateTime(reader["CreatedAt"])
                            .ToString("dd-MM-yyyy");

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

        private void edit_Click(object sender, EventArgs e)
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
                    con.Open();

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

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Information Updated Successfully!");

                        LoadStudentInfo();
                    }
                    else
                    {
                        MessageBox.Show("Update Failed!");
                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentDashboard sd = new StudentDashboard(username, fullname);
            sd.Show();

            this.Hide();

        }
    }
}
