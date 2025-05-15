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
            this.txtExportFilename = new System.Windows.Forms.TextBox();
            this.btnExportToWeb = new System.Windows.Forms.Button();
            this.lblExecutablePath = new System.Windows.Forms.Label();
            this.lblBaseDirectory = new System.Windows.Forms.Label();
            this.txtExportStudentFilename = new System.Windows.Forms.TextBox();
            this.btnSyncDB = new System.Windows.Forms.Button();
            this.txtLocalMaxDate = new System.Windows.Forms.TextBox();
            this.txtRemoteMaxDate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblConnectionString = new System.Windows.Forms.Label();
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
            this.btnResetActive = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBuildMaxAttendance = new System.Windows.Forms.Button();
            this.btnEmailTest = new System.Windows.Forms.Button();
            this.rtbScreensResult = new System.Windows.Forms.RichTextBox();
            this.lblScreens = new System.Windows.Forms.Label();
            this.btnFullBackupMSSQL = new System.Windows.Forms.Button();
            this.ddlExportLocation = new System.Windows.Forms.ComboBox();
            this.progBar = new System.Windows.Forms.ProgressBar();
            this.cbxUploadToFTP = new System.Windows.Forms.CheckBox();
            this.sfDataGrid1 = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNewSetupParam = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbxSlideshowMaximize = new System.Windows.Forms.CheckBox();
            this.txtSlideshowHeight = new System.Windows.Forms.TextBox();
            this.txtSlideshowWidth = new System.Windows.Forms.TextBox();
            this.txtSlideshowY = new System.Windows.Forms.TextBox();
            this.txtSlideshowX = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSlideshowURL = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cbxTimerMaximized = new System.Windows.Forms.CheckBox();
            this.txtTimerHeight = new System.Windows.Forms.TextBox();
            this.txtTimerWidth = new System.Windows.Forms.TextBox();
            this.txtTimerY = new System.Windows.Forms.TextBox();
            this.txtTimerX = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtAudioPlayer = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.btnRefreshScreens = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sfDataGrid1)).BeginInit();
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
            this.btnExit.Location = new System.Drawing.Point(1204, 26);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(120, 93);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnExportAttendance
            // 
            this.btnExportAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportAttendance.Location = new System.Drawing.Point(698, 957);
            this.btnExportAttendance.Name = "btnExportAttendance";
            this.btnExportAttendance.Size = new System.Drawing.Size(101, 34);
            this.btnExportAttendance.TabIndex = 4;
            this.btnExportAttendance.Text = "Export Attendance Local";
            this.btnExportAttendance.UseVisualStyleBackColor = true;
            this.btnExportAttendance.Visible = false;
            this.btnExportAttendance.Click += new System.EventHandler(this.btnExportAttendance_Click);
            // 
            // txtExportFilename
            // 
            this.txtExportFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportFilename.Location = new System.Drawing.Point(700, 957);
            this.txtExportFilename.Name = "txtExportFilename";
            this.txtExportFilename.Size = new System.Drawing.Size(273, 31);
            this.txtExportFilename.TabIndex = 6;
            this.txtExportFilename.Text = "tblEvents.csv";
            this.txtExportFilename.Visible = false;
            this.txtExportFilename.TextChanged += new System.EventHandler(this.txtExportFilename_TextChanged);
            // 
            // btnExportToWeb
            // 
            this.btnExportToWeb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportToWeb.Location = new System.Drawing.Point(591, 957);
            this.btnExportToWeb.Name = "btnExportToWeb";
            this.btnExportToWeb.Size = new System.Drawing.Size(101, 34);
            this.btnExportToWeb.TabIndex = 4;
            this.btnExportToWeb.Text = "Export Attendance to Web";
            this.btnExportToWeb.UseVisualStyleBackColor = true;
            this.btnExportToWeb.Visible = false;
            this.btnExportToWeb.Click += new System.EventHandler(this.btnExportToWeb_Click);
            // 
            // lblExecutablePath
            // 
            this.lblExecutablePath.AutoSize = true;
            this.lblExecutablePath.Location = new System.Drawing.Point(25, 965);
            this.lblExecutablePath.Name = "lblExecutablePath";
            this.lblExecutablePath.Size = new System.Drawing.Size(52, 13);
            this.lblExecutablePath.TabIndex = 7;
            this.lblExecutablePath.Text = "EXE path";
            // 
            // lblBaseDirectory
            // 
            this.lblBaseDirectory.AutoSize = true;
            this.lblBaseDirectory.Location = new System.Drawing.Point(25, 978);
            this.lblBaseDirectory.Name = "lblBaseDirectory";
            this.lblBaseDirectory.Size = new System.Drawing.Size(52, 13);
            this.lblBaseDirectory.TabIndex = 7;
            this.lblBaseDirectory.Text = "EXE path";
            // 
            // txtExportStudentFilename
            // 
            this.txtExportStudentFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportStudentFilename.Location = new System.Drawing.Point(700, 957);
            this.txtExportStudentFilename.Name = "txtExportStudentFilename";
            this.txtExportStudentFilename.Size = new System.Drawing.Size(273, 31);
            this.txtExportStudentFilename.TabIndex = 6;
            this.txtExportStudentFilename.Text = "tblStudents.csv";
            this.txtExportStudentFilename.Visible = false;
            // 
            // btnSyncDB
            // 
            this.btnSyncDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSyncDB.Location = new System.Drawing.Point(472, 965);
            this.btnSyncDB.Name = "btnSyncDB";
            this.btnSyncDB.Size = new System.Drawing.Size(101, 26);
            this.btnSyncDB.TabIndex = 9;
            this.btnSyncDB.Text = "Sync Database With Web";
            this.btnSyncDB.UseVisualStyleBackColor = true;
            this.btnSyncDB.Visible = false;
            this.btnSyncDB.Click += new System.EventHandler(this.btnSyncDB_Click);
            // 
            // txtLocalMaxDate
            // 
            this.txtLocalMaxDate.Location = new System.Drawing.Point(178, 970);
            this.txtLocalMaxDate.Name = "txtLocalMaxDate";
            this.txtLocalMaxDate.Size = new System.Drawing.Size(136, 20);
            this.txtLocalMaxDate.TabIndex = 10;
            this.txtLocalMaxDate.Visible = false;
            // 
            // txtRemoteMaxDate
            // 
            this.txtRemoteMaxDate.Location = new System.Drawing.Point(330, 971);
            this.txtRemoteMaxDate.Name = "txtRemoteMaxDate";
            this.txtRemoteMaxDate.Size = new System.Drawing.Size(136, 20);
            this.txtRemoteMaxDate.TabIndex = 11;
            this.txtRemoteMaxDate.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(202, 951);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Local Max Date";
            this.label1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(351, 952);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Server Max Date";
            this.label2.Visible = false;
            // 
            // lblConnectionString
            // 
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Location = new System.Drawing.Point(25, 952);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(52, 13);
            this.lblConnectionString.TabIndex = 14;
            this.lblConnectionString.Text = "EXE path";
            // 
            // btnFullRestore
            // 
            this.btnFullRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullRestore.Location = new System.Drawing.Point(959, 536);
            this.btnFullRestore.Name = "btnFullRestore";
            this.btnFullRestore.Size = new System.Drawing.Size(101, 40);
            this.btnFullRestore.TabIndex = 4;
            this.btnFullRestore.Text = "Download";
            this.btnFullRestore.UseVisualStyleBackColor = true;
            this.btnFullRestore.Click += new System.EventHandler(this.btnFullRestore_Click);
            // 
            // lstFTPFiles
            // 
            this.lstFTPFiles.FormattingEnabled = true;
            this.lstFTPFiles.Location = new System.Drawing.Point(773, 487);
            this.lstFTPFiles.Name = "lstFTPFiles";
            this.lstFTPFiles.Size = new System.Drawing.Size(286, 43);
            this.lstFTPFiles.TabIndex = 16;
            // 
            // btnListFTPFiles
            // 
            this.btnListFTPFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListFTPFiles.Location = new System.Drawing.Point(774, 537);
            this.btnListFTPFiles.Name = "btnListFTPFiles";
            this.btnListFTPFiles.Size = new System.Drawing.Size(106, 40);
            this.btnListFTPFiles.TabIndex = 17;
            this.btnListFTPFiles.Text = "List FTP Files";
            this.btnListFTPFiles.UseVisualStyleBackColor = true;
            this.btnListFTPFiles.Click += new System.EventHandler(this.btnListFTPFiles_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(873, 458);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 26);
            this.label3.TabIndex = 14;
            this.label3.Text = "FTP Files";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(832, 583);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 26);
            this.label4.TabIndex = 14;
            this.label4.Text = "Local Backup Files";
            // 
            // lstLocalBackups
            // 
            this.lstLocalBackups.FormattingEnabled = true;
            this.lstLocalBackups.Location = new System.Drawing.Point(773, 612);
            this.lstLocalBackups.Name = "lstLocalBackups";
            this.lstLocalBackups.Size = new System.Drawing.Size(286, 69);
            this.lstLocalBackups.TabIndex = 16;
            // 
            // btnListLocalBackups
            // 
            this.btnListLocalBackups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListLocalBackups.Location = new System.Drawing.Point(774, 686);
            this.btnListLocalBackups.Name = "btnListLocalBackups";
            this.btnListLocalBackups.Size = new System.Drawing.Size(106, 40);
            this.btnListLocalBackups.TabIndex = 17;
            this.btnListLocalBackups.Text = "Refresh Local List";
            this.btnListLocalBackups.UseVisualStyleBackColor = true;
            this.btnListLocalBackups.Click += new System.EventHandler(this.btnListLocalBackups_Click);
            // 
            // btnRestoreDB
            // 
            this.btnRestoreDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestoreDB.Location = new System.Drawing.Point(954, 688);
            this.btnRestoreDB.Name = "btnRestoreDB";
            this.btnRestoreDB.Size = new System.Drawing.Size(106, 40);
            this.btnRestoreDB.TabIndex = 17;
            this.btnRestoreDB.Text = "Restore DB";
            this.btnRestoreDB.UseVisualStyleBackColor = true;
            this.btnRestoreDB.Click += new System.EventHandler(this.btnRestoreDB_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(12, 402);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(697, 214);
            this.richTextBox1.TabIndex = 18;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 354);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(197, 36);
            this.label5.TabIndex = 19;
            this.label5.Text = "Revision Notes";
            // 
            // btnRankAnalysis
            // 
            this.btnRankAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRankAnalysis.Location = new System.Drawing.Point(7, 12);
            this.btnRankAnalysis.Name = "btnRankAnalysis";
            this.btnRankAnalysis.Size = new System.Drawing.Size(104, 61);
            this.btnRankAnalysis.TabIndex = 21;
            this.btnRankAnalysis.Text = "Rank Analysis";
            this.btnRankAnalysis.UseVisualStyleBackColor = true;
            this.btnRankAnalysis.Click += new System.EventHandler(this.btnRankAnalysis_Click);
            // 
            // btnRefreshAllRank
            // 
            this.btnRefreshAllRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshAllRank.Location = new System.Drawing.Point(536, 13);
            this.btnRefreshAllRank.Name = "btnRefreshAllRank";
            this.btnRefreshAllRank.Size = new System.Drawing.Size(139, 59);
            this.btnRefreshAllRank.TabIndex = 23;
            this.btnRefreshAllRank.Text = "Refresh ALL Rank";
            this.btnRefreshAllRank.UseVisualStyleBackColor = true;
            this.btnRefreshAllRank.Click += new System.EventHandler(this.btnRefreshAllRank_Click);
            // 
            // btnResetActive
            // 
            this.btnResetActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetActive.Location = new System.Drawing.Point(356, 13);
            this.btnResetActive.Name = "btnResetActive";
            this.btnResetActive.Size = new System.Drawing.Size(174, 59);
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
            this.panel1.Location = new System.Drawing.Point(12, 645);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(697, 103);
            this.panel1.TabIndex = 25;
            // 
            // btnBuildMaxAttendance
            // 
            this.btnBuildMaxAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuildMaxAttendance.Location = new System.Drawing.Point(211, 12);
            this.btnBuildMaxAttendance.Name = "btnBuildMaxAttendance";
            this.btnBuildMaxAttendance.Size = new System.Drawing.Size(139, 61);
            this.btnBuildMaxAttendance.TabIndex = 27;
            this.btnBuildMaxAttendance.Text = "Build Max Attendance";
            this.btnBuildMaxAttendance.UseVisualStyleBackColor = true;
            this.btnBuildMaxAttendance.Click += new System.EventHandler(this.btnBuildMaxAttendance_Click);
            // 
            // btnEmailTest
            // 
            this.btnEmailTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmailTest.Location = new System.Drawing.Point(117, 12);
            this.btnEmailTest.Name = "btnEmailTest";
            this.btnEmailTest.Size = new System.Drawing.Size(88, 61);
            this.btnEmailTest.TabIndex = 24;
            this.btnEmailTest.Text = "Email Test";
            this.btnEmailTest.UseVisualStyleBackColor = true;
            this.btnEmailTest.Click += new System.EventHandler(this.btnEmailTest_Click);
            // 
            // rtbScreensResult
            // 
            this.rtbScreensResult.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbScreensResult.Location = new System.Drawing.Point(775, 395);
            this.rtbScreensResult.Margin = new System.Windows.Forms.Padding(2);
            this.rtbScreensResult.Name = "rtbScreensResult";
            this.rtbScreensResult.Size = new System.Drawing.Size(429, 61);
            this.rtbScreensResult.TabIndex = 34;
            this.rtbScreensResult.Text = "Screen: 0 - 0,0 - -3840,2160";
            // 
            // lblScreens
            // 
            this.lblScreens.AutoSize = true;
            this.lblScreens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScreens.ForeColor = System.Drawing.Color.Black;
            this.lblScreens.Location = new System.Drawing.Point(820, 368);
            this.lblScreens.Name = "lblScreens";
            this.lblScreens.Size = new System.Drawing.Size(191, 25);
            this.lblScreens.TabIndex = 33;
            this.lblScreens.Text = "Available Screens:";
            // 
            // btnFullBackupMSSQL
            // 
            this.btnFullBackupMSSQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullBackupMSSQL.Location = new System.Drawing.Point(461, 310);
            this.btnFullBackupMSSQL.Name = "btnFullBackupMSSQL";
            this.btnFullBackupMSSQL.Size = new System.Drawing.Size(101, 66);
            this.btnFullBackupMSSQL.TabIndex = 39;
            this.btnFullBackupMSSQL.Text = "Full Backup MSSQL";
            this.btnFullBackupMSSQL.UseVisualStyleBackColor = true;
            this.btnFullBackupMSSQL.Click += new System.EventHandler(this.btnFullBackupMSSQL_Click);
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
            this.ddlExportLocation.Location = new System.Drawing.Point(12, 310);
            this.ddlExportLocation.Name = "ddlExportLocation";
            this.ddlExportLocation.Size = new System.Drawing.Size(426, 41);
            this.ddlExportLocation.TabIndex = 36;
            this.ddlExportLocation.Text = "c:\\isshinryu\\SQLBackups\\";
            // 
            // progBar
            // 
            this.progBar.Location = new System.Drawing.Point(568, 310);
            this.progBar.Name = "progBar";
            this.progBar.Size = new System.Drawing.Size(208, 23);
            this.progBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progBar.TabIndex = 37;
            // 
            // cbxUploadToFTP
            // 
            this.cbxUploadToFTP.AutoSize = true;
            this.cbxUploadToFTP.Checked = true;
            this.cbxUploadToFTP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxUploadToFTP.ForeColor = System.Drawing.Color.Black;
            this.cbxUploadToFTP.Location = new System.Drawing.Point(467, 379);
            this.cbxUploadToFTP.Name = "cbxUploadToFTP";
            this.cbxUploadToFTP.Size = new System.Drawing.Size(95, 17);
            this.cbxUploadToFTP.TabIndex = 38;
            this.cbxUploadToFTP.Text = "Upload to FTP";
            this.cbxUploadToFTP.UseVisualStyleBackColor = true;
            // 
            // sfDataGrid1
            // 
            this.sfDataGrid1.AccessibleName = "Table";
            this.sfDataGrid1.Location = new System.Drawing.Point(1066, 487);
            this.sfDataGrid1.Name = "sfDataGrid1";
            this.sfDataGrid1.Size = new System.Drawing.Size(83, 67);
            this.sfDataGrid1.TabIndex = 40;
            this.sfDataGrid1.Text = "sfDataGrid1";
            this.sfDataGrid1.CurrentCellEndEdit += new Syncfusion.WinForms.DataGrid.Events.CurrentCellEndEditEventHandler(this.sfDataGrid1_CurrentCellEndEdit);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(1168, 688);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 40);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNewSetupParam
            // 
            this.btnNewSetupParam.Location = new System.Drawing.Point(1077, 688);
            this.btnNewSetupParam.Name = "btnNewSetupParam";
            this.btnNewSetupParam.Size = new System.Drawing.Size(75, 40);
            this.btnNewSetupParam.TabIndex = 41;
            this.btnNewSetupParam.Text = "New";
            this.btnNewSetupParam.UseVisualStyleBackColor = true;
            this.btnNewSetupParam.Visible = false;
            this.btnNewSetupParam.Click += new System.EventHandler(this.btnNewSetupParam_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.cbxSlideshowMaximize);
            this.panel2.Controls.Add(this.txtSlideshowHeight);
            this.panel2.Controls.Add(this.txtSlideshowWidth);
            this.panel2.Controls.Add(this.txtSlideshowY);
            this.panel2.Controls.Add(this.txtSlideshowX);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(19, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(417, 123);
            this.panel2.TabIndex = 43;
            // 
            // cbxSlideshowMaximize
            // 
            this.cbxSlideshowMaximize.AutoSize = true;
            this.cbxSlideshowMaximize.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxSlideshowMaximize.Location = new System.Drawing.Point(260, 3);
            this.cbxSlideshowMaximize.Name = "cbxSlideshowMaximize";
            this.cbxSlideshowMaximize.Size = new System.Drawing.Size(134, 29);
            this.cbxSlideshowMaximize.TabIndex = 46;
            this.cbxSlideshowMaximize.Text = "Maximized";
            this.cbxSlideshowMaximize.UseVisualStyleBackColor = true;
            this.cbxSlideshowMaximize.CheckedChanged += new System.EventHandler(this.cbxSlideshowMaximize_CheckedChanged);
            // 
            // txtSlideshowHeight
            // 
            this.txtSlideshowHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowHeight.Location = new System.Drawing.Point(316, 75);
            this.txtSlideshowHeight.Name = "txtSlideshowHeight";
            this.txtSlideshowHeight.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowHeight.TabIndex = 45;
            this.txtSlideshowHeight.Text = "-3840";
            // 
            // txtSlideshowWidth
            // 
            this.txtSlideshowWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowWidth.Location = new System.Drawing.Point(151, 75);
            this.txtSlideshowWidth.Name = "txtSlideshowWidth";
            this.txtSlideshowWidth.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowWidth.TabIndex = 45;
            this.txtSlideshowWidth.Text = "-3840";
            // 
            // txtSlideshowY
            // 
            this.txtSlideshowY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowY.Location = new System.Drawing.Point(316, 38);
            this.txtSlideshowY.Name = "txtSlideshowY";
            this.txtSlideshowY.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowY.TabIndex = 45;
            this.txtSlideshowY.Text = "-3840";
            this.txtSlideshowY.Leave += new System.EventHandler(this.txtSlideshowY_Leave);
            // 
            // txtSlideshowX
            // 
            this.txtSlideshowX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowX.Location = new System.Drawing.Point(151, 38);
            this.txtSlideshowX.Name = "txtSlideshowX";
            this.txtSlideshowX.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowX.TabIndex = 45;
            this.txtSlideshowX.Text = "-3840";
            this.txtSlideshowX.Leave += new System.EventHandler(this.txtSlideshowX_Leave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(230, 78);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 25);
            this.label11.TabIndex = 44;
            this.label11.Text = "Height:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(68, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 25);
            this.label10.TabIndex = 44;
            this.label10.Text = "Width:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(281, 44);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(33, 25);
            this.label9.TabIndex = 44;
            this.label9.Text = "Y:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(25, 41);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 25);
            this.label8.TabIndex = 44;
            this.label8.Text = "Location X:";
            // 
            // txtSlideshowURL
            // 
            this.txtSlideshowURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowURL.Location = new System.Drawing.Point(172, 191);
            this.txtSlideshowURL.Name = "txtSlideshowURL";
            this.txtSlideshowURL.Size = new System.Drawing.Size(706, 31);
            this.txtSlideshowURL.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(2, 194);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(164, 25);
            this.label6.TabIndex = 44;
            this.label6.Text = "Slideshow URL:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(26, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 25);
            this.label7.TabIndex = 43;
            this.label7.Text = "Audio Player:";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.cbxTimerMaximized);
            this.panel3.Controls.Add(this.txtTimerHeight);
            this.panel3.Controls.Add(this.txtTimerWidth);
            this.panel3.Controls.Add(this.txtTimerY);
            this.panel3.Controls.Add(this.txtTimerX);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.label14);
            this.panel3.Controls.Add(this.label15);
            this.panel3.Controls.Add(this.label16);
            this.panel3.Location = new System.Drawing.Point(461, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(417, 123);
            this.panel3.TabIndex = 43;
            // 
            // cbxTimerMaximized
            // 
            this.cbxTimerMaximized.AutoSize = true;
            this.cbxTimerMaximized.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxTimerMaximized.Location = new System.Drawing.Point(260, 3);
            this.cbxTimerMaximized.Name = "cbxTimerMaximized";
            this.cbxTimerMaximized.Size = new System.Drawing.Size(134, 29);
            this.cbxTimerMaximized.TabIndex = 46;
            this.cbxTimerMaximized.Text = "Maximized";
            this.cbxTimerMaximized.UseVisualStyleBackColor = true;
            this.cbxTimerMaximized.CheckedChanged += new System.EventHandler(this.cbxTimerMaximized_CheckedChanged);
            // 
            // txtTimerHeight
            // 
            this.txtTimerHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerHeight.Location = new System.Drawing.Point(312, 78);
            this.txtTimerHeight.Name = "txtTimerHeight";
            this.txtTimerHeight.Size = new System.Drawing.Size(67, 31);
            this.txtTimerHeight.TabIndex = 45;
            this.txtTimerHeight.Text = "-3840";
            // 
            // txtTimerWidth
            // 
            this.txtTimerWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerWidth.Location = new System.Drawing.Point(147, 78);
            this.txtTimerWidth.Name = "txtTimerWidth";
            this.txtTimerWidth.Size = new System.Drawing.Size(67, 31);
            this.txtTimerWidth.TabIndex = 45;
            this.txtTimerWidth.Text = "-3840";
            // 
            // txtTimerY
            // 
            this.txtTimerY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerY.Location = new System.Drawing.Point(312, 41);
            this.txtTimerY.Name = "txtTimerY";
            this.txtTimerY.Size = new System.Drawing.Size(67, 31);
            this.txtTimerY.TabIndex = 45;
            this.txtTimerY.Text = "-3840";
            // 
            // txtTimerX
            // 
            this.txtTimerX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerX.Location = new System.Drawing.Point(147, 41);
            this.txtTimerX.Name = "txtTimerX";
            this.txtTimerX.Size = new System.Drawing.Size(67, 31);
            this.txtTimerX.TabIndex = 45;
            this.txtTimerX.Text = "-3840";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(226, 81);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 25);
            this.label13.TabIndex = 44;
            this.label13.Text = "Height:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(64, 81);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(73, 25);
            this.label14.TabIndex = 44;
            this.label14.Text = "Width:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(277, 47);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(33, 25);
            this.label15.TabIndex = 44;
            this.label15.Text = "Y:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(21, 44);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(120, 25);
            this.label16.TabIndex = 44;
            this.label16.Text = "Location X:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(472, -2);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(217, 25);
            this.label12.TabIndex = 43;
            this.label12.Text = "Round Timer Window";
            // 
            // txtAudioPlayer
            // 
            this.txtAudioPlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAudioPlayer.Location = new System.Drawing.Point(172, 154);
            this.txtAudioPlayer.Name = "txtAudioPlayer";
            this.txtAudioPlayer.Size = new System.Drawing.Size(706, 31);
            this.txtAudioPlayer.TabIndex = 45;
            this.txtAudioPlayer.Leave += new System.EventHandler(this.txtAudioPlayer_Leave);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Location = new System.Drawing.Point(35, -2);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(192, 25);
            this.label17.TabIndex = 46;
            this.label17.Text = "Slideshow Window";
            // 
            // btnRefreshScreens
            // 
            this.btnRefreshScreens.Location = new System.Drawing.Point(1209, 395);
            this.btnRefreshScreens.Name = "btnRefreshScreens";
            this.btnRefreshScreens.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshScreens.TabIndex = 47;
            this.btnRefreshScreens.Text = "Refresh";
            this.btnRefreshScreens.UseVisualStyleBackColor = true;
            this.btnRefreshScreens.Click += new System.EventHandler(this.btnRefreshScreens_Click);
            // 
            // btnSave
            // 
            this.btnSave.Image = global::DojoSidekick.Properties.Resources.Save;
            this.btnSave.Location = new System.Drawing.Point(905, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 74);
            this.btnSave.TabIndex = 48;
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1401, 729);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRefreshScreens);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.txtSlideshowURL);
            this.Controls.Add(this.btnNewSetupParam);
            this.Controls.Add(this.txtAudioPlayer);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.sfDataGrid1);
            this.Controls.Add(this.btnFullBackupMSSQL);
            this.Controls.Add(this.ddlExportLocation);
            this.Controls.Add(this.progBar);
            this.Controls.Add(this.cbxUploadToFTP);
            this.Controls.Add(this.rtbScreensResult);
            this.Controls.Add(this.lblScreens);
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
            this.Name = "frmSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setup";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSetup_FormClosed);
            this.Load += new System.EventHandler(this.frmSetup_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sfDataGrid1)).EndInit();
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
        private System.Windows.Forms.TextBox txtExportFilename;
        private System.Windows.Forms.Button btnExportToWeb;
        private System.Windows.Forms.Label lblExecutablePath;
        private System.Windows.Forms.Label lblBaseDirectory;
        private System.Windows.Forms.TextBox txtExportStudentFilename;
        private System.Windows.Forms.Button btnSyncDB;
        private System.Windows.Forms.TextBox txtLocalMaxDate;
        private System.Windows.Forms.TextBox txtRemoteMaxDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblConnectionString;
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
        private System.Windows.Forms.Button btnResetActive;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnEmailTest;
        private System.Windows.Forms.Button btnBuildMaxAttendance;
        private System.Windows.Forms.RichTextBox rtbScreensResult;
        private System.Windows.Forms.Label lblScreens;
        private System.Windows.Forms.Button btnFullBackupMSSQL;
        private System.Windows.Forms.ComboBox ddlExportLocation;
        private System.Windows.Forms.ProgressBar progBar;
        private System.Windows.Forms.CheckBox cbxUploadToFTP;
        private Syncfusion.WinForms.DataGrid.SfDataGrid sfDataGrid1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNewSetupParam;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtSlideshowY;
        private System.Windows.Forms.TextBox txtSlideshowX;
        private System.Windows.Forms.TextBox txtSlideshowURL;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox cbxSlideshowMaximize;
        private System.Windows.Forms.TextBox txtSlideshowHeight;
        private System.Windows.Forms.TextBox txtSlideshowWidth;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.CheckBox cbxTimerMaximized;
        private System.Windows.Forms.TextBox txtTimerHeight;
        private System.Windows.Forms.TextBox txtTimerWidth;
        private System.Windows.Forms.TextBox txtTimerY;
        private System.Windows.Forms.TextBox txtTimerX;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtAudioPlayer;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnRefreshScreens;
        private System.Windows.Forms.Button btnSave;
    }
}