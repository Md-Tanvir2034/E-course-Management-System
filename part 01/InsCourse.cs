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
using System.Xml.Linq;

namespace part_01
{

    
    public partial class InsCourse : Form
    {
        string username;
        string fullname;

        string cs = ConfigurationManager
    .ConnectionStrings["MyConnection"]
    .ConnectionString;
        public InsCourse(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;
        }

        private void InsCourse_Load(object sender, EventArgs e)
        {
            LoadCourses();
        }

        private void LoadCourses()
        {
            using (SqlConnection con =
         new SqlConnection(cs))
            {
                string query =
                    "SELECT CourseId, CourseName FROM Courses";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbCourse.DataSource = dt;

                cmbCourse.DisplayMember = "CourseName";

                cmbCourse.ValueMember = "CourseId";
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter =
                "Video Files|*.mp4;*.avi;*.wmv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string sourcePath = ofd.FileName;

                string fileName =
                    Path.GetFileName(sourcePath);

                string folderPath =
                    Directory.GetParent(Application.StartupPath)
                    .Parent.Parent.FullName + "\\Videos";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string destinationPath =
                    folderPath + "\\" + fileName;

                File.Copy(sourcePath,
                    destinationPath, true);

                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    string query =
                        "INSERT INTO CourseVideos " +
                        "(CourseId, VideoTitle, VideoPath) " +
                        "VALUES (@cid, @title, @path)";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue
                        ("@cid", cmbCourse.SelectedValue);

                    cmd.Parameters.AddWithValue
                        ("@title", fileName);

                    cmd.Parameters.AddWithValue
                        ("@path", destinationPath);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    MessageBox.Show
                        ("Video Uploaded Successfully");
                }
            }
        }

        private void cmbCourse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Instructor ins =
        new Instructor(username, fullname);

            ins.Show();

            this.Hide();
        }

        private void gridCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
