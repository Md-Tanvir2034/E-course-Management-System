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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace part_01
{
    public partial class Login : Form
    {
        // Database connection string
        private readonly string connectionString = DatabaseCon.ConnectionString;
        public Login()
        {
            InitializeComponent();
            this.FormClosing += (sender, e) =>
            {
                Application.Exit();
            };
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if(textBox1.Text == "username")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if(textBox1.Text == "")
            {
                textBox1.Text = "username";
                textBox1.ForeColor = Color.DarkGray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "password")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "password";
                textBox2.ForeColor = Color.DarkGray;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        bool isVisible = false;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            isVisible = !isVisible;

            if (isVisible)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // SQL Query
                    string query = "SELECT FullName, Username, Role FROM Users WHERE Username=@un AND Password=@pw";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@un", textBox1.Text);
                        cmd.Parameters.AddWithValue("@pw", textBox2.Text);

                        con.Open();

                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            string role = reader["Role"].ToString();
                            string fullName = reader["FullName"].ToString();
                            string username = reader["Username"].ToString();

                            MessageBox.Show("Login Successful!");

                            // Open different dashboard based on role
                            if (role == "Student")
                            {
                                StudentDashboard student = new StudentDashboard(username, fullName);
                                student.Show();
                            }
                            else if (role == "Instructor")
                            {
                                Instructor instructor = new Instructor(username, fullName);
                                instructor.Show();
                            }

                            else if(role == "Admin")
                            {
                                AdminDashboard admin = new AdminDashboard();
                                admin.Show();
                            }

                                this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password!");
                        }

                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration r1 = new Registration();
            r1.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void back_Click(object sender, EventArgs e)
        {
            HomePage hm2 = new HomePage();
            hm2.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblForgot_Click(object sender, EventArgs e)
        {
            ForgotPassword fp = new ForgotPassword();

            fp.Show();

            this.Hide();
        }
    }
}
