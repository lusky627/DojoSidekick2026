namespace DojoSidekick
{
    partial class frmSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSetup));
            this.btnExit = new System.Windows.Forms.Button();
            this.btnExportAttendance = new System.Windows.Forms.Button();
            this.ddlExportLocation = new System.Windows.Forms.ComboBox();
            this.txtExportFilename = new System.Windows.Forms.TextBox();
            this.btnExportToWeb = new System.Windows.Forms.Button();
            this.lblExecutablePath = new System.Windows.Forms.Label();
            this.lblBaseDirectory = new System.Windows.Forms.Label();
            this.txtExportStudentFilename = new System.Windows.Forms.TextBox();
            this.progBar = new System.Windows.Forms.ProgressBar();
            this.btnSyncDB = new System.Windows.Forms.Button();
            this.txtLocalMaxDate = new System.Windows.Forms.TextBox();
            this.txtRemoteMaxDate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblConnectionString = new System.Windows.Forms.Label();
            this.cbxUploadToFTP = new System.Windows.Forms.CheckBox();
            this.btnFullRestore = new System.Windows.Forms.Button();
            this.lstFTPFiles = new System.Windows.Forms.ListBox();
            this.btnListFTPFiles = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lstLocalBackups = new System.Windows.Forms.ListBox();
            this.btnListLocalBackups = new System.Windows.Forms.Button();
            this.btnRestoreDB = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRankAnalysis = new System.Windows.Forms.Button();
            this.btnRefreshAllRank = new System.Windows.Forms.Button();
            this.btnFullBackupMSSQL = new System.Windows.Forms.Button();
            this.btnResetActive = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBuildMaxAttendance = new System.Windows.Forms.Button();
            this.btnEmailTest = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rtbScreensResult = new System.Windows.Forms.RichTextBox();
            this.txtSlideShowScreen = new System.Windows.Forms.TextBox();
            this.lblScreens = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblURL = new System.Windows.Forms.Label();
            this.rtbURL = new System.Windows.Forms.RichTextBox();
            this.btnSaveSlideshowSetup = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1406, 43);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 143);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnExportAttendance
            // 
            this.btnExportAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportAttendance.Location = new System.Drawing.Point(1047, 1472);
            this.btnExportAttendance.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExportAttendance.Name = "btnExportAttendance";
            this.btnExportAttendance.Size = new System.Drawing.Size(152, 52);
            this.btnExportAttendance.TabIndex = 4;
            this.btnExportAttendance.Text = "Export Attendance Local";
            this.btnExportAttendance.UseVisualStyleBackColor = true;
            this.btnExportAttendance.Visible = false;
            this.btnExportAttendance.Click += new System.EventHandler(this.btnExportAttendance_Click);
            // 
            // ddlExportLocation
            // 
            this.ddlExportLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlExportLocation.FormattingEnabled = true;
            this.ddlExportLocation.Items.AddRange(new object[] {
            "d:\\",
            "e:\\",
            "f:\\",
            "g:\\",
            "c:\\temp\\",
            "c:\\temp\\SQLBackups\\",
            "c:\\isshinryu\\SQLBackups\\"});
            this.ddlExportLocation.Location = new System.Drawing.Point(40, 88);
            this.ddlExportLocation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ddlExportLocation.Name = "ddlExportLocation";
            this.ddlExportLocation.Size = new System.Drawing.Size(594, 60);
            this.ddlExportLocation.TabIndex = 5;
            this.ddlExportLocation.Text = "c:\\isshinryu\\SQLBackups\\";
            // 
            // txtExportFilename
            // 
            this.txtExportFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportFilename.Location = new System.Drawing.Point(1050, 1472);
            this.txtExportFilename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtExportFilename.Name = "txtExportFilename";
            this.txtExportFilename.Size = new System.Drawing.Size(408, 43);
            this.txtExportFilename.TabIndex = 6;
            this.txtExportFilename.Text = "tblEvents.csv";
            this.txtExportFilename.Visible = false;
            this.txtExportFilename.TextChanged += new System.EventHandler(this.txtExportFilename_TextChanged);
            // 
            // btnExportToWeb
            // 
            this.btnExportToWeb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportToWeb.Location = new System.Drawing.Point(886, 1472);
            this.btnExportToWeb.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExportToWeb.Name = "btnExportToWeb";
            this.btnExportToWeb.Size = new System.Drawing.Size(152, 52);
            this.btnExportToWeb.TabIndex = 4;
            this.btnExportToWeb.Text = "Export Attendance to Web";
            this.btnExportToWeb.UseVisualStyleBackColor = true;
            this.btnExportToWeb.Visible = false;
            this.btnExportToWeb.Click += new System.EventHandler(this.btnExportToWeb_Click);
            // 
            // lblExecutablePath
            // 
            this.lblExecutablePath.AutoSize = true;
            this.lblExecutablePath.Location = new System.Drawing.Point(38, 1485);
            this.lblExecutablePath.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExecutablePath.Name = "lblExecutablePath";
            this.lblExecutablePath.Size = new System.Drawing.Size(78, 20);
            this.lblExecutablePath.TabIndex = 7;
            this.lblExecutablePath.Text = "EXE path";
            // 
            // lblBaseDirectory
            // 
            this.lblBaseDirectory.AutoSize = true;
            this.lblBaseDirectory.Location = new System.Drawing.Point(38, 1505);
            this.lblBaseDirectory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaseDirectory.Name = "lblBaseDirectory";
            this.lblBaseDirectory.Size = new System.Drawing.Size(78, 20);
            this.lblBaseDirectory.TabIndex = 7;
            this.lblBaseDirectory.Text = "EXE path";
            // 
            // txtExportStudentFilename
            // 
            this.txtExportStudentFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportStudentFilename.Location = new System.Drawing.Point(1050, 1472);
            this.txtExportStudentFilename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtExportStudentFilename.Name = "txtExportStudentFilename";
            this.txtExportStudentFilename.Size = new System.Drawing.Size(408, 43);
            this.txtExportStudentFilename.TabIndex = 6;
            this.txtExportStudentFilename.Text = "tblStudents.csv";
            this.txtExportStudentFilename.Visible = false;
            // 
            // progBar
            // 
            this.progBar.Location = new System.Drawing.Point(696, 174);
            this.progBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progBar.Name = "progBar";
            this.progBar.Size = new System.Drawing.Size(312, 35);
            this.progBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progBar.TabIndex = 8;
            // 
            // btnSyncDB
            // 
            this.btnSyncDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSyncDB.Location = new System.Drawing.Point(708, 1485);
            this.btnSyncDB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSyncDB.Name = "btnSyncDB";
            this.btnSyncDB.Size = new System.Drawing.Size(152, 40);
            this.btnSyncDB.TabIndex = 9;
            this.btnSyncDB.Text = "Sync Database With Web";
            this.btnSyncDB.UseVisualStyleBackColor = true;
            this.btnSyncDB.Visible = false;
            this.btnSyncDB.Click += new System.EventHandler(this.btnSyncDB_Click);
            // 
            // txtLocalMaxDate
            // 
            this.txtLocalMaxDate.Location = new System.Drawing.Point(267, 1492);
            this.txtLocalMaxDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLocalMaxDate.Name = "txtLocalMaxDate";
            this.txtLocalMaxDate.Size = new System.Drawing.Size(202, 26);
            this.txtLocalMaxDate.TabIndex = 10;
            this.txtLocalMaxDate.Visible = false;
            // 
            // txtRemoteMaxDate
            // 
            this.txtRemoteMaxDate.Location = new System.Drawing.Point(495, 1494);
            this.txtRemoteMaxDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRemoteMaxDate.Name = "txtRemoteMaxDate";
            this.txtRemoteMaxDate.Size = new System.Drawing.Size(202, 26);
            this.txtRemoteMaxDate.TabIndex = 11;
            this.txtRemoteMaxDate.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(303, 1463);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "Local Max Date";
            this.label1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(526, 1465);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "Server Max Date";
            this.label2.Visible = false;
            // 
            // lblConnectionString
            // 
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Location = new System.Drawing.Point(38, 1465);
            this.lblConnectionString.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(78, 20);
            this.lblConnectionString.TabIndex = 14;
            this.lblConnectionString.Text = "EXE path";
            // 
            // cbxUploadToFTP
            // 
            this.cbxUploadToFTP.AutoSize = true;
            this.cbxUploadToFTP.Checked = true;
            this.cbxUploadToFTP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxUploadToFTP.ForeColor = System.Drawing.Color.White;
            this.cbxUploadToFTP.Location = new System.Drawing.Point(783, 28);
            this.cbxUploadToFTP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxUploadToFTP.Name = "cbxUploadToFTP";
            this.cbxUploadToFTP.Size = new System.Drawing.Size(137, 24);
            this.cbxUploadToFTP.TabIndex = 15;
            this.cbxUploadToFTP.Text = "Upload to FTP";
            this.cbxUploadToFTP.UseVisualStyleBackColor = true;
            // 
            // btnFullRestore
            // 
            this.btnFullRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullRestore.Location = new System.Drawing.Point(1438, 825);
            this.btnFullRestore.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnFullRestore.Name = "btnFullRestore";
            this.btnFullRestore.Size = new System.Drawing.Size(152, 62);
            this.btnFullRestore.TabIndex = 4;
            this.btnFullRestore.Text = "Download";
            this.btnFullRestore.UseVisualStyleBackColor = true;
            this.btnFullRestore.Click += new System.EventHandler(this.btnFullRestore_Click);
            // 
            // lstFTPFiles
            // 
            this.lstFTPFiles.FormattingEnabled = true;
            this.lstFTPFiles.ItemHeight = 20;
            this.lstFTPFiles.Location = new System.Drawing.Point(1161, 695);
            this.lstFTPFiles.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstFTPFiles.Name = "lstFTPFiles";
            this.lstFTPFiles.Size = new System.Drawing.Size(427, 104);
            this.lstFTPFiles.TabIndex = 16;
            // 
            // btnListFTPFiles
            // 
            this.btnListFTPFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListFTPFiles.Location = new System.Drawing.Point(1161, 826);
            this.btnListFTPFiles.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnListFTPFiles.Name = "btnListFTPFiles";
            this.btnListFTPFiles.Size = new System.Drawing.Size(159, 62);
            this.btnListFTPFiles.TabIndex = 17;
            this.btnListFTPFiles.Text = "List FTP Files";
            this.btnListFTPFiles.UseVisualStyleBackColor = true;
            this.btnListFTPFiles.Click += new System.EventHandler(this.btnListFTPFiles_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1311, 651);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 39);
            this.label3.TabIndex = 14;
            this.label3.Text = "FTP Files";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1248, 897);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(255, 39);
            this.label4.TabIndex = 14;
            this.label4.Text = "Local Backup Files";
            // 
            // lstLocalBackups
            // 
            this.lstLocalBackups.FormattingEnabled = true;
            this.lstLocalBackups.ItemHeight = 20;
            this.lstLocalBackups.Location = new System.Drawing.Point(1159, 942);
            this.lstLocalBackups.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstLocalBackups.Name = "lstLocalBackups";
            this.lstLocalBackups.Size = new System.Drawing.Size(427, 104);
            this.lstLocalBackups.TabIndex = 16;
            // 
            // btnListLocalBackups
            // 
            this.btnListLocalBackups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListLocalBackups.Location = new System.Drawing.Point(1161, 1056);
            this.btnListLocalBackups.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnListLocalBackups.Name = "btnListLocalBackups";
            this.btnListLocalBackups.Size = new System.Drawing.Size(159, 62);
            this.btnListLocalBackups.TabIndex = 17;
            this.btnListLocalBackups.Text = "Refresh Local List";
            this.btnListLocalBackups.UseVisualStyleBackColor = true;
            this.btnListLocalBackups.Click += new System.EventHandler(this.btnListLocalBackups_Click);
            // 
            // btnRestoreDB
            // 
            this.btnRestoreDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestoreDB.Location = new System.Drawing.Point(1431, 1058);
            this.btnRestoreDB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRestoreDB.Name = "btnRestoreDB";
            this.btnRestoreDB.Size = new System.Drawing.Size(159, 62);
            this.btnRestoreDB.TabIndex = 17;
            this.btnRestoreDB.Text = "Restore DB";
            this.btnRestoreDB.UseVisualStyleBackColor = true;
            this.btnRestoreDB.Click += new System.EventHandler(this.btnRestoreDB_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(18, 618);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1044, 327);
            this.richTextBox1.TabIndex = 18;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 545);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(295, 54);
            this.label5.TabIndex = 19;
            this.label5.Text = "Revision Notes";
            // 
            // btnRankAnalysis
            // 
            this.btnRankAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRankAnalysis.Location = new System.Drawing.Point(10, 18);
            this.btnRankAnalysis.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRankAnalysis.Name = "btnRankAnalysis";
            this.btnRankAnalysis.Size = new System.Drawing.Size(156, 94);
            this.btnRankAnalysis.TabIndex = 21;
            this.btnRankAnalysis.Text = "Rank Analysis";
            this.btnRankAnalysis.UseVisualStyleBackColor = true;
            this.btnRankAnalysis.Click += new System.EventHandler(this.btnRankAnalysis_Click);
            // 
            // btnRefreshAllRank
            // 
            this.btnRefreshAllRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshAllRank.Location = new System.Drawing.Point(804, 20);
            this.btnRefreshAllRank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefreshAllRank.Name = "btnRefreshAllRank";
            this.btnRefreshAllRank.Size = new System.Drawing.Size(208, 91);
            this.btnRefreshAllRank.TabIndex = 23;
            this.btnRefreshAllRank.Text = "Refresh ALL Rank";
            this.btnRefreshAllRank.UseVisualStyleBackColor = true;
            this.btnRefreshAllRank.Click += new System.EventHandler(this.btnRefreshAllRank_Click);
            // 
            // btnFullBackupMSSQL
            // 
            this.btnFullBackupMSSQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullBackupMSSQL.Location = new System.Drawing.Point(783, 63);
            this.btnFullBackupMSSQL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnFullBackupMSSQL.Name = "btnFullBackupMSSQL";
            this.btnFullBackupMSSQL.Size = new System.Drawing.Size(152, 102);
            this.btnFullBackupMSSQL.TabIndex = 24;
            this.btnFullBackupMSSQL.Text = "Full Backup MSSQL";
            this.btnFullBackupMSSQL.UseVisualStyleBackColor = true;
            this.btnFullBackupMSSQL.Click += new System.EventHandler(this.btnFullBackupMSSQL_Click);
            // 
            // btnResetActive
            // 
            this.btnResetActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetActive.Location = new System.Drawing.Point(534, 20);
            this.btnResetActive.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnResetActive.Name = "btnResetActive";
            this.btnResetActive.Size = new System.Drawing.Size(261, 91);
            this.btnResetActive.TabIndex = 23;
            this.btnResetActive.Text = "Update Student Status";
            this.btnResetActive.UseVisualStyleBackColor = true;
            this.btnResetActive.Click += new System.EventHandler(this.btnResetActive_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnBuildMaxAttendance);
            this.panel1.Controls.Add(this.btnEmailTest);
            this.panel1.Controls.Add(this.btnResetActive);
            this.panel1.Controls.Add(this.btnRefreshAllRank);
            this.panel1.Controls.Add(this.btnRankAnalysis);
            this.panel1.Location = new System.Drawing.Point(18, 992);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1044, 156);
            this.panel1.TabIndex = 25;
            // 
            // btnBuildMaxAttendance
            // 
            this.btnBuildMaxAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuildMaxAttendance.Location = new System.Drawing.Point(316, 18);
            this.btnBuildMaxAttendance.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBuildMaxAttendance.Name = "btnBuildMaxAttendance";
            this.btnBuildMaxAttendance.Size = new System.Drawing.Size(208, 94);
            this.btnBuildMaxAttendance.TabIndex = 27;
            this.btnBuildMaxAttendance.Text = "Build Max Attendance";
            this.btnBuildMaxAttendance.UseVisualStyleBackColor = true;
            this.btnBuildMaxAttendance.Click += new System.EventHandler(this.btnBuildMaxAttendance_Click);
            // 
            // btnEmailTest
            // 
            this.btnEmailTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmailTest.Location = new System.Drawing.Point(176, 18);
            this.btnEmailTest.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEmailTest.Name = "btnEmailTest";
            this.btnEmailTest.Size = new System.Drawing.Size(132, 94);
            this.btnEmailTest.TabIndex = 24;
            this.btnEmailTest.Text = "Email Test";
            this.btnEmailTest.UseVisualStyleBackColor = true;
            this.btnEmailTest.Click += new System.EventHandler(this.btnEmailTest_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.btnFullBackupMSSQL);
            this.panel2.Controls.Add(this.ddlExportLocation);
            this.panel2.Controls.Add(this.progBar);
            this.panel2.Controls.Add(this.cbxUploadToFTP);
            this.panel2.Location = new System.Drawing.Point(18, 14);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1044, 224);
            this.panel2.TabIndex = 26;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(34, 51);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(254, 29);
            this.label6.TabIndex = 25;
            this.label6.Text = "Local Backup Location";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(9, 252);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(327, 54);
            this.label7.TabIndex = 19;
            this.label7.Text = "Slideshow Setup";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Teal;
            this.panel3.Controls.Add(this.btnSaveSlideshowSetup);
            this.panel3.Controls.Add(this.rtbURL);
            this.panel3.Controls.Add(this.rtbScreensResult);
            this.panel3.Controls.Add(this.txtSlideShowScreen);
            this.panel3.Controls.Add(this.lblURL);
            this.panel3.Controls.Add(this.lblScreens);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Location = new System.Drawing.Point(18, 311);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1044, 239);
            this.panel3.TabIndex = 28;
            // 
            // rtbScreensResult
            // 
            this.rtbScreensResult.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbScreensResult.Location = new System.Drawing.Point(288, 66);
            this.rtbScreensResult.Name = "rtbScreensResult";
            this.rtbScreensResult.Size = new System.Drawing.Size(722, 92);
            this.rtbScreensResult.TabIndex = 32;
            this.rtbScreensResult.Text = "Screen: 0 - 0,0 - -3840,2160";
            // 
            // txtSlideShowScreen
            // 
            this.txtSlideShowScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideShowScreen.Location = new System.Drawing.Point(288, 8);
            this.txtSlideShowScreen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSlideShowScreen.Name = "txtSlideShowScreen";
            this.txtSlideShowScreen.Size = new System.Drawing.Size(79, 43);
            this.txtSlideShowScreen.TabIndex = 29;
            this.txtSlideShowScreen.Text = "0";
            this.txtSlideShowScreen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblScreens
            // 
            this.lblScreens.AutoSize = true;
            this.lblScreens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScreens.ForeColor = System.Drawing.Color.White;
            this.lblScreens.Location = new System.Drawing.Point(0, 66);
            this.lblScreens.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScreens.Name = "lblScreens";
            this.lblScreens.Size = new System.Drawing.Size(280, 37);
            this.lblScreens.TabIndex = 28;
            this.lblScreens.Text = "Available Screens:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(20, 9);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(260, 37);
            this.label8.TabIndex = 28;
            this.label8.Text = "Show on Screen:";
            // 
            // lblURL
            // 
            this.lblURL.AutoSize = true;
            this.lblURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblURL.ForeColor = System.Drawing.Color.White;
            this.lblURL.Location = new System.Drawing.Point(6, 177);
            this.lblURL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblURL.Name = "lblURL";
            this.lblURL.Size = new System.Drawing.Size(89, 37);
            this.lblURL.TabIndex = 28;
            this.lblURL.Text = "URL:";
            // 
            // rtbURL
            // 
            this.rtbURL.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbURL.Location = new System.Drawing.Point(102, 164);
            this.rtbURL.Name = "rtbURL";
            this.rtbURL.Size = new System.Drawing.Size(908, 62);
            this.rtbURL.TabIndex = 32;
            this.rtbURL.Text = "Screen: 0 - 0,0 - -3840,2160";
            // 
            // btnSaveSlideshowSetup
            // 
            this.btnSaveSlideshowSetup.Location = new System.Drawing.Point(939, 9);
            this.btnSaveSlideshowSetup.Name = "btnSaveSlideshowSetup";
            this.btnSaveSlideshowSetup.Size = new System.Drawing.Size(75, 42);
            this.btnSaveSlideshowSetup.TabIndex = 33;
            this.btnSaveSlideshowSetup.Text = "Save";
            this.btnSaveSlideshowSetup.UseVisualStyleBackColor = true;
            this.btnSaveSlideshowSetup.Click += new System.EventHandler(this.btnSaveSlideshowSetup_Click);
            // 
            // frmSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(2050, 1122);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btnRestoreDB);
            this.Controls.Add(this.btnListLocalBackups);
            this.Controls.Add(this.btnListFTPFiles);
            this.Controls.Add(this.lstLocalBackups);
            this.Controls.Add(this.lstFTPFiles);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblConnectionString);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRemoteMaxDate);
            this.Controls.Add(this.txtLocalMaxDate);
            this.Controls.Add(this.btnSyncDB);
            this.Controls.Add(this.lblBaseDirectory);
            this.Controls.Add(this.lblExecutablePath);
            this.Controls.Add(this.txtExportStudentFilename);
            this.Controls.Add(this.txtExportFilename);
            this.Controls.Add(this.btnFullRestore);
            this.Controls.Add(this.btnExportToWeb);
            this.Controls.Add(this.btnExportAttendance);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setup";
            this.Load += new System.EventHandler(this.frmSetup_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnExportAttendance;
        private System.Windows.Forms.ComboBox ddlExportLocation;
        private System.Windows.Forms.TextBox txtExportFilename;
        private System.Windows.Forms.Button btnExportToWeb;
        private System.Windows.Forms.Label lblExecutablePath;
        private System.Windows.Forms.Label lblBaseDirectory;
        private System.Windows.Forms.TextBox txtExportStudentFilename;
        private System.Windows.Forms.ProgressBar progBar;
        private System.Windows.Forms.Button btnSyncDB;
        private System.Windows.Forms.TextBox txtLocalMaxDate;
        private System.Windows.Forms.TextBox txtRemoteMaxDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblConnectionString;
        private System.Windows.Forms.CheckBox cbxUploadToFTP;
        private System.Windows.Forms.Button btnFullRestore;
        private System.Windows.Forms.ListBox lstFTPFiles;
        private System.Windows.Forms.Button btnListFTPFiles;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox lstLocalBackups;
        private System.Windows.Forms.Button btnListLocalBackups;
        private System.Windows.Forms.Button btnRestoreDB;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRankAnalysis;
        private System.Windows.Forms.Button btnRefreshAllRank;
        private System.Windows.Forms.Button btnFullBackupMSSQL;
        private System.Windows.Forms.Button btnResetActive;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnEmailTest;
        private System.Windows.Forms.Button btnBuildMaxAttendance;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtSlideShowScreen;
        private System.Windows.Forms.Label lblScreens;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RichTextBox rtbScreensResult;
        private System.Windows.Forms.RichTextBox rtbURL;
        private System.Windows.Forms.Label lblURL;
        private System.Windows.Forms.Button btnSaveSlideshowSetup;
    }
}