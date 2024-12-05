namespace DojoSidekick
{
    partial class frmReports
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
            this.btnStudentDetailReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnInactiveStudents = new System.Windows.Forms.Button();
            this.btnActiveStudents = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnActiveByAge = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStudentDetailReport
            // 
            this.btnStudentDetailReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStudentDetailReport.BackColor = System.Drawing.SystemColors.Control;
            this.btnStudentDetailReport.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnStudentDetailReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudentDetailReport.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentDetailReport.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnStudentDetailReport.Location = new System.Drawing.Point(496, 62);
            this.btnStudentDetailReport.Name = "btnStudentDetailReport";
            this.btnStudentDetailReport.Size = new System.Drawing.Size(125, 73);
            this.btnStudentDetailReport.TabIndex = 13;
            this.btnStudentDetailReport.Text = "Active Students";
            this.btnStudentDetailReport.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStudentDetailReport.UseVisualStyleBackColor = false;
            this.btnStudentDetailReport.Click += new System.EventHandler(this.btnStudentDetailReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1067, 138);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(97, 76);
            this.btnExit.TabIndex = 14;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.RosyBrown;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnActiveByAge);
            this.panel1.Controls.Add(this.btnInactiveStudents);
            this.panel1.Controls.Add(this.btnActiveStudents);
            this.panel1.Location = new System.Drawing.Point(431, 138);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(630, 244);
            this.panel1.TabIndex = 16;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DojoSidekick.Properties.Resources.StudentStatus;
            this.pictureBox2.Location = new System.Drawing.Point(25, 55);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(441, 184);
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(279, 38);
            this.label1.TabIndex = 18;
            this.label1.Text = "Class Status Report";
            // 
            // btnInactiveStudents
            // 
            this.btnInactiveStudents.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInactiveStudents.BackColor = System.Drawing.SystemColors.Control;
            this.btnInactiveStudents.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnInactiveStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInactiveStudents.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInactiveStudents.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnInactiveStudents.Location = new System.Drawing.Point(496, 84);
            this.btnInactiveStudents.Name = "btnInactiveStudents";
            this.btnInactiveStudents.Size = new System.Drawing.Size(120, 70);
            this.btnInactiveStudents.TabIndex = 16;
            this.btnInactiveStudents.Text = "InActive Students";
            this.btnInactiveStudents.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnInactiveStudents.UseVisualStyleBackColor = false;
            this.btnInactiveStudents.Click += new System.EventHandler(this.btnInactiveStudents_Click_1);
            // 
            // btnActiveStudents
            // 
            this.btnActiveStudents.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnActiveStudents.BackColor = System.Drawing.SystemColors.Control;
            this.btnActiveStudents.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnActiveStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActiveStudents.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActiveStudents.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnActiveStudents.Location = new System.Drawing.Point(496, 9);
            this.btnActiveStudents.Name = "btnActiveStudents";
            this.btnActiveStudents.Size = new System.Drawing.Size(120, 69);
            this.btnActiveStudents.TabIndex = 17;
            this.btnActiveStudents.Text = "Active Students";
            this.btnActiveStudents.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnActiveStudents.UseVisualStyleBackColor = false;
            this.btnActiveStudents.Click += new System.EventHandler(this.btnActiveStudents_Click_1);
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.BackColor = System.Drawing.Color.RosyBrown;
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btnStudentDetailReport);
            this.panel2.Location = new System.Drawing.Point(431, 388);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(630, 269);
            this.panel2.TabIndex = 19;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DojoSidekick.Properties.Resources.StudentDetailReport;
            this.pictureBox1.Location = new System.Drawing.Point(25, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(441, 160);
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(293, 38);
            this.label2.TabIndex = 18;
            this.label2.Text = "Student Info Sheets";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnActiveByAge
            // 
            this.btnActiveByAge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnActiveByAge.BackColor = System.Drawing.SystemColors.Control;
            this.btnActiveByAge.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnActiveByAge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActiveByAge.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActiveByAge.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnActiveByAge.Location = new System.Drawing.Point(496, 160);
            this.btnActiveByAge.Name = "btnActiveByAge";
            this.btnActiveByAge.Size = new System.Drawing.Size(120, 70);
            this.btnActiveByAge.TabIndex = 16;
            this.btnActiveByAge.Text = "Active By Age";
            this.btnActiveByAge.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnActiveByAge.UseVisualStyleBackColor = false;
            this.btnActiveByAge.Click += new System.EventHandler(this.btnActiveByAge_Click);
            // 
            // frmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DojoSidekick.Properties.Resources.DojoSidekickMainBackground_Reverse1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1171, 669);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnExit);
            this.Name = "frmReports";
            this.Text = "frmReports";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStudentDetailReport;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnInactiveStudents;
        private System.Windows.Forms.Button btnActiveStudents;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnActiveByAge;
    }
}