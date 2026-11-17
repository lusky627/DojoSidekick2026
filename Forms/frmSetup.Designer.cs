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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnRefreshScreens = new System.Windows.Forms.Button();
            this.rtbScreensResult = new System.Windows.Forms.RichTextBox();
            this.lblScreens = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSlideshowURL = new System.Windows.Forms.TextBox();
            this.txtAudioPlayer = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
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
            this.label17 = new System.Windows.Forms.Label();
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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgSetupParameters = new System.Windows.Forms.DataGridView();
            this.setupParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.setupValueString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNewSetupParam = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btnFullBackupMSSQL = new System.Windows.Forms.Button();
            this.progBar = new System.Windows.Forms.ProgressBar();
            this.cbxUploadToFTP = new System.Windows.Forms.CheckBox();
            this.ddlExportLocation = new System.Windows.Forms.ComboBox();
            this.btnRestoreDB = new System.Windows.Forms.Button();
            this.btnListLocalBackups = new System.Windows.Forms.Button();
            this.lstLocalBackups = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnListFTPFiles = new System.Windows.Forms.Button();
            this.lstFTPFiles = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFullRestore = new System.Windows.Forms.Button();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.lblConnectionString = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRemoteMaxDate = new System.Windows.Forms.TextBox();
            this.txtLocalMaxDate = new System.Windows.Forms.TextBox();
            this.btnSyncDB = new System.Windows.Forms.Button();
            this.lblBaseDirectory = new System.Windows.Forms.Label();
            this.lblExecutablePath = new System.Windows.Forms.Label();
            this.txtExportStudentFilename = new System.Windows.Forms.TextBox();
            this.txtExportFilename = new System.Windows.Forms.TextBox();
            this.btnExportToWeb = new System.Windows.Forms.Button();
            this.btnExportAttendance = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBuildMaxAttendance = new System.Windows.Forms.Button();
            this.btnEmailTest = new System.Windows.Forms.Button();
            this.btnResetActive = new System.Windows.Forms.Button();
            this.btnRefreshAllRank = new System.Windows.Forms.Button();
            this.btnRankAnalysis = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSetupParameters)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1463, 37);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(109, 92);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(44, 37);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(15, 3);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1385, 780);
            this.tabControl1.TabIndex = 50;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Transparent;
            this.tabPage1.Controls.Add(this.btnRefreshScreens);
            this.tabPage1.Controls.Add(this.rtbScreensResult);
            this.tabPage1.Controls.Add(this.lblScreens);
            this.tabPage1.Controls.Add(this.btnSave);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txtSlideshowURL);
            this.tabPage1.Controls.Add(this.txtAudioPlayer);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.panel3);
            this.tabPage1.Controls.Add(this.label17);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 48);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Size = new System.Drawing.Size(1377, 728);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Window Setup";
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // btnRefreshScreens
            // 
            this.btnRefreshScreens.Location = new System.Drawing.Point(617, 547);
            this.btnRefreshScreens.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefreshScreens.Name = "btnRefreshScreens";
            this.btnRefreshScreens.Size = new System.Drawing.Size(182, 46);
            this.btnRefreshScreens.TabIndex = 58;
            this.btnRefreshScreens.Text = "Refresh";
            this.btnRefreshScreens.UseVisualStyleBackColor = true;
            // 
            // rtbScreensResult
            // 
            this.rtbScreensResult.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbScreensResult.Location = new System.Drawing.Point(502, 391);
            this.rtbScreensResult.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtbScreensResult.Name = "rtbScreensResult";
            this.rtbScreensResult.Size = new System.Drawing.Size(380, 150);
            this.rtbScreensResult.TabIndex = 57;
            this.rtbScreensResult.Text = "Screen: 0 - 0,0 - -3840,2160";
            // 
            // lblScreens
            // 
            this.lblScreens.AutoSize = true;
            this.lblScreens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScreens.ForeColor = System.Drawing.Color.Black;
            this.lblScreens.Location = new System.Drawing.Point(573, 358);
            this.lblScreens.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScreens.Name = "lblScreens";
            this.lblScreens.Size = new System.Drawing.Size(239, 31);
            this.lblScreens.TabIndex = 56;
            this.lblScreens.Text = "Available Screens:";
            // 
            // btnSave
            // 
            this.btnSave.Image = global::DojoSidekick.Properties.Resources.Save;
            this.btnSave.Location = new System.Drawing.Point(1265, 46);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(91, 75);
            this.btnSave.TabIndex = 55;
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(42, 210);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(175, 31);
            this.label7.TabIndex = 51;
            this.label7.Text = "Audio Player:";
            // 
            // txtSlideshowURL
            // 
            this.txtSlideshowURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowURL.Location = new System.Drawing.Point(236, 252);
            this.txtSlideshowURL.Margin = new System.Windows.Forms.Padding(4);
            this.txtSlideshowURL.Name = "txtSlideshowURL";
            this.txtSlideshowURL.Size = new System.Drawing.Size(1149, 37);
            this.txtSlideshowURL.TabIndex = 53;
            // 
            // txtAudioPlayer
            // 
            this.txtAudioPlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAudioPlayer.Location = new System.Drawing.Point(236, 206);
            this.txtAudioPlayer.Margin = new System.Windows.Forms.Padding(4);
            this.txtAudioPlayer.Name = "txtAudioPlayer";
            this.txtAudioPlayer.Size = new System.Drawing.Size(1149, 37);
            this.txtAudioPlayer.TabIndex = 54;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(10, 255);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(208, 31);
            this.label6.TabIndex = 52;
            this.label6.Text = "Slideshow URL:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(673, 7);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(273, 31);
            this.label12.TabIndex = 49;
            this.label12.Text = "Round Timer Window";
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
            this.panel3.Location = new System.Drawing.Point(659, 24);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(555, 150);
            this.panel3.TabIndex = 50;
            // 
            // cbxTimerMaximized
            // 
            this.cbxTimerMaximized.AutoSize = true;
            this.cbxTimerMaximized.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxTimerMaximized.Location = new System.Drawing.Point(347, 4);
            this.cbxTimerMaximized.Margin = new System.Windows.Forms.Padding(4);
            this.cbxTimerMaximized.Name = "cbxTimerMaximized";
            this.cbxTimerMaximized.Size = new System.Drawing.Size(164, 35);
            this.cbxTimerMaximized.TabIndex = 46;
            this.cbxTimerMaximized.Text = "Maximized";
            this.cbxTimerMaximized.UseVisualStyleBackColor = true;
            // 
            // txtTimerHeight
            // 
            this.txtTimerHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerHeight.Location = new System.Drawing.Point(416, 96);
            this.txtTimerHeight.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimerHeight.Name = "txtTimerHeight";
            this.txtTimerHeight.Size = new System.Drawing.Size(88, 37);
            this.txtTimerHeight.TabIndex = 45;
            this.txtTimerHeight.Text = "-3840";
            // 
            // txtTimerWidth
            // 
            this.txtTimerWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerWidth.Location = new System.Drawing.Point(196, 96);
            this.txtTimerWidth.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimerWidth.Name = "txtTimerWidth";
            this.txtTimerWidth.Size = new System.Drawing.Size(88, 37);
            this.txtTimerWidth.TabIndex = 45;
            this.txtTimerWidth.Text = "-3840";
            // 
            // txtTimerY
            // 
            this.txtTimerY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerY.Location = new System.Drawing.Point(416, 50);
            this.txtTimerY.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimerY.Name = "txtTimerY";
            this.txtTimerY.Size = new System.Drawing.Size(88, 37);
            this.txtTimerY.TabIndex = 45;
            this.txtTimerY.Text = "-3840";
            // 
            // txtTimerX
            // 
            this.txtTimerX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimerX.Location = new System.Drawing.Point(196, 50);
            this.txtTimerX.Margin = new System.Windows.Forms.Padding(4);
            this.txtTimerX.Name = "txtTimerX";
            this.txtTimerX.Size = new System.Drawing.Size(88, 37);
            this.txtTimerX.TabIndex = 45;
            this.txtTimerX.Text = "-3840";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(301, 100);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 31);
            this.label13.TabIndex = 44;
            this.label13.Text = "Height:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(85, 100);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(91, 31);
            this.label14.TabIndex = 44;
            this.label14.Text = "Width:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(370, 58);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(40, 31);
            this.label15.TabIndex = 44;
            this.label15.Text = "Y:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(28, 54);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(150, 31);
            this.label16.TabIndex = 44;
            this.label16.Text = "Location X:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Location = new System.Drawing.Point(92, 7);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(241, 31);
            this.label17.TabIndex = 48;
            this.label17.Text = "Slideshow Window";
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
            this.panel2.Location = new System.Drawing.Point(66, 24);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(555, 150);
            this.panel2.TabIndex = 47;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // cbxSlideshowMaximize
            // 
            this.cbxSlideshowMaximize.AutoSize = true;
            this.cbxSlideshowMaximize.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxSlideshowMaximize.Location = new System.Drawing.Point(347, 4);
            this.cbxSlideshowMaximize.Margin = new System.Windows.Forms.Padding(4);
            this.cbxSlideshowMaximize.Name = "cbxSlideshowMaximize";
            this.cbxSlideshowMaximize.Size = new System.Drawing.Size(164, 35);
            this.cbxSlideshowMaximize.TabIndex = 46;
            this.cbxSlideshowMaximize.Text = "Maximized";
            this.cbxSlideshowMaximize.UseVisualStyleBackColor = true;
            // 
            // txtSlideshowHeight
            // 
            this.txtSlideshowHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowHeight.Location = new System.Drawing.Point(421, 92);
            this.txtSlideshowHeight.Margin = new System.Windows.Forms.Padding(4);
            this.txtSlideshowHeight.Name = "txtSlideshowHeight";
            this.txtSlideshowHeight.Size = new System.Drawing.Size(88, 37);
            this.txtSlideshowHeight.TabIndex = 45;
            this.txtSlideshowHeight.Text = "-3840";
            // 
            // txtSlideshowWidth
            // 
            this.txtSlideshowWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowWidth.Location = new System.Drawing.Point(201, 92);
            this.txtSlideshowWidth.Margin = new System.Windows.Forms.Padding(4);
            this.txtSlideshowWidth.Name = "txtSlideshowWidth";
            this.txtSlideshowWidth.Size = new System.Drawing.Size(88, 37);
            this.txtSlideshowWidth.TabIndex = 45;
            this.txtSlideshowWidth.Text = "-3840";
            // 
            // txtSlideshowY
            // 
            this.txtSlideshowY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowY.Location = new System.Drawing.Point(421, 46);
            this.txtSlideshowY.Margin = new System.Windows.Forms.Padding(4);
            this.txtSlideshowY.Name = "txtSlideshowY";
            this.txtSlideshowY.Size = new System.Drawing.Size(88, 37);
            this.txtSlideshowY.TabIndex = 45;
            this.txtSlideshowY.Text = "-3840";
            // 
            // txtSlideshowX
            // 
            this.txtSlideshowX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowX.Location = new System.Drawing.Point(201, 46);
            this.txtSlideshowX.Margin = new System.Windows.Forms.Padding(4);
            this.txtSlideshowX.Name = "txtSlideshowX";
            this.txtSlideshowX.Size = new System.Drawing.Size(88, 37);
            this.txtSlideshowX.TabIndex = 45;
            this.txtSlideshowX.Text = "-3840";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(307, 96);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 31);
            this.label11.TabIndex = 44;
            this.label11.Text = "Height:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(91, 96);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(91, 31);
            this.label10.TabIndex = 44;
            this.label10.Text = "Width:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(375, 54);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 31);
            this.label9.TabIndex = 44;
            this.label9.Text = "Y:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(34, 50);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(150, 31);
            this.label8.TabIndex = 44;
            this.label8.Text = "Location X:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgSetupParameters);
            this.tabPage2.Controls.Add(this.btnNewSetupParam);
            this.tabPage2.Controls.Add(this.btnDelete);
            this.tabPage2.Controls.Add(this.label18);
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 48);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Size = new System.Drawing.Size(1377, 728);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Setup Parameters";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // dgSetupParameters
            // 
            this.dgSetupParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSetupParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.setupParameter,
            this.setupValueString});
            this.dgSetupParameters.Location = new System.Drawing.Point(20, 87);
            this.dgSetupParameters.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgSetupParameters.Name = "dgSetupParameters";
            this.dgSetupParameters.RowHeadersWidth = 51;
            this.dgSetupParameters.RowTemplate.Height = 28;
            this.dgSetupParameters.Size = new System.Drawing.Size(1389, 598);
            this.dgSetupParameters.TabIndex = 54;
            this.dgSetupParameters.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgSetupParameters_CellEndEdit);
            // 
            // setupParameter
            // 
            this.setupParameter.DataPropertyName = "setupParameter";
            this.setupParameter.HeaderText = "SetupParameter";
            this.setupParameter.MinimumWidth = 6;
            this.setupParameter.Name = "setupParameter";
            this.setupParameter.Width = 300;
            // 
            // setupValueString
            // 
            this.setupValueString.DataPropertyName = "setupValueString";
            this.setupValueString.HeaderText = "Value String";
            this.setupValueString.MinimumWidth = 6;
            this.setupValueString.Name = "setupValueString";
            this.setupValueString.Width = 1200;
            // 
            // btnNewSetupParam
            // 
            this.btnNewSetupParam.Location = new System.Drawing.Point(686, 726);
            this.btnNewSetupParam.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewSetupParam.Name = "btnNewSetupParam";
            this.btnNewSetupParam.Size = new System.Drawing.Size(100, 50);
            this.btnNewSetupParam.TabIndex = 52;
            this.btnNewSetupParam.Text = "New";
            this.btnNewSetupParam.UseVisualStyleBackColor = true;
            this.btnNewSetupParam.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(807, 726);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 50);
            this.btnDelete.TabIndex = 53;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.Location = new System.Drawing.Point(460, 16);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(511, 69);
            this.label18.TabIndex = 51;
            this.label18.Text = "Setup Parameters";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.richTextBox1);
            this.tabPage3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage3.Location = new System.Drawing.Point(4, 48);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage3.Size = new System.Drawing.Size(1377, 728);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Revisions";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 19);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(249, 45);
            this.label5.TabIndex = 21;
            this.label5.Text = "Revision Notes";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(20, 79);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1247, 430);
            this.richTextBox1.TabIndex = 20;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btnFullBackupMSSQL);
            this.tabPage4.Controls.Add(this.progBar);
            this.tabPage4.Controls.Add(this.cbxUploadToFTP);
            this.tabPage4.Controls.Add(this.ddlExportLocation);
            this.tabPage4.Controls.Add(this.btnRestoreDB);
            this.tabPage4.Controls.Add(this.btnListLocalBackups);
            this.tabPage4.Controls.Add(this.lstLocalBackups);
            this.tabPage4.Controls.Add(this.label4);
            this.tabPage4.Controls.Add(this.btnListFTPFiles);
            this.tabPage4.Controls.Add(this.lstFTPFiles);
            this.tabPage4.Controls.Add(this.label3);
            this.tabPage4.Controls.Add(this.btnFullRestore);
            this.tabPage4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage4.Location = new System.Drawing.Point(4, 48);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage4.Size = new System.Drawing.Size(1377, 728);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "FTP / Backup Files";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnFullBackupMSSQL
            // 
            this.btnFullBackupMSSQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullBackupMSSQL.Location = new System.Drawing.Point(1197, 547);
            this.btnFullBackupMSSQL.Margin = new System.Windows.Forms.Padding(4);
            this.btnFullBackupMSSQL.Name = "btnFullBackupMSSQL";
            this.btnFullBackupMSSQL.Size = new System.Drawing.Size(135, 82);
            this.btnFullBackupMSSQL.TabIndex = 42;
            this.btnFullBackupMSSQL.Text = "Create Backup";
            this.btnFullBackupMSSQL.UseVisualStyleBackColor = true;
            this.btnFullBackupMSSQL.Click += new System.EventHandler(this.btnFullBackupMSSQL_Click);
            // 
            // progBar
            // 
            this.progBar.Location = new System.Drawing.Point(732, 819);
            this.progBar.Margin = new System.Windows.Forms.Padding(4);
            this.progBar.Name = "progBar";
            this.progBar.Size = new System.Drawing.Size(277, 28);
            this.progBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progBar.TabIndex = 40;
            // 
            // cbxUploadToFTP
            // 
            this.cbxUploadToFTP.AutoSize = true;
            this.cbxUploadToFTP.Checked = true;
            this.cbxUploadToFTP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxUploadToFTP.ForeColor = System.Drawing.Color.Black;
            this.cbxUploadToFTP.Location = new System.Drawing.Point(783, 762);
            this.cbxUploadToFTP.Margin = new System.Windows.Forms.Padding(4);
            this.cbxUploadToFTP.Name = "cbxUploadToFTP";
            this.cbxUploadToFTP.Size = new System.Drawing.Size(192, 33);
            this.cbxUploadToFTP.TabIndex = 41;
            this.cbxUploadToFTP.Text = "Upload to FTP";
            this.cbxUploadToFTP.UseVisualStyleBackColor = true;
            // 
            // ddlExportLocation
            // 
            this.ddlExportLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlExportLocation.FormattingEnabled = true;
            this.ddlExportLocation.Items.AddRange(new object[] {
            "d:\\",
            "e:\\",
            "f:\\",
            "g:\\",
            "c:\\temp\\",
            "c:\\temp\\SQLBackups\\",
            "c:\\isshinryu\\SQLBackups\\",
            "c:\\users\\thele\\OneDrive\\Documents\\DatabaseBackups"});
            this.ddlExportLocation.Location = new System.Drawing.Point(272, 567);
            this.ddlExportLocation.Margin = new System.Windows.Forms.Padding(4);
            this.ddlExportLocation.Name = "ddlExportLocation";
            this.ddlExportLocation.Size = new System.Drawing.Size(902, 39);
            this.ddlExportLocation.TabIndex = 37;
            this.ddlExportLocation.Text = "c:\\users\\thele\\OneDrive\\Documents\\DatabaseBackups";
            // 
            // btnRestoreDB
            // 
            this.btnRestoreDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestoreDB.Location = new System.Drawing.Point(971, 450);
            this.btnRestoreDB.Margin = new System.Windows.Forms.Padding(4);
            this.btnRestoreDB.Name = "btnRestoreDB";
            this.btnRestoreDB.Size = new System.Drawing.Size(141, 50);
            this.btnRestoreDB.TabIndex = 24;
            this.btnRestoreDB.Text = "Restore DB";
            this.btnRestoreDB.UseVisualStyleBackColor = true;
            // 
            // btnListLocalBackups
            // 
            this.btnListLocalBackups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListLocalBackups.Location = new System.Drawing.Point(731, 447);
            this.btnListLocalBackups.Margin = new System.Windows.Forms.Padding(4);
            this.btnListLocalBackups.Name = "btnListLocalBackups";
            this.btnListLocalBackups.Size = new System.Drawing.Size(141, 50);
            this.btnListLocalBackups.TabIndex = 25;
            this.btnListLocalBackups.Text = "Refresh Local List";
            this.btnListLocalBackups.UseVisualStyleBackColor = true;
            this.btnListLocalBackups.Click += new System.EventHandler(this.btnListLocalBackups_Click);
            // 
            // lstLocalBackups
            // 
            this.lstLocalBackups.FormattingEnabled = true;
            this.lstLocalBackups.ItemHeight = 29;
            this.lstLocalBackups.Location = new System.Drawing.Point(731, 60);
            this.lstLocalBackups.Margin = new System.Windows.Forms.Padding(4);
            this.lstLocalBackups.Name = "lstLocalBackups";
            this.lstLocalBackups.Size = new System.Drawing.Size(380, 323);
            this.lstLocalBackups.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(809, 24);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(215, 33);
            this.label4.TabIndex = 22;
            this.label4.Text = "Local Backup Files";
            // 
            // btnListFTPFiles
            // 
            this.btnListFTPFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListFTPFiles.Location = new System.Drawing.Point(284, 448);
            this.btnListFTPFiles.Margin = new System.Windows.Forms.Padding(4);
            this.btnListFTPFiles.Name = "btnListFTPFiles";
            this.btnListFTPFiles.Size = new System.Drawing.Size(141, 50);
            this.btnListFTPFiles.TabIndex = 21;
            this.btnListFTPFiles.Text = "List FTP Files";
            this.btnListFTPFiles.UseVisualStyleBackColor = true;
            this.btnListFTPFiles.Click += new System.EventHandler(this.btnListFTPFiles_Click);
            // 
            // lstFTPFiles
            // 
            this.lstFTPFiles.FormattingEnabled = true;
            this.lstFTPFiles.ItemHeight = 29;
            this.lstFTPFiles.Location = new System.Drawing.Point(284, 60);
            this.lstFTPFiles.Margin = new System.Windows.Forms.Padding(4);
            this.lstFTPFiles.Name = "lstFTPFiles";
            this.lstFTPFiles.Size = new System.Drawing.Size(383, 323);
            this.lstFTPFiles.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(420, 25);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 33);
            this.label3.TabIndex = 19;
            this.label3.Text = "FTP Files";
            // 
            // btnFullRestore
            // 
            this.btnFullRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullRestore.Location = new System.Drawing.Point(530, 447);
            this.btnFullRestore.Margin = new System.Windows.Forms.Padding(4);
            this.btnFullRestore.Name = "btnFullRestore";
            this.btnFullRestore.Size = new System.Drawing.Size(135, 50);
            this.btnFullRestore.TabIndex = 18;
            this.btnFullRestore.Text = "Download";
            this.btnFullRestore.UseVisualStyleBackColor = true;
            this.btnFullRestore.Click += new System.EventHandler(this.btnFullRestore_Click_1);
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.lblConnectionString);
            this.tabPage5.Controls.Add(this.label2);
            this.tabPage5.Controls.Add(this.label1);
            this.tabPage5.Controls.Add(this.txtRemoteMaxDate);
            this.tabPage5.Controls.Add(this.txtLocalMaxDate);
            this.tabPage5.Controls.Add(this.btnSyncDB);
            this.tabPage5.Controls.Add(this.lblBaseDirectory);
            this.tabPage5.Controls.Add(this.lblExecutablePath);
            this.tabPage5.Controls.Add(this.txtExportStudentFilename);
            this.tabPage5.Controls.Add(this.txtExportFilename);
            this.tabPage5.Controls.Add(this.btnExportToWeb);
            this.tabPage5.Controls.Add(this.btnExportAttendance);
            this.tabPage5.Controls.Add(this.panel1);
            this.tabPage5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage5.Location = new System.Drawing.Point(4, 48);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage5.Size = new System.Drawing.Size(1377, 728);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Utilities";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // lblConnectionString
            // 
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Location = new System.Drawing.Point(41, 630);
            this.lblConnectionString.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(114, 29);
            this.lblConnectionString.TabIndex = 38;
            this.lblConnectionString.Text = "EXE path";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(387, 357);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 29);
            this.label2.TabIndex = 37;
            this.label2.Text = "Server Max Date";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(188, 355);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 29);
            this.label1.TabIndex = 36;
            this.label1.Text = "Local Max Date";
            this.label1.Visible = false;
            // 
            // txtRemoteMaxDate
            // 
            this.txtRemoteMaxDate.Location = new System.Drawing.Point(359, 380);
            this.txtRemoteMaxDate.Margin = new System.Windows.Forms.Padding(4);
            this.txtRemoteMaxDate.Name = "txtRemoteMaxDate";
            this.txtRemoteMaxDate.Size = new System.Drawing.Size(180, 34);
            this.txtRemoteMaxDate.TabIndex = 35;
            this.txtRemoteMaxDate.Visible = false;
            // 
            // txtLocalMaxDate
            // 
            this.txtLocalMaxDate.Location = new System.Drawing.Point(156, 378);
            this.txtLocalMaxDate.Margin = new System.Windows.Forms.Padding(4);
            this.txtLocalMaxDate.Name = "txtLocalMaxDate";
            this.txtLocalMaxDate.Size = new System.Drawing.Size(180, 34);
            this.txtLocalMaxDate.TabIndex = 34;
            this.txtLocalMaxDate.Visible = false;
            // 
            // btnSyncDB
            // 
            this.btnSyncDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSyncDB.Location = new System.Drawing.Point(548, 330);
            this.btnSyncDB.Margin = new System.Windows.Forms.Padding(4);
            this.btnSyncDB.Name = "btnSyncDB";
            this.btnSyncDB.Size = new System.Drawing.Size(135, 75);
            this.btnSyncDB.TabIndex = 33;
            this.btnSyncDB.Text = "Sync Database With Web";
            this.btnSyncDB.UseVisualStyleBackColor = true;
            this.btnSyncDB.Visible = false;
            // 
            // lblBaseDirectory
            // 
            this.lblBaseDirectory.AutoSize = true;
            this.lblBaseDirectory.Location = new System.Drawing.Point(41, 676);
            this.lblBaseDirectory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaseDirectory.Name = "lblBaseDirectory";
            this.lblBaseDirectory.Size = new System.Drawing.Size(114, 29);
            this.lblBaseDirectory.TabIndex = 31;
            this.lblBaseDirectory.Text = "EXE path";
            // 
            // lblExecutablePath
            // 
            this.lblExecutablePath.AutoSize = true;
            this.lblExecutablePath.Location = new System.Drawing.Point(41, 653);
            this.lblExecutablePath.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExecutablePath.Name = "lblExecutablePath";
            this.lblExecutablePath.Size = new System.Drawing.Size(114, 29);
            this.lblExecutablePath.TabIndex = 32;
            this.lblExecutablePath.Text = "EXE path";
            // 
            // txtExportStudentFilename
            // 
            this.txtExportStudentFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportStudentFilename.Location = new System.Drawing.Point(1008, 369);
            this.txtExportStudentFilename.Margin = new System.Windows.Forms.Padding(4);
            this.txtExportStudentFilename.Name = "txtExportStudentFilename";
            this.txtExportStudentFilename.Size = new System.Drawing.Size(363, 37);
            this.txtExportStudentFilename.TabIndex = 29;
            this.txtExportStudentFilename.Text = "tblStudents.csv";
            this.txtExportStudentFilename.Visible = false;
            // 
            // txtExportFilename
            // 
            this.txtExportFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportFilename.Location = new System.Drawing.Point(852, 362);
            this.txtExportFilename.Margin = new System.Windows.Forms.Padding(4);
            this.txtExportFilename.Name = "txtExportFilename";
            this.txtExportFilename.Size = new System.Drawing.Size(363, 37);
            this.txtExportFilename.TabIndex = 30;
            this.txtExportFilename.Text = "tblEvents.csv";
            this.txtExportFilename.Visible = false;
            // 
            // btnExportToWeb
            // 
            this.btnExportToWeb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportToWeb.Location = new System.Drawing.Point(707, 362);
            this.btnExportToWeb.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportToWeb.Name = "btnExportToWeb";
            this.btnExportToWeb.Size = new System.Drawing.Size(135, 42);
            this.btnExportToWeb.TabIndex = 27;
            this.btnExportToWeb.Text = "Export Attendance to Web";
            this.btnExportToWeb.UseVisualStyleBackColor = true;
            this.btnExportToWeb.Visible = false;
            // 
            // btnExportAttendance
            // 
            this.btnExportAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportAttendance.Location = new System.Drawing.Point(850, 362);
            this.btnExportAttendance.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportAttendance.Name = "btnExportAttendance";
            this.btnExportAttendance.Size = new System.Drawing.Size(135, 42);
            this.btnExportAttendance.TabIndex = 28;
            this.btnExportAttendance.Text = "Export Attendance Local";
            this.btnExportAttendance.UseVisualStyleBackColor = true;
            this.btnExportAttendance.Visible = false;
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
            this.panel1.Location = new System.Drawing.Point(171, 93);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(928, 126);
            this.panel1.TabIndex = 26;
            // 
            // btnBuildMaxAttendance
            // 
            this.btnBuildMaxAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuildMaxAttendance.Location = new System.Drawing.Point(281, 14);
            this.btnBuildMaxAttendance.Margin = new System.Windows.Forms.Padding(4);
            this.btnBuildMaxAttendance.Name = "btnBuildMaxAttendance";
            this.btnBuildMaxAttendance.Size = new System.Drawing.Size(185, 75);
            this.btnBuildMaxAttendance.TabIndex = 27;
            this.btnBuildMaxAttendance.Text = "Build Max Attendance";
            this.btnBuildMaxAttendance.UseVisualStyleBackColor = true;
            // 
            // btnEmailTest
            // 
            this.btnEmailTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmailTest.Location = new System.Drawing.Point(156, 14);
            this.btnEmailTest.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmailTest.Name = "btnEmailTest";
            this.btnEmailTest.Size = new System.Drawing.Size(117, 75);
            this.btnEmailTest.TabIndex = 24;
            this.btnEmailTest.Text = "Email Test";
            this.btnEmailTest.UseVisualStyleBackColor = true;
            // 
            // btnResetActive
            // 
            this.btnResetActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetActive.Location = new System.Drawing.Point(475, 16);
            this.btnResetActive.Margin = new System.Windows.Forms.Padding(4);
            this.btnResetActive.Name = "btnResetActive";
            this.btnResetActive.Size = new System.Drawing.Size(232, 73);
            this.btnResetActive.TabIndex = 23;
            this.btnResetActive.Text = "Update Student Status";
            this.btnResetActive.UseVisualStyleBackColor = true;
            // 
            // btnRefreshAllRank
            // 
            this.btnRefreshAllRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshAllRank.Location = new System.Drawing.Point(715, 16);
            this.btnRefreshAllRank.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefreshAllRank.Name = "btnRefreshAllRank";
            this.btnRefreshAllRank.Size = new System.Drawing.Size(185, 73);
            this.btnRefreshAllRank.TabIndex = 23;
            this.btnRefreshAllRank.Text = "Refresh ALL Rank";
            this.btnRefreshAllRank.UseVisualStyleBackColor = true;
            this.btnRefreshAllRank.Click += new System.EventHandler(this.btnRefreshAllRank_Click);
            // 
            // btnRankAnalysis
            // 
            this.btnRankAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRankAnalysis.Location = new System.Drawing.Point(9, 14);
            this.btnRankAnalysis.Margin = new System.Windows.Forms.Padding(4);
            this.btnRankAnalysis.Name = "btnRankAnalysis";
            this.btnRankAnalysis.Size = new System.Drawing.Size(139, 75);
            this.btnRankAnalysis.TabIndex = 21;
            this.btnRankAnalysis.Text = "Rank Analysis";
            this.btnRankAnalysis.UseVisualStyleBackColor = true;
            // 
            // frmSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1683, 850);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnExit);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setup";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSetup_FormClosed);
            this.Load += new System.EventHandler(this.frmSetup_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSetupParameters)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.CheckBox cbxTimerMaximized;
        private System.Windows.Forms.TextBox txtTimerHeight;
        private System.Windows.Forms.TextBox txtTimerWidth;
        private System.Windows.Forms.TextBox txtTimerY;
        private System.Windows.Forms.TextBox txtTimerX;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox cbxSlideshowMaximize;
        private System.Windows.Forms.TextBox txtSlideshowHeight;
        private System.Windows.Forms.TextBox txtSlideshowWidth;
        private System.Windows.Forms.TextBox txtSlideshowY;
        private System.Windows.Forms.TextBox txtSlideshowX;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button btnRestoreDB;
        private System.Windows.Forms.Button btnListLocalBackups;
        private System.Windows.Forms.ListBox lstLocalBackups;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnListFTPFiles;
        private System.Windows.Forms.ListBox lstFTPFiles;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnFullRestore;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSlideshowURL;
        private System.Windows.Forms.TextBox txtAudioPlayer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnFullBackupMSSQL;
        private System.Windows.Forms.ProgressBar progBar;
        private System.Windows.Forms.CheckBox cbxUploadToFTP;
        private System.Windows.Forms.ComboBox ddlExportLocation;
        private System.Windows.Forms.Button btnRefreshScreens;
        private System.Windows.Forms.RichTextBox rtbScreensResult;
        private System.Windows.Forms.Label lblScreens;
        private System.Windows.Forms.Button btnNewSetupParam;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBuildMaxAttendance;
        private System.Windows.Forms.Button btnEmailTest;
        private System.Windows.Forms.Button btnResetActive;
        private System.Windows.Forms.Button btnRefreshAllRank;
        private System.Windows.Forms.Button btnRankAnalysis;
        private System.Windows.Forms.Label lblConnectionString;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRemoteMaxDate;
        private System.Windows.Forms.TextBox txtLocalMaxDate;
        private System.Windows.Forms.Button btnSyncDB;
        private System.Windows.Forms.Label lblBaseDirectory;
        private System.Windows.Forms.Label lblExecutablePath;
        private System.Windows.Forms.TextBox txtExportStudentFilename;
        private System.Windows.Forms.TextBox txtExportFilename;
        private System.Windows.Forms.Button btnExportToWeb;
        private System.Windows.Forms.Button btnExportAttendance;
        private System.Windows.Forms.DataGridView dgSetupParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn setupParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn setupValueString;
    }
}