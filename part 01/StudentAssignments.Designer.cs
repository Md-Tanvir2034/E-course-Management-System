namespace part_01
{
    partial class StudentAssignments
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
            this.gridAssignments = new System.Windows.Forms.DataGridView();
            this.btnOpen = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridAssignments)).BeginInit();
            this.SuspendLayout();
            // 
            // gridAssignments
            // 
            this.gridAssignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAssignments.Location = new System.Drawing.Point(533, 90);
            this.gridAssignments.Name = "gridAssignments";
            this.gridAssignments.RowHeadersWidth = 51;
            this.gridAssignments.RowTemplate.Height = 24;
            this.gridAssignments.Size = new System.Drawing.Size(429, 352);
            this.gridAssignments.TabIndex = 0;
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(696, 471);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(87, 42);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            // 
            // back
            // 
            this.back.Location = new System.Drawing.Point(409, 471);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(87, 42);
            this.back.TabIndex = 2;
            this.back.Text = "Back";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click_1);
            // 
            // StudentAssignments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 580);
            this.Controls.Add(this.back);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.gridAssignments);
            this.Name = "StudentAssignments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentAssignments";
            this.Load += new System.EventHandler(this.StudentAssignments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridAssignments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridAssignments;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button back;
    }
}