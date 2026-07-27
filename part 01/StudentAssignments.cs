using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace part_01
{
    public partial class StudentAssignments : Form
    {

        string username;
        string fullname;

        string cs = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public StudentAssignments(string user,string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;
        }

        private void StudentAssignments_Load(object sender, EventArgs e)
        {
            LoadAssignments();
        }

        private void LoadAssignments()
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                string query =
                    "SELECT Title, PdfPath, UploadDate " +
                    "FROM Assignments";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gridAssignments.DataSource = dt;
            }
        }

        private void btnOpen_Click
        (
            object sender,
            EventArgs e
        )
        {
            if (gridAssignments.SelectedRows.Count > 0)
            {
                string path =
                    gridAssignments.SelectedRows[0]
                    .Cells["PdfPath"]
                    .Value.ToString();

                Process.Start(path);
            }
        }

        private void back_Click
        (
            object sender,
            EventArgs e
        )
        {
            MyCourse mc =
                new MyCourse(username, fullname);

            mc.Show();

            this.Hide();
        }

        private void back_Click_1(object sender, EventArgs e)
        {
            StudentDashboard sd2 = new StudentDashboard(username, fullname);
            sd2.Show();
            this.Hide();
        }
    }


}
