using AxWMPLib;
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
using WMPLib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace part_01
{
    public partial class axWindowsMediaPlayer1 : Form
    {
        string username;
        string fullname;

        public static string URL { get; private set; }
        public static object Ctlcontrols { get; private set; }

        public axWindowsMediaPlayer1(string user, string name)
        {
            InitializeComponent();

            username = user;
            fullname = name;

            this.FormClosing += (sender, e) =>
            {
                Application.Exit();
            };

            
        }

        private void play_Click(object sender, EventArgs e)
        {
            string f = @"C:\Users\adnan\Videos\Screen Recordings\Screen Recording 2026-05-17 233536.mp4";

            axWindowsMediaPlayer2.URL = f;
            axWindowsMediaPlayer2.Ctlcontrols.play();
        }


        private void Course_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentDashboard sd22 = new StudentDashboard(username, fullname);
            sd22.Show();
            this.Hide();
        }
    }
}
