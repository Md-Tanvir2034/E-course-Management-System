using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace part_01
{
    public partial class Registration : Form
    {
        // Database connection string
        private readonly string connectionString = DatabaseCon.ConnectionString;

        public Registration()
        {
            InitializeComponent();
            this.FormClosing += (sender, e) =>
            {
                Application.Exit();
            };
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void fullname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        // Register Button
        private void button1_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (fullname.Text == "" ||
                username.Text == "" ||
                phone.Text == "" ||
                password.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            if (phone.Text.Length != 11)
            {
                MessageBox.Show("Phone number must be 11 digits!");
                return;
            }

            // Store selected role
            string role = "";

            if (studentButton.Checked)
            {
                role = "Student";
            }
            else if (InstructorButton.Checked)
            {
                role = "Instructor";
            }
            else
            {
                MessageBox.Show("Please select a role!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Users
                                    (FullName, Username, Phone, Role, Password)
                                    VALUES
                                    (@fn, @un, @ph, @rl, @pw)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parameters
                        cmd.Parameters.AddWithValue("@fn", fullname.Text);
                        cmd.Parameters.AddWithValue("@un", username.Text);
                        cmd.Parameters.AddWithValue("@ph", phone.Text);
                        cmd.Parameters.AddWithValue("@rl", role);
                        cmd.Parameters.AddWithValue("@pw", password.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        MessageBox.Show("Registration Successful!");

                        // Clear fields after registration
                        fullname.Clear();
                        username.Clear();
                        phone.Clear();
                        password.Clear();

                        studentButton.Checked = false;
                        InstructorButton.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void BackLogin_Click(object sender, EventArgs e)
        {
            Login l1 = new Login();
            l1.Show();
            this.Hide();
        }

        private void phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
        !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

