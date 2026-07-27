using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace part_01
{
    public partial class AssignmentUpload : Form
    {

        string username;
        string fullname;

        string cs = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public AssignmentUpload(string user,string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

        }

        private void AssignmentUpload_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadAssignments();
        }

        private void LoadCourses()
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                string query =
                    "SELECT CourseId, CourseName " +
                    "FROM Courses";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbCourse.DataSource = dt;

                cmbCourse.DisplayMember =
                    "CourseName";

                cmbCourse.ValueMember =
                    "CourseId";
            }
        }

        //load Assignment

        private void LoadAssignments()
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                string query =
                    "SELECT Title, UploadDate " +
                    "FROM Assignments";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridAssignments.DataSource = dt;
            }
        }

        //upload button
        private void btnUpload_Click_1(object sender, EventArgs e)
       
        {
            OpenFileDialog ofd =
                new OpenFileDialog();

            ofd.Filter = "PDF Files|*.pdf";

            if (ofd.ShowDialog()
                == DialogResult.OK)
            {
                string sourcePath =
                    ofd.FileName;

                string fileName =
                    Path.GetFileName(sourcePath);

                string folderPath =
                    Directory.GetParent
                    (
                        Application.StartupPath
                    )
                    .Parent.Parent.FullName
                    + "\\Assignments";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory
                    (
                        folderPath
                    );
                }

                string destinationPath =
                    folderPath + "\\" + fileName;

                File.Copy
                (
                    sourcePath,
                    destinationPath,
                    true
                );

                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    string query =
                        "INSERT INTO Assignments " +
                        "(CourseId, Title, PdfPath) " +
                        "VALUES (@cid, @title, @path)";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue
                    (
                        "@cid",
                        cmbCourse.SelectedValue
                    );

                    cmd.Parameters.AddWithValue
                    (
                        "@title",
                        txtTitle.Text
                    );

                    cmd.Parameters.AddWithValue
                    (
                        "@path",
                        destinationPath
                    );

                    con.Open();

                    cmd.ExecuteNonQuery();

                    MessageBox.Show
                    (
                        "Assignment Uploaded Successfully"
                    );
                }

                LoadAssignments();
            }
        }

        //Back button 

        private void back_Click_1
        (
            object sender,
            EventArgs e
        )
        {
            Instructor ins =
                new Instructor
                (
                    username,
                    fullname
                );

            ins.Show();

            this.Hide();
        }

       
    }
}
