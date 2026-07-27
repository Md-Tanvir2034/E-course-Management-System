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
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();

            txtNewPassword.UseSystemPasswordChar = true;
        }

        private void ForgotPassword_Load(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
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
                        "SET Password=@password " +
                        "WHERE Username=@username " +
                        "AND Phone=@phone";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@username",
                        txtUsername.Text);

                    cmd.Parameters.AddWithValue(
                        "@phone",
                        txtPhone.Text);

                    cmd.Parameters.AddWithValue(
                        "@password",
                        txtNewPassword.Text);

                    con.Open();

                    int rows =
                        cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Password Reset Successful!");

                        Login lg = new Login();

                        lg.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid Username or Phone!");
                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        

    }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login lg = new Login();

            lg.Show();

            this.Hide();
        }
    }
}
