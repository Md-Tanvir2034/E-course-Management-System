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
    
    public partial class AdminDashboard : Form
    {
        string cs = ConfigurationManager
            .ConnectionStrings["MyConnection"]
            .ConnectionString;
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void LoadStudentCount()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Role='Student'";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                lblStudentNumber.Text = count.ToString();
            }
        }

        private void LoadTeacherCount()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Role='Instructor'";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                lblTeachersNumber.Text = count.ToString();
            }
        }

        private void LoadCoursesCount()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Courses";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                lblCoursesNumber.Text = count.ToString();
            }
        }

        private void LoadAllUsersCount()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Users";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                lblAllUsersNumber.Text = count.ToString();
            }
        }

        private void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Users";

                SqlDataAdapter da =
                new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridUsers.DataSource = dt;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudentCount();
            LoadTeacherCount();
            LoadCoursesCount();
            LoadAllUsersCount();
            LoadUsers();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Color.FromArgb(25, 100, 45);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DeshboardAddUser admin = new DeshboardAddUser();

            admin.Show();

            this.Hide();
        }

        private void gridUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void lblCourses_Click(object sender, EventArgs e)
        {

        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            CourseCRUDForm courseForm = new CourseCRUDForm();

            courseForm.Show();

            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblStundentNumber_Click(object sender, EventArgs e)
        {

        }

        private void lblTeachersNumber_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblCoursesNumber_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lblAllUsersNumber_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query =
                "SELECT * FROM Users WHERE Username LIKE @search";

                SqlDataAdapter da =
                new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue
                ("@search", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridUsers.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gridUsers.SelectedRows.Count > 0)
            {
                DeshboardAddUser form =
                new DeshboardAddUser();

                form.userId = Convert.ToInt32
                (
                    gridUsers.SelectedRows[0].Cells[0].Value
                );

                form.txtFullName.Text =
                gridUsers.SelectedRows[0].Cells[1].Value.ToString();

                form.txtUsername.Text =
                gridUsers.SelectedRows[0].Cells[2].Value.ToString();

                form.txtPhone.Text =
                gridUsers.SelectedRows[0].Cells[3].Value.ToString();

                form.cmbRole.Text =
                gridUsers.SelectedRows[0].Cells[4].Value.ToString();

                form.txtPassword.Text =
                gridUsers.SelectedRows[0].Cells[5].Value.ToString();

                form.Show();
            }
            else
            {
                MessageBox.Show
                (
                    "Please select a user first using the search"
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridUsers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32
                (
                    gridUsers.SelectedRows[0].Cells[0].Value
                );

                DialogResult result = MessageBox.Show
                (
                    "Are you sure you want to delete this user?",
                    "Delete User",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection con =
                        new SqlConnection(cs))
                        {
                            string query =
                            "DELETE FROM Users WHERE UserId=@id";

                            SqlCommand cmd =
                            new SqlCommand(query, con);

                            cmd.Parameters.AddWithValue("@id", id);

                            con.Open();

                            cmd.ExecuteNonQuery();

                            MessageBox.Show
                            (
                                "User Deleted Successfully"
                            );
                        }

                        LoadUsers();

                        LoadStudentCount();
                        LoadTeacherCount();
                        LoadCoursesCount();
                        LoadAllUsersCount();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show
                        (
                            "Cannot delete this user because they are assigned to a course."
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show
                (
                    "Please select a user first using the search"
                );
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login lg1 = new Login();
            lg1.Show();

            this.Hide();
        }
    }
}
