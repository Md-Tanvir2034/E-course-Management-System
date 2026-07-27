using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace part_01
{
    public partial class StudentDashboard : Form
    {

        string username;
        string fullname;
        public StudentDashboard(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

            this.FormClosing += (sender, e) =>
            {
                Application.Exit();
            };
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + fullname;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void logout_Click(object sender, EventArgs e)
        {
            Login l2 = new Login();
            l2.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1 cs = new axWindowsMediaPlayer1(username, fullname);
            cs.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void course_Click(object sender, EventArgs e)
        {
            MyCourse cs1 =   new MyCourse(username, fullname);
            cs1.Show();
            this.Hide();
        }

        private void dashboard_Click(object sender, EventArgs e)
        {

        }

        private void Info_Click(object sender, EventArgs e)
        {
            StudentInfo info = new StudentInfo(username, fullname);
            info.Show();
            this.Hide();
        }

        private void assignment_Click(object sender, EventArgs e)
        {
            StudentAssignments sa =
        new StudentAssignments
        (
            username,
            fullname
        );

            sa.Show();

            this.Hide();
        }
    }
}
