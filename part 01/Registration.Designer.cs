namespace part_01
{
    partial class Registration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.fullname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.role = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.TextBox();
            this.phone = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.studentButton = new System.Windows.Forms.RadioButton();
            this.InstructorButton = new System.Windows.Forms.RadioButton();
            this.signup = new System.Windows.Forms.Button();
            this.icon = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.BackLogin = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(300, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Full Name:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // fullname
            // 
            this.fullname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.fullname.Location = new System.Drawing.Point(423, 197);
            this.fullname.Name = "fullname";
            this.fullname.Size = new System.Drawing.Size(345, 24);
            this.fullname.TabIndex = 1;
            this.fullname.TextChanged += new System.EventHandler(this.fullname_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label2.Location = new System.Drawing.Point(300, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Username:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label3.Location = new System.Drawing.Point(300, 300);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Phone:";
            // 
            // role
            // 
            this.role.AutoSize = true;
            this.role.BackColor = System.Drawing.Color.Transparent;
            this.role.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.role.Location = new System.Drawing.Point(300, 347);
            this.role.Name = "role";
            this.role.Size = new System.Drawing.Size(43, 18);
            this.role.TabIndex = 4;
            this.role.Text = "Role:";
            this.role.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label5.Location = new System.Drawing.Point(300, 396);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 18);
            this.label5.TabIndex = 5;
            this.label5.Text = "Password:";
            // 
            // username
            // 
            this.username.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.username.Location = new System.Drawing.Point(423, 252);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(345, 24);
            this.username.TabIndex = 6;
            // 
            // phone
            // 
            this.phone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.phone.Location = new System.Drawing.Point(423, 300);
            this.phone.MaxLength = 11;
            this.phone.Name = "phone";
            this.phone.Size = new System.Drawing.Size(345, 24);
            this.phone.TabIndex = 7;
            this.phone.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            this.phone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.phone_KeyPress);
            // 
            // password
            // 
            this.password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.password.Location = new System.Drawing.Point(423, 396);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(345, 24);
            this.password.TabIndex = 8;
            // 
            // studentButton
            // 
            this.studentButton.AutoSize = true;
            this.studentButton.BackColor = System.Drawing.Color.Transparent;
            this.studentButton.Location = new System.Drawing.Point(423, 347);
            this.studentButton.Name = "studentButton";
            this.studentButton.Size = new System.Drawing.Size(73, 20);
            this.studentButton.TabIndex = 9;
            this.studentButton.TabStop = true;
            this.studentButton.Text = "Student";
            this.studentButton.UseVisualStyleBackColor = false;
            // 
            // InstructorButton
            // 
            this.InstructorButton.AutoSize = true;
            this.InstructorButton.BackColor = System.Drawing.Color.Transparent;
            this.InstructorButton.Location = new System.Drawing.Point(530, 347);
            this.InstructorButton.Name = "InstructorButton";
            this.InstructorButton.Size = new System.Drawing.Size(81, 20);
            this.InstructorButton.TabIndex = 10;
            this.InstructorButton.TabStop = true;
            this.InstructorButton.Text = "Instructor";
            this.InstructorButton.UseVisualStyleBackColor = false;
            // 
            // signup
            // 
            this.signup.Location = new System.Drawing.Point(530, 444);
            this.signup.Name = "signup";
            this.signup.Size = new System.Drawing.Size(60, 31);
            this.signup.TabIndex = 11;
            this.signup.Text = "Sign up";
            this.signup.UseVisualStyleBackColor = true;
            this.signup.Click += new System.EventHandler(this.button1_Click);
            // 
            // icon
            // 
            this.icon.BackColor = System.Drawing.Color.Transparent;
            this.icon.Image = global::part_01.Properties.Resources.icons8_course_50;
            this.icon.Location = new System.Drawing.Point(41, 26);
            this.icon.Name = "icon";
            this.icon.Size = new System.Drawing.Size(47, 35);
            this.icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.icon.TabIndex = 12;
            this.icon.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label4.ForeColor = System.Drawing.Color.Green;
            this.label4.Location = new System.Drawing.Point(103, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 31);
            this.label4.TabIndex = 13;
            this.label4.Text = "EduCore";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label6.ForeColor = System.Drawing.Color.Green;
            this.label6.Location = new System.Drawing.Point(441, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(268, 36);
            this.label6.TabIndex = 14;
            this.label6.Text = "Registration Form";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label7.Location = new System.Drawing.Point(420, 492);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(231, 18);
            this.label7.TabIndex = 15;
            this.label7.Text = "Already have an account? Back to";
            // 
            // BackLogin
            // 
            this.BackLogin.BackColor = System.Drawing.Color.Transparent;
            this.BackLogin.Location = new System.Drawing.Point(674, 489);
            this.BackLogin.Name = "BackLogin";
            this.BackLogin.Size = new System.Drawing.Size(65, 26);
            this.BackLogin.TabIndex = 16;
            this.BackLogin.Text = "Login";
            this.BackLogin.UseVisualStyleBackColor = false;
            this.BackLogin.Click += new System.EventHandler(this.BackLogin_Click);
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::part_01.Properties.Resources.Gemini_Generated_Image_usr4rxusr4rxusr4;
            this.ClientSize = new System.Drawing.Size(1081, 580);
            this.Controls.Add(this.BackLogin);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.icon);
            this.Controls.Add(this.signup);
            this.Controls.Add(this.InstructorButton);
            this.Controls.Add(this.studentButton);
            this.Controls.Add(this.password);
            this.Controls.Add(this.phone);
            this.Controls.Add(this.username);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.role);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fullname);
            this.Controls.Add(this.label1);
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.Load += new System.EventHandler(this.Registration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox fullname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label role;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.TextBox phone;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.RadioButton studentButton;
        private System.Windows.Forms.RadioButton InstructorButton;
        private System.Windows.Forms.Button signup;
        private System.Windows.Forms.PictureBox icon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button BackLogin;
    }
}