namespace part_01
{
    partial class AssignmentUpload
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
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.gridAssignments = new System.Windows.Forms.DataGridView();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridAssignments)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCourse
            // 
            this.cmbCourse.FormattingEnabled = true;
            this.cmbCourse.Location = new System.Drawing.Point(181, 93);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(308, 24);
            this.cmbCourse.TabIndex = 0;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(181, 188);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(332, 22);
            this.txtTitle.TabIndex = 1;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(271, 259);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(135, 39);
            this.btnUpload.TabIndex = 2;
            this.btnUpload.Text = "Upload ";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click_1);
            // 
            // gridAssignments
            // 
            this.gridAssignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAssignments.Location = new System.Drawing.Point(571, 95);
            this.gridAssignments.Name = "gridAssignments";
            this.gridAssignments.RowHeadersWidth = 51;
            this.gridAssignments.RowTemplate.Height = 24;
            this.gridAssignments.Size = new System.Drawing.Size(398, 346);
            this.gridAssignments.TabIndex = 3;
            // 
            // back
            // 
            this.back.Location = new System.Drawing.Point(413, 482);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(135, 39);
            this.back.TabIndex = 4;
            this.back.Text = "Back";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click_1);
            // 
            // AssignmentUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 580);
            this.Controls.Add(this.back);
            this.Controls.Add(this.gridAssignments);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.cmbCourse);
            this.Name = "AssignmentUpload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssignmentUpload";
            this.Load += new System.EventHandler(this.AssignmentUpload_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridAssignments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.DataGridView gridAssignments;
        private System.Windows.Forms.Button back;
    }
}