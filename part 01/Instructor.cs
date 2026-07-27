using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace part_01
{
    public partial class Instructor : Form
    {
        string username;
        string fullname;
        public Instructor(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

        }

        private void course_Click(object sender, EventArgs e)
        {
            InsCourse ins = new InsCourse(username, fullname);
            ins.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentList st = new StudentList(username, fullname);
            st.Show();
            this.Hide();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Login l2 = new Login();

            l2.Show();

            this.Hide();
        }

        private void Instructor_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome Instructor " + fullname;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void Info_Click(object sender, EventArgs e)
        {
            InstructorInfo info =  new InstructorInfo(username, fullname);

            info.Show();

            this.Hide();
        }

        private void assignment_Click(object sender, EventArgs e)
        {
            AssignmentUpload ass =  new AssignmentUpload(username, fullname);

            ass.Show();

            this.Hide();
        }
    }
}
