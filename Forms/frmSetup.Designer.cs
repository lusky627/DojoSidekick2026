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
            Syncfusion.WinForms.DataGrid.GridTextColumn gridTextColumn1 = new Syncfusion.WinForms.DataGrid.GridTextColumn();
            Syncfusion.WinForms.DataGrid.GridTextColumn gridTextColumn2 = new Syncfusion.WinForms.DataGrid.GridTextColumn();
            Syncfusion.WinForms.DataGrid.GridTextColumn gridTextColumn3 = new Syncfusion.WinForms.DataGrid.GridTextColumn();
            Syncfusion.WinForms.DataGrid.GridTextColumn gridTextColumn4 = new Syncfusion.WinForms.DataGrid.GridTextColumn();
            Syncfusion.WinForms.DataGrid.GridTextColumn gridTextColumn5 = new Syncfusion.WinForms.DataGrid.GridTextColumn();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSetup));
            this.btnExit = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Setup = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.sfDgSetupParameters = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            this.btnNewSetupParam = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.WindowSetup = new System.Windows.Forms.TabPage();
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
            this.Revisions = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.FTP = new System.Windows.Forms.TabPage();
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
            this.setupParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.setupValueString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.label19 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.Setup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sfDgSetupParameters)).BeginInit();
            this.WindowSetup.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.Revisions.SuspendLayout();
            this.FTP.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1277, 24);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(99, 80);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl1.Controls.Add(this.Revisions);
            this.tabControl1.Controls.Add(this.Setup);
            this.tabControl1.Controls.Add(this.WindowSetup);
            this.tabControl1.Controls.Add(this.FTP);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(26, 24);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(15, 3);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1230, 656);
            this.tabControl1.TabIndex = 50;
            // 
            // Setup
            // 
            this.Setup.Controls.Add(this.btnRefresh);
            this.Setup.Controls.Add(this.button1);
            this.Setup.Controls.Add(this.sfDgSetupParameters);
            this.Setup.Controls.Add(this.btnNewSetupParam);
            this.Setup.Controls.Add(this.btnDelete);
            this.Setup.Controls.Add(this.label18);
            this.Setup.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Setup.Location = new System.Drawing.Point(4, 41);
            this.Setup.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Setup.Name = "Setup";
            this.Setup.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Setup.Size = new System.Drawing.Size(1222, 611);
            this.Setup.TabIndex = 1;
            this.Setup.Text = "Setup Parameters";
            this.Setup.UseVisualStyleBackColor = true;
            this.Setup.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // button1
            // 
            this.button1.Image = global::DojoSidekick.Properties.Resources.Save;
            this.button1.Location = new System.Drawing.Point(189, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(68, 61);
            this.button1.TabIndex = 58;
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            // 
            // sfDgSetupParameters
            // 
            this.sfDgSetupParameters.AccessibleName = "Table";
            this.sfDgSetupParameters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            gridTextColumn1.HeaderText = "ID";
            gridTextColumn1.MappingName = "setupUID";
            gridTextColumn1.Visible = false;
            gridTextColumn1.Width = 100D;
            gridTextColumn2.HeaderText = "Param Name";
            gridTextColumn2.MappingName = "setupParameter";
            gridTextColumn2.Width = 250D;
            gridTextColumn3.HeaderStyle.FilterIconColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            gridTextColumn3.HeaderText = "Int";
            gridTextColumn3.MappingName = "setupValueInt";
            gridTextColumn3.Width = 100D;
            gridTextColumn4.HeaderStyle.FilterIconColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            gridTextColumn4.HeaderText = "Double";
            gridTextColumn4.MappingName = "setupValueDouble";
            gridTextColumn4.Width = 125D;
            gridTextColumn5.AllowEditing = false;
            gridTextColumn5.AllowMultiline = true;
            gridTextColumn5.AllowResizing = true;
            gridTextColumn5.HeaderText = "String Value";
            gridTextColumn5.MappingName = "setupValueString";
            gridTextColumn5.Width = 700D;
            this.sfDgSetupParameters.Columns.Add(gridTextColumn1);
            this.sfDgSetupParameters.Columns.Add(gridTextColumn2);
            this.sfDgSetupParameters.Columns.Add(gridTextColumn3);
            this.sfDgSetupParameters.Columns.Add(gridTextColumn4);
            this.sfDgSetupParameters.Columns.Add(gridTextColumn5);
            this.sfDgSetupParameters.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sfDgSetupParameters.HeaderRowHeight = 40;
            this.sfDgSetupParameters.Location = new System.Drawing.Point(4, 110);
            this.sfDgSetupParameters.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.sfDgSetupParameters.Name = "sfDgSetupParameters";
            this.sfDgSetupParameters.PreviewRowHeight = 35;
            this.sfDgSetupParameters.RowHeight = 36;
            this.sfDgSetupParameters.Size = new System.Drawing.Size(1201, 497);
            this.sfDgSetupParameters.Style.CellStyle.Font.Facename = "Microsoft Sans Serif";
            this.sfDgSetupParameters.Style.CellStyle.Font.Size = 15F;
            this.sfDgSetupParameters.Style.HeaderStyle.Font.Bold = true;
            this.sfDgSetupParameters.Style.HeaderStyle.Font.Size = 22F;
            this.sfDgSetupParameters.Style.RowHeaderStyle.Font.Size = 24F;
            this.sfDgSetupParameters.TabIndex = 54;
            this.sfDgSetupParameters.Text = "sfDataGrid1";
            this.sfDgSetupParameters.SelectionChanged += new Syncfusion.WinForms.DataGrid.Events.SelectionChangedEventHandler(this.sfDgSetupParameters_SelectionChanged);
            this.sfDgSetupParameters.CurrentCellEndEdit += new Syncfusion.WinForms.DataGrid.Events.CurrentCellEndEditEventHandler(this.sfDgSetupParameters_CurrentCellEndEdit);
            // 
            // btnNewSetupParam
            // 
            this.btnNewSetupParam.Location = new System.Drawing.Point(27, 8);
            this.btnNewSetupParam.Name = "btnNewSetupParam";
            this.btnNewSetupParam.Size = new System.Drawing.Size(75, 41);
            this.btnNewSetupParam.TabIndex = 52;
            this.btnNewSetupParam.Text = "New";
            this.btnNewSetupParam.UseVisualStyleBackColor = true;
            this.btnNewSetupParam.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(108, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 41);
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
            this.label18.Location = new System.Drawing.Point(345, 13);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(412, 55);
            this.label18.TabIndex = 51;
            this.label18.Text = "Setup Parameters";
            // 
            // WindowSetup
            // 
            this.WindowSetup.BackColor = System.Drawing.Color.Transparent;
            this.WindowSetup.Controls.Add(this.label19);
            this.WindowSetup.Controls.Add(this.btnRefreshScreens);
            this.WindowSetup.Controls.Add(this.rtbScreensResult);
            this.WindowSetup.Controls.Add(this.lblScreens);
            this.WindowSetup.Controls.Add(this.btnSave);
            this.WindowSetup.Controls.Add(this.label7);
            this.WindowSetup.Controls.Add(this.txtSlideshowURL);
            this.WindowSetup.Controls.Add(this.txtAudioPlayer);
            this.WindowSetup.Controls.Add(this.label6);
            this.WindowSetup.Controls.Add(this.label12);
            this.WindowSetup.Controls.Add(this.panel3);
            this.WindowSetup.Controls.Add(this.label17);
            this.WindowSetup.Controls.Add(this.panel2);
            this.WindowSetup.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WindowSetup.Location = new System.Drawing.Point(4, 41);
            this.WindowSetup.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WindowSetup.Name = "WindowSetup";
            this.WindowSetup.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WindowSetup.Size = new System.Drawing.Size(1222, 611);
            this.WindowSetup.TabIndex = 0;
            this.WindowSetup.Text = "Window Setup";
            this.WindowSetup.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // btnRefreshScreens
            // 
            this.btnRefreshScreens.Location = new System.Drawing.Point(474, 446);
            this.btnRefreshScreens.Name = "btnRefreshScreens";
            this.btnRefreshScreens.Size = new System.Drawing.Size(136, 37);
            this.btnRefreshScreens.TabIndex = 58;
            this.btnRefreshScreens.Text = "Refresh";
            this.btnRefreshScreens.UseVisualStyleBackColor = true;
            // 
            // rtbScreensResult
            // 
            this.rtbScreensResult.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbScreensResult.Location = new System.Drawing.Point(303, 318);
            this.rtbScreensResult.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rtbScreensResult.Name = "rtbScreensResult";
            this.rtbScreensResult.Size = new System.Drawing.Size(499, 123);
            this.rtbScreensResult.TabIndex = 57;
            this.rtbScreensResult.Text = "Screen: 0 - 0,0 - -3840,2160";
            // 
            // lblScreens
            // 
            this.lblScreens.AutoSize = true;
            this.lblScreens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScreens.ForeColor = System.Drawing.Color.Black;
            this.lblScreens.Location = new System.Drawing.Point(430, 291);
            this.lblScreens.Name = "lblScreens";
            this.lblScreens.Size = new System.Drawing.Size(191, 25);
            this.lblScreens.TabIndex = 56;
            this.lblScreens.Text = "Available Screens:";
            // 
            // btnSave
            // 
            this.btnSave.Image = global::DojoSidekick.Properties.Resources.Save;
            this.btnSave.Location = new System.Drawing.Point(949, 37);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(68, 61);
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
            this.label7.Location = new System.Drawing.Point(32, 171);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 25);
            this.label7.TabIndex = 51;
            this.label7.Text = "Audio Player:";
            // 
            // txtSlideshowURL
            // 
            this.txtSlideshowURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowURL.Location = new System.Drawing.Point(177, 205);
            this.txtSlideshowURL.Name = "txtSlideshowURL";
            this.txtSlideshowURL.Size = new System.Drawing.Size(863, 31);
            this.txtSlideshowURL.TabIndex = 53;
            // 
            // txtAudioPlayer
            // 
            this.txtAudioPlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAudioPlayer.Location = new System.Drawing.Point(177, 167);
            this.txtAudioPlayer.Name = "txtAudioPlayer";
            this.txtAudioPlayer.Size = new System.Drawing.Size(863, 31);
            this.txtAudioPlayer.TabIndex = 54;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(8, 207);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(164, 25);
            this.label6.TabIndex = 52;
            this.label6.Text = "Slideshow URL:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(505, 6);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(217, 25);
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
            this.panel3.Location = new System.Drawing.Point(494, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(417, 123);
            this.panel3.TabIndex = 50;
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
            this.label15.Location = new System.Drawing.Point(278, 47);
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
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Location = new System.Drawing.Point(69, 6);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(192, 25);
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
            this.panel2.Location = new System.Drawing.Point(50, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(417, 123);
            this.panel2.TabIndex = 47;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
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
            this.txtSlideshowY.Location = new System.Drawing.Point(316, 37);
            this.txtSlideshowY.Name = "txtSlideshowY";
            this.txtSlideshowY.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowY.TabIndex = 45;
            this.txtSlideshowY.Text = "-3840";
            // 
            // txtSlideshowX
            // 
            this.txtSlideshowX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSlideshowX.Location = new System.Drawing.Point(151, 37);
            this.txtSlideshowX.Name = "txtSlideshowX";
            this.txtSlideshowX.Size = new System.Drawing.Size(67, 31);
            this.txtSlideshowX.TabIndex = 45;
            this.txtSlideshowX.Text = "-3840";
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
            this.label8.Location = new System.Drawing.Point(26, 41);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 25);
            this.label8.TabIndex = 44;
            this.label8.Text = "Location X:";
            // 
            // Revisions
            // 
            this.Revisions.Controls.Add(this.label5);
            this.Revisions.Controls.Add(this.richTextBox1);
            this.Revisions.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Revisions.Location = new System.Drawing.Point(4, 41);
            this.Revisions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Revisions.Name = "Revisions";
            this.Revisions.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Revisions.Size = new System.Drawing.Size(1222, 611);
            this.Revisions.TabIndex = 2;
            this.Revisions.Text = "Revisions";
            this.Revisions.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(197, 36);
            this.label5.TabIndex = 21;
            this.label5.Text = "Revision Notes";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(15, 64);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(936, 350);
            this.richTextBox1.TabIndex = 20;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // FTP
            // 
            this.FTP.Controls.Add(this.btnFullBackupMSSQL);
            this.FTP.Controls.Add(this.progBar);
            this.FTP.Controls.Add(this.cbxUploadToFTP);
            this.FTP.Controls.Add(this.ddlExportLocation);
            this.FTP.Controls.Add(this.btnRestoreDB);
            this.FTP.Controls.Add(this.btnListLocalBackups);
            this.FTP.Controls.Add(this.lstLocalBackups);
            this.FTP.Controls.Add(this.label4);
            this.FTP.Controls.Add(this.btnListFTPFiles);
            this.FTP.Controls.Add(this.lstFTPFiles);
            this.FTP.Controls.Add(this.label3);
            this.FTP.Controls.Add(this.btnFullRestore);
            this.FTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FTP.Location = new System.Drawing.Point(4, 41);
            this.FTP.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.FTP.Name = "FTP";
            this.FTP.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.FTP.Size = new System.Drawing.Size(1222, 611);
            this.FTP.TabIndex = 3;
            this.FTP.Text = "FTP / Backup Files";
            this.FTP.UseVisualStyleBackColor = true;
            // 
            // btnFullBackupMSSQL
            // 
            this.btnFullBackupMSSQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullBackupMSSQL.Location = new System.Drawing.Point(898, 444);
            this.btnFullBackupMSSQL.Name = "btnFullBackupMSSQL";
            this.btnFullBackupMSSQL.Size = new System.Drawing.Size(101, 67);
            this.btnFullBackupMSSQL.TabIndex = 42;
            this.btnFullBackupMSSQL.Text = "Create Backup";
            this.btnFullBackupMSSQL.UseVisualStyleBackColor = true;
            this.btnFullBackupMSSQL.Click += new System.EventHandler(this.btnFullBackupMSSQL_Click);
            // 
            // progBar
            // 
            this.progBar.Location = new System.Drawing.Point(549, 665);
            this.progBar.Name = "progBar";
            this.progBar.Size = new System.Drawing.Size(208, 23);
            this.progBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progBar.TabIndex = 40;
            // 
            // cbxUploadToFTP
            // 
            this.cbxUploadToFTP.AutoSize = true;
            this.cbxUploadToFTP.Checked = true;
            this.cbxUploadToFTP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxUploadToFTP.ForeColor = System.Drawing.Color.Black;
            this.cbxUploadToFTP.Location = new System.Drawing.Point(587, 619);
            this.cbxUploadToFTP.Name = "cbxUploadToFTP";
            this.cbxUploadToFTP.Size = new System.Drawing.Size(150, 28);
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
            this.ddlExportLocation.Location = new System.Drawing.Point(204, 461);
            this.ddlExportLocation.Name = "ddlExportLocation";
            this.ddlExportLocation.Size = new System.Drawing.Size(678, 33);
            this.ddlExportLocation.TabIndex = 37;
            this.ddlExportLocation.Text = "c:\\users\\thele\\OneDrive\\Documents\\DatabaseBackups";
            // 
            // btnRestoreDB
            // 
            this.btnRestoreDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestoreDB.Location = new System.Drawing.Point(728, 366);
            this.btnRestoreDB.Name = "btnRestoreDB";
            this.btnRestoreDB.Size = new System.Drawing.Size(106, 41);
            this.btnRestoreDB.TabIndex = 24;
            this.btnRestoreDB.Text = "Restore DB";
            this.btnRestoreDB.UseVisualStyleBackColor = true;
            // 
            // btnListLocalBackups
            // 
            this.btnListLocalBackups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListLocalBackups.Location = new System.Drawing.Point(548, 363);
            this.btnListLocalBackups.Name = "btnListLocalBackups";
            this.btnListLocalBackups.Size = new System.Drawing.Size(106, 41);
            this.btnListLocalBackups.TabIndex = 25;
            this.btnListLocalBackups.Text = "Refresh Local List";
            this.btnListLocalBackups.UseVisualStyleBackColor = true;
            this.btnListLocalBackups.Click += new System.EventHandler(this.btnListLocalBackups_Click);
            // 
            // lstLocalBackups
            // 
            this.lstLocalBackups.FormattingEnabled = true;
            this.lstLocalBackups.ItemHeight = 22;
            this.lstLocalBackups.Location = new System.Drawing.Point(548, 49);
            this.lstLocalBackups.Name = "lstLocalBackups";
            this.lstLocalBackups.Size = new System.Drawing.Size(1089, 290);
            this.lstLocalBackups.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(607, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 26);
            this.label4.TabIndex = 22;
            this.label4.Text = "Local Backup Files";
            // 
            // btnListFTPFiles
            // 
            this.btnListFTPFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListFTPFiles.Location = new System.Drawing.Point(213, 364);
            this.btnListFTPFiles.Name = "btnListFTPFiles";
            this.btnListFTPFiles.Size = new System.Drawing.Size(106, 41);
            this.btnListFTPFiles.TabIndex = 21;
            this.btnListFTPFiles.Text = "List FTP Files";
            this.btnListFTPFiles.UseVisualStyleBackColor = true;
            this.btnListFTPFiles.Click += new System.EventHandler(this.btnListFTPFiles_Click);
            // 
            // lstFTPFiles
            // 
            this.lstFTPFiles.FormattingEnabled = true;
            this.lstFTPFiles.ItemHeight = 22;
            this.lstFTPFiles.Location = new System.Drawing.Point(213, 49);
            this.lstFTPFiles.Name = "lstFTPFiles";
            this.lstFTPFiles.Size = new System.Drawing.Size(1098, 290);
            this.lstFTPFiles.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(315, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 26);
            this.label3.TabIndex = 19;
            this.label3.Text = "FTP Files";
            // 
            // btnFullRestore
            // 
            this.btnFullRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFullRestore.Location = new System.Drawing.Point(398, 363);
            this.btnFullRestore.Name = "btnFullRestore";
            this.btnFullRestore.Size = new System.Drawing.Size(101, 41);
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
            this.tabPage5.Location = new System.Drawing.Point(4, 41);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage5.Size = new System.Drawing.Size(1222, 611);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Utilities";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // lblConnectionString
            // 
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Location = new System.Drawing.Point(31, 512);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(91, 24);
            this.lblConnectionString.TabIndex = 38;
            this.lblConnectionString.Text = "EXE path";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(290, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 24);
            this.label2.TabIndex = 37;
            this.label2.Text = "Server Max Date";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(141, 288);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 24);
            this.label1.TabIndex = 36;
            this.label1.Text = "Local Max Date";
            this.label1.Visible = false;
            // 
            // txtRemoteMaxDate
            // 
            this.txtRemoteMaxDate.Location = new System.Drawing.Point(269, 309);
            this.txtRemoteMaxDate.Name = "txtRemoteMaxDate";
            this.txtRemoteMaxDate.Size = new System.Drawing.Size(516, 28);
            this.txtRemoteMaxDate.TabIndex = 35;
            this.txtRemoteMaxDate.Visible = false;
            // 
            // txtLocalMaxDate
            // 
            this.txtLocalMaxDate.Location = new System.Drawing.Point(117, 307);
            this.txtLocalMaxDate.Name = "txtLocalMaxDate";
            this.txtLocalMaxDate.Size = new System.Drawing.Size(516, 28);
            this.txtLocalMaxDate.TabIndex = 34;
            this.txtLocalMaxDate.Visible = false;
            // 
            // btnSyncDB
            // 
            this.btnSyncDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSyncDB.Location = new System.Drawing.Point(411, 268);
            this.btnSyncDB.Name = "btnSyncDB";
            this.btnSyncDB.Size = new System.Drawing.Size(101, 61);
            this.btnSyncDB.TabIndex = 33;
            this.btnSyncDB.Text = "Sync Database With Web";
            this.btnSyncDB.UseVisualStyleBackColor = true;
            this.btnSyncDB.Visible = false;
            // 
            // lblBaseDirectory
            // 
            this.lblBaseDirectory.AutoSize = true;
            this.lblBaseDirectory.Location = new System.Drawing.Point(31, 549);
            this.lblBaseDirectory.Name = "lblBaseDirectory";
            this.lblBaseDirectory.Size = new System.Drawing.Size(91, 24);
            this.lblBaseDirectory.TabIndex = 31;
            this.lblBaseDirectory.Text = "EXE path";
            // 
            // lblExecutablePath
            // 
            this.lblExecutablePath.AutoSize = true;
            this.lblExecutablePath.Location = new System.Drawing.Point(31, 531);
            this.lblExecutablePath.Name = "lblExecutablePath";
            this.lblExecutablePath.Size = new System.Drawing.Size(91, 24);
            this.lblExecutablePath.TabIndex = 32;
            this.lblExecutablePath.Text = "EXE path";
            // 
            // txtExportStudentFilename
            // 
            this.txtExportStudentFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportStudentFilename.Location = new System.Drawing.Point(756, 300);
            this.txtExportStudentFilename.Name = "txtExportStudentFilename";
            this.txtExportStudentFilename.Size = new System.Drawing.Size(273, 31);
            this.txtExportStudentFilename.TabIndex = 29;
            this.txtExportStudentFilename.Text = "tblStudents.csv";
            this.txtExportStudentFilename.Visible = false;
            // 
            // txtExportFilename
            // 
            this.txtExportFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtExportFilename.Location = new System.Drawing.Point(639, 294);
            this.txtExportFilename.Name = "txtExportFilename";
            this.txtExportFilename.Size = new System.Drawing.Size(273, 31);
            this.txtExportFilename.TabIndex = 30;
            this.txtExportFilename.Text = "tblEvents.csv";
            this.txtExportFilename.Visible = false;
            // 
            // btnExportToWeb
            // 
            this.btnExportToWeb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportToWeb.Location = new System.Drawing.Point(530, 294);
            this.btnExportToWeb.Name = "btnExportToWeb";
            this.btnExportToWeb.Size = new System.Drawing.Size(101, 34);
            this.btnExportToWeb.TabIndex = 27;
            this.btnExportToWeb.Text = "Export Attendance to Web";
            this.btnExportToWeb.UseVisualStyleBackColor = true;
            this.btnExportToWeb.Visible = false;
            // 
            // btnExportAttendance
            // 
            this.btnExportAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportAttendance.Location = new System.Drawing.Point(638, 294);
            this.btnExportAttendance.Name = "btnExportAttendance";
            this.btnExportAttendance.Size = new System.Drawing.Size(101, 34);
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
            this.panel1.Location = new System.Drawing.Point(128, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(697, 103);
            this.panel1.TabIndex = 26;
            // 
            // btnBuildMaxAttendance
            // 
            this.btnBuildMaxAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuildMaxAttendance.Location = new System.Drawing.Point(211, 11);
            this.btnBuildMaxAttendance.Name = "btnBuildMaxAttendance";
            this.btnBuildMaxAttendance.Size = new System.Drawing.Size(139, 61);
            this.btnBuildMaxAttendance.TabIndex = 27;
            this.btnBuildMaxAttendance.Text = "Build Max Attendance";
            this.btnBuildMaxAttendance.UseVisualStyleBackColor = true;
            // 
            // btnEmailTest
            // 
            this.btnEmailTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmailTest.Location = new System.Drawing.Point(117, 11);
            this.btnEmailTest.Name = "btnEmailTest";
            this.btnEmailTest.Size = new System.Drawing.Size(88, 61);
            this.btnEmailTest.TabIndex = 24;
            this.btnEmailTest.Text = "Email Test";
            this.btnEmailTest.UseVisualStyleBackColor = true;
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
            // btnRankAnalysis
            // 
            this.btnRankAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRankAnalysis.Location = new System.Drawing.Point(7, 11);
            this.btnRankAnalysis.Name = "btnRankAnalysis";
            this.btnRankAnalysis.Size = new System.Drawing.Size(104, 61);
            this.btnRankAnalysis.TabIndex = 21;
            this.btnRankAnalysis.Text = "Rank Analysis";
            this.btnRankAnalysis.UseVisualStyleBackColor = true;
            // 
            // setupParameter
            // 
            this.setupParameter.MinimumWidth = 6;
            this.setupParameter.Name = "setupParameter";
            this.setupParameter.Width = 125;
            // 
            // setupValueString
            // 
            this.setupValueString.MinimumWidth = 6;
            this.setupValueString.Name = "setupValueString";
            this.setupValueString.Width = 125;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1116, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(89, 58);
            this.btnRefresh.TabIndex = 58;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dojoSidekickData
            // 
            this.dojoSidekickData.DataSetName = "DojoSidekickData";
            this.dojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(199, 509);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(756, 24);
            this.label19.TabIndex = 59;
            this.label19.Text = "Note: If the second screen is using > 100% scaling, the display may not be sized " +
    "correctly.";
            // 
            // frmSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1405, 691);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnExit);
            this.Name = "frmSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setup";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSetup_FormClosed);
            this.Load += new System.EventHandler(this.frmSetup_Load);
            this.tabControl1.ResumeLayout(false);
            this.Setup.ResumeLayout(false);
            this.Setup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sfDgSetupParameters)).EndInit();
            this.WindowSetup.ResumeLayout(false);
            this.WindowSetup.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.Revisions.ResumeLayout(false);
            this.Revisions.PerformLayout();
            this.FTP.ResumeLayout(false);
            this.FTP.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage WindowSetup;
        private System.Windows.Forms.TabPage Setup;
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
        private System.Windows.Forms.TabPage Revisions;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.TabPage FTP;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn setupParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn setupValueString;
        private Syncfusion.WinForms.DataGrid.SfDataGrid sfDgSetupParameters;
        private DojoSidekickData dojoSidekickData;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label19;
    }
}