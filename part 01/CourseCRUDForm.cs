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

    public partial class CourseCRUDForm : Form
    {
        string cs = ConfigurationManager
            .ConnectionStrings["MyConnection"]
            .ConnectionString;

        int courseId = 0;

        private void LoadCourses()
        {
            using (SqlConnection con =
            new SqlConnection(cs))
            {

                string query ="SELECT " +
                              "Courses.CourseId, " +
                            "Courses.CourseName, " +
                            "Courses.CourseCode, " +
                            "Courses.InstructorId, " +
                            "Users.FullName AS Instructor " +
                            "FROM Courses " +
                            "INNER JOIN Users " +
                            "ON Courses.InstructorId = Users.UserId";

                SqlDataAdapter da =
                new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridCourses.DataSource = dt;
                gridCourses.Columns["InstructorId"].Visible = false;
            }
        }
        public CourseCRUDForm()
        {
            InitializeComponent();
        }

        private void CourseCRUDForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();

            admin.Show();

            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if
        (
            txtCourseName.Text == "" ||
            txtCourseCode.Text == "" ||
            txtInstructorId.Text == ""
        )
            {
                MessageBox.Show
                (
                    "Please fill all fields first"
                );

                return;
            }

            try
            {
                using (SqlConnection con =
                new SqlConnection(cs))
                {
                    string query =
                    "INSERT INTO Courses " +
                    "(CourseName, CourseCode, InstructorId) " +
                    "VALUES (@name, @code, @instructor)";

                    SqlCommand cmd =
                    new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue
                    ("@name", txtCourseName.Text);

                    cmd.Parameters.AddWithValue
                    ("@code", txtCourseCode.Text);

                    cmd.Parameters.AddWithValue
                    ("@instructor", txtInstructorId.Text);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    MessageBox.Show
                    (
                        "Course Added Successfully"
                    );
                }

                LoadCourses();

                txtCourseName.Clear();
                txtCourseCode.Clear();
                txtInstructorId.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show
                (
                    "Invalid Instructor ID or duplicate Course Code"
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con =
    new SqlConnection(cs))
            {
                string query =
                "UPDATE Courses SET " +
                "CourseName=@name, " +
                "CourseCode=@code, " +
                "InstructorId=@instructor " +
                "WHERE CourseId=@id";

                SqlCommand cmd =
                new SqlCommand(query, con);

                cmd.Parameters.AddWithValue
                ("@name", txtCourseName.Text);

                cmd.Parameters.AddWithValue
                ("@code", txtCourseCode.Text);

                cmd.Parameters.AddWithValue
                ("@instructor", txtInstructorId.Text);

                cmd.Parameters.AddWithValue
                ("@id", courseId);

                con.Open();

                cmd.ExecuteNonQuery();

                MessageBox.Show
                (
                    "Course Updated Successfully"
                );
            }

            LoadCourses();

            txtCourseName.Clear();
            txtCourseCode.Clear();
            txtInstructorId.Clear();

            courseId = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (courseId > 0)
            {
                DialogResult result = MessageBox.Show
                (
                    "Are you sure you want to delete this course?",
                    "Delete Course",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con =
                    new SqlConnection(cs))
                    {
                        string query =
                        "DELETE FROM Courses WHERE CourseId=@id";

                        SqlCommand cmd =
                        new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue
                        ("@id", courseId);

                        con.Open();

                        cmd.ExecuteNonQuery();

                        MessageBox.Show
                        (
                            "Course Deleted Successfully"
                        );
                    }

                    LoadCourses();

                    txtCourseName.Clear();
                    txtCourseCode.Clear();
                    txtInstructorId.Clear();

                    courseId = 0;
                }
            }
            else
            {
                MessageBox.Show
                (
                    "Please select a course first"
                );
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnCourses_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                MessageBox.Show
                (
                    "Please enter search text"
                );

                return;
            }
            using (SqlConnection con =
    new SqlConnection(cs))
            {
                string query =
                "SELECT " +
                "Courses.CourseId, " +
                "Courses.CourseName, " +
                "Courses.CourseCode, " +
                "Courses.InstructorId, " +
                "Users.FullName AS Instructor " +
                "FROM Courses " +
                "INNER JOIN Users " +
                "ON Courses.InstructorId = Users.UserId " +
                "WHERE Courses.CourseCode LIKE @search " +
                "OR Users.FullName LIKE @search";

                SqlDataAdapter da =
                new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue
                (
                    "@search",
                    "%" + txtSearch.Text + "%"
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridCourses.DataSource = dt;

                gridCourses.Columns["InstructorId"].Visible = false;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show
                    (
                        "No course found"
                    );
                }
            }


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void gridCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                gridCourses.Rows[e.RowIndex];

                courseId = Convert.ToInt32
                (
                    row.Cells[0].Value
                );

                txtCourseName.Text =
                row.Cells[1].Value.ToString();

                txtCourseCode.Text =
                row.Cells[2].Value.ToString();

                txtInstructorId.Text =
                row.Cells[3].Value.ToString();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login lg4 = new Login();
            lg4.Show();

            this.Hide();
        }
    }
}
