namespace DojoSidekick
{
    partial class Main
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.btnStudent = new System.Windows.Forms.Button();
            this.btnSignin = new System.Windows.Forms.Button();
            this.btnActiveStudents = new System.Windows.Forms.Button();
            this.btnAttendanceInput = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnStudentDetailReport = new System.Windows.Forms.Button();
            this.gbxDBConnection = new System.Windows.Forms.GroupBox();
            this.rbRemoteConn = new System.Windows.Forms.RadioButton();
            this.rbLocalConn = new System.Windows.Forms.RadioButton();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.btnInactiveStudents = new System.Windows.Forms.Button();
            this.btnSetup = new System.Windows.Forms.Button();
            this.lblVersion = new System.Windows.Forms.Label();
            this.btnClassHistory = new System.Windows.Forms.Button();
            this.btnPrintPDFs = new System.Windows.Forms.Button();
            this.btnAttendanceRanking = new System.Windows.Forms.Button();
            this.btnRank = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbxDBConnection.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStudent
            // 
            this.btnStudent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStudent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnStudent.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudent.Image = global::DojoSidekick.Properties.Resources.studentEdit;
            this.btnStudent.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnStudent.Location = new System.Drawing.Point(1058, 186);
            this.btnStudent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStudent.Name = "btnStudent";
            this.btnStudent.Size = new System.Drawing.Size(180, 168);
            this.btnStudent.TabIndex = 3;
            this.btnStudent.Text = "Edit Students";
            this.btnStudent.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStudent.UseVisualStyleBackColor = true;
            this.btnStudent.Click += new System.EventHandler(this.btnStudent_Click);
            // 
            // btnSignin
            // 
            this.btnSignin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSignin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSignin.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignin.Image = global::DojoSidekick.Properties.Resources.reports;
            this.btnSignin.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSignin.Location = new System.Drawing.Point(1388, 186);
            this.btnSignin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSignin.Name = "btnSignin";
            this.btnSignin.Size = new System.Drawing.Size(180, 168);
            this.btnSignin.TabIndex = 5;
            this.btnSignin.Text = "Signin Window";
            this.btnSignin.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSignin.UseVisualStyleBackColor = true;
            this.btnSignin.Click += new System.EventHandler(this.btnSignin_Click);
            // 
            // btnActiveStudents
            // 
            this.btnActiveStudents.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnActiveStudents.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActiveStudents.Image = global::DojoSidekick.Properties.Resources.reportCardIcon;
            this.btnActiveStudents.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnActiveStudents.Location = new System.Drawing.Point(1234, 428);
            this.btnActiveStudents.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnActiveStudents.Name = "btnActiveStudents";
            this.btnActiveStudents.Size = new System.Drawing.Size(180, 146);
            this.btnActiveStudents.TabIndex = 6;
            this.btnActiveStudents.Text = "Reports";
            this.btnActiveStudents.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnActiveStudents.UseVisualStyleBackColor = true;
            this.btnActiveStudents.Click += new System.EventHandler(this.btnActiveStudents_Click);
            // 
            // btnAttendanceInput
            // 
            this.btnAttendanceInput.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttendanceInput.Location = new System.Drawing.Point(6, 735);
            this.btnAttendanceInput.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAttendanceInput.Name = "btnAttendanceInput";
            this.btnAttendanceInput.Size = new System.Drawing.Size(180, 154);
            this.btnAttendanceInput.TabIndex = 7;
            this.btnAttendanceInput.Text = "Attendance Input";
            this.btnAttendanceInput.UseVisualStyleBackColor = true;
            this.btnAttendanceInput.Visible = false;
            this.btnAttendanceInput.Click += new System.EventHandler(this.btnAttendanceInput_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Add.png");
            this.imageList1.Images.SetKeyName(1, "Back.png");
            this.imageList1.Images.SetKeyName(2, "Block.png");
            this.imageList1.Images.SetKeyName(3, "Check.png");
            // 
            // btnStudentDetailReport
            // 
            this.btnStudentDetailReport.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentDetailReport.Location = new System.Drawing.Point(207, 42);
            this.btnStudentDetailReport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStudentDetailReport.Name = "btnStudentDetailReport";
            this.btnStudentDetailReport.Size = new System.Drawing.Size(180, 169);
            this.btnStudentDetailReport.TabIndex = 10;
            this.btnStudentDetailReport.Text = "Student Detail Report";
            this.btnStudentDetailReport.UseVisualStyleBackColor = true;
            this.btnStudentDetailReport.Visible = false;
            this.btnStudentDetailReport.Click += new System.EventHandler(this.btnStudentDetailReport_Click);
            // 
            // gbxDBConnection
            // 
            this.gbxDBConnection.Controls.Add(this.rbRemoteConn);
            this.gbxDBConnection.Controls.Add(this.rbLocalConn);
            this.gbxDBConnection.Location = new System.Drawing.Point(354, 805);
            this.gbxDBConnection.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxDBConnection.Name = "gbxDBConnection";
            this.gbxDBConnection.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxDBConnection.Size = new System.Drawing.Size(254, 80);
            this.gbxDBConnection.TabIndex = 11;
            this.gbxDBConnection.TabStop = false;
            this.gbxDBConnection.Text = "Database Connection";
            this.gbxDBConnection.Visible = false;
            // 
            // rbRemoteConn
            // 
            this.rbRemoteConn.AutoSize = true;
            this.rbRemoteConn.Location = new System.Drawing.Point(124, 31);
            this.rbRemoteConn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbRemoteConn.Name = "rbRemoteConn";
            this.rbRemoteConn.Size = new System.Drawing.Size(91, 24);
            this.rbRemoteConn.TabIndex = 0;
            this.rbRemoteConn.TabStop = true;
            this.rbRemoteConn.Text = "Remote";
            this.rbRemoteConn.UseVisualStyleBackColor = true;
            this.rbRemoteConn.CheckedChanged += new System.EventHandler(this.rbRemoteConn_CheckedChanged);
            // 
            // rbLocalConn
            // 
            this.rbLocalConn.AutoSize = true;
            this.rbLocalConn.Location = new System.Drawing.Point(10, 31);
            this.rbLocalConn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbLocalConn.Name = "rbLocalConn";
            this.rbLocalConn.Size = new System.Drawing.Size(72, 24);
            this.rbLocalConn.TabIndex = 0;
            this.rbLocalConn.TabStop = true;
            this.rbLocalConn.Text = "Local";
            this.rbLocalConn.UseVisualStyleBackColor = true;
            this.rbLocalConn.CheckedChanged += new System.EventHandler(this.rbLocalConn_CheckedChanged);
            // 
            // txtConnectionString
            // 
            this.txtConnectionString.BackColor = System.Drawing.SystemColors.GrayText;
            this.txtConnectionString.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConnectionString.Location = new System.Drawing.Point(351, 775);
            this.txtConnectionString.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.Size = new System.Drawing.Size(220, 19);
            this.txtConnectionString.TabIndex = 12;
            this.txtConnectionString.Visible = false;
            // 
            // btnInactiveStudents
            // 
            this.btnInactiveStudents.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInactiveStudents.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInactiveStudents.Image = global::DojoSidekick.Properties.Resources.reportCardIcon;
            this.btnInactiveStudents.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnInactiveStudents.Location = new System.Drawing.Point(18, 42);
            this.btnInactiveStudents.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnInactiveStudents.Name = "btnInactiveStudents";
            this.btnInactiveStudents.Size = new System.Drawing.Size(180, 169);
            this.btnInactiveStudents.TabIndex = 6;
            this.btnInactiveStudents.Text = "InActive Students";
            this.btnInactiveStudents.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnInactiveStudents.UseVisualStyleBackColor = true;
            this.btnInactiveStudents.Visible = false;
            this.btnInactiveStudents.Click += new System.EventHandler(this.btnInactiveStudents_Click);
            // 
            // btnSetup
            // 
            this.btnSetup.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSetup.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetup.Image = global::DojoSidekick.Properties.Resources.wrench;
            this.btnSetup.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSetup.Location = new System.Drawing.Point(1234, 735);
            this.btnSetup.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(180, 154);
            this.btnSetup.TabIndex = 13;
            this.btnSetup.Text = "Setup";
            this.btnSetup.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSetup.UseVisualStyleBackColor = true;
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblVersion.Location = new System.Drawing.Point(0, 900);
            this.lblVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(51, 20);
            this.lblVersion.TabIndex = 14;
            this.lblVersion.Text = "label1";
            // 
            // btnClassHistory
            // 
            this.btnClassHistory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClassHistory.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClassHistory.Image = global::DojoSidekick.Properties.Resources.Attendance;
            this.btnClassHistory.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClassHistory.Location = new System.Drawing.Point(978, 735);
            this.btnClassHistory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClassHistory.Name = "btnClassHistory";
            this.btnClassHistory.Size = new System.Drawing.Size(213, 154);
            this.btnClassHistory.TabIndex = 10;
            this.btnClassHistory.Text = "Attendance";
            this.btnClassHistory.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClassHistory.UseVisualStyleBackColor = true;
            this.btnClassHistory.Click += new System.EventHandler(this.btnClassHistory_Click);
            // 
            // btnPrintPDFs
            // 
            this.btnPrintPDFs.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrintPDFs.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPDFs.Image = global::DojoSidekick.Properties.Resources.printer;
            this.btnPrintPDFs.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrintPDFs.Location = new System.Drawing.Point(1455, 735);
            this.btnPrintPDFs.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrintPDFs.Name = "btnPrintPDFs";
            this.btnPrintPDFs.Size = new System.Drawing.Size(180, 154);
            this.btnPrintPDFs.TabIndex = 10;
            this.btnPrintPDFs.Text = "Print PDFs";
            this.btnPrintPDFs.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrintPDFs.UseVisualStyleBackColor = true;
            this.btnPrintPDFs.Click += new System.EventHandler(this.btnPrintPDFs_Click);
            // 
            // btnAttendanceRanking
            // 
            this.btnAttendanceRanking.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAttendanceRanking.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttendanceRanking.Image = global::DojoSidekick.Properties.Resources.addedit;
            this.btnAttendanceRanking.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAttendanceRanking.Location = new System.Drawing.Point(738, 735);
            this.btnAttendanceRanking.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAttendanceRanking.Name = "btnAttendanceRanking";
            this.btnAttendanceRanking.Size = new System.Drawing.Size(213, 154);
            this.btnAttendanceRanking.TabIndex = 10;
            this.btnAttendanceRanking.Text = "Attendance Ranking";
            this.btnAttendanceRanking.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAttendanceRanking.UseVisualStyleBackColor = true;
            this.btnAttendanceRanking.Click += new System.EventHandler(this.btnAttendanceRanking_Click);
            // 
            // btnRank
            // 
            this.btnRank.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRank.Location = new System.Drawing.Point(1576, 185);
            this.btnRank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRank.Name = "btnRank";
            this.btnRank.Size = new System.Drawing.Size(180, 169);
            this.btnRank.TabIndex = 18;
            this.btnRank.Text = "Edit Rank";
            this.btnRank.UseVisualStyleBackColor = true;
            this.btnRank.Visible = false;
            this.btnRank.Click += new System.EventHandler(this.btnRank_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.Location = new System.Drawing.Point(1698, 5);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(66, 52);
            this.btnClose.TabIndex = 19;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DojoSidekick.Properties.Resources.DojoSidekickMainBackground_Reverse1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1768, 920);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRank);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.btnSetup);
            this.Controls.Add(this.txtConnectionString);
            this.Controls.Add(this.gbxDBConnection);
            this.Controls.Add(this.btnPrintPDFs);
            this.Controls.Add(this.btnAttendanceRanking);
            this.Controls.Add(this.btnClassHistory);
            this.Controls.Add(this.btnStudentDetailReport);
            this.Controls.Add(this.btnAttendanceInput);
            this.Controls.Add(this.btnInactiveStudents);
            this.Controls.Add(this.btnActiveStudents);
            this.Controls.Add(this.btnSignin);
            this.Controls.Add(this.btnStudent);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DojoSidekick Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Main_Load);
            this.gbxDBConnection.ResumeLayout(false);
            this.gbxDBConnection.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStudent;
        private System.Windows.Forms.Button btnSignin;
        private System.Windows.Forms.Button btnActiveStudents;
        private System.Windows.Forms.Button btnAttendanceInput;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnStudentDetailReport;
        private System.Windows.Forms.GroupBox gbxDBConnection;
        private System.Windows.Forms.RadioButton rbRemoteConn;
        private System.Windows.Forms.RadioButton rbLocalConn;
        private System.Windows.Forms.TextBox txtConnectionString;
        private System.Windows.Forms.Button btnInactiveStudents;
        private System.Windows.Forms.Button btnSetup;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Button btnClassHistory;
        private System.Windows.Forms.Button btnPrintPDFs;
        private System.Windows.Forms.Button btnAttendanceRanking;
        private System.Windows.Forms.Button btnRank;
        private System.Windows.Forms.Button btnClose;
    }
}

