using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace part_01
{
    public partial class MyCourse : Form
    {

        string cs = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        string username;
        string fullname;
        public MyCourse(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

            this.FormClosing += (sender, e) =>
            {
                Application.Exit();
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1 cs2 = new axWindowsMediaPlayer1(username, fullname);
            cs2.Show();
            this.Hide();
        }

        private void MyCourse_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadVideos();
        }

        private void back_Click(object sender, EventArgs e)
        {
            StudentDashboard sd =  new StudentDashboard(username, fullname);
            sd.Show();

            this.Hide();
        }

        // load video 

        private void LoadVideos()
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                string query =
                    "SELECT VideoId, VideoTitle, VideoPath " +
                    "FROM CourseVideos";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridVideos.DataSource = dt;
            }
        }


        private void LoadCourses()
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                string query =
                    "SELECT " +
                    "CourseName, " +
                    "CourseCode " +
                    "FROM Courses";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridCourses.DataSource = dt;
            }
        }

        private void gridVideos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string path =
                    gridVideos.Rows[e.RowIndex]
                    .Cells["VideoPath"]
                    .Value.ToString();

                axWindowsMediaPlayer1.URL = path;

                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
        }
    }
}
