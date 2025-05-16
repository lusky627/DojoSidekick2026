namespace DojoSidekick.Forms
{
    partial class frmTimerControl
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
            this.txtRoundCounter = new System.Windows.Forms.TextBox();
            this.lblStatusIndicator = new System.Windows.Forms.Label();
            this.lblRoundMode = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnResume = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnGo = new System.Windows.Forms.Button();
            this.ddlRoundCounter = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTime1 = new System.Windows.Forms.Label();
            this.btnOpenAudio = new System.Windows.Forms.Button();
            this.gbTime = new System.Windows.Forms.GroupBox();
            this.btnTime9 = new System.Windows.Forms.Button();
            this.btnTime8 = new System.Windows.Forms.Button();
            this.btnTime7 = new System.Windows.Forms.Button();
            this.btnTime6 = new System.Windows.Forms.Button();
            this.btnTime5 = new System.Windows.Forms.Button();
            this.btnTime3 = new System.Windows.Forms.Button();
            this.btnTime2 = new System.Windows.Forms.Button();
            this.btnTime1 = new System.Windows.Forms.Button();
            this.btnTime4 = new System.Windows.Forms.Button();
            this.btnTime10 = new System.Windows.Forms.Button();
            this.tmrRounds = new System.Windows.Forms.Timer(this.components);
            this.numCountdown = new System.Windows.Forms.NumericUpDown();
            this.gbRest = new System.Windows.Forms.GroupBox();
            this.btnRest9 = new System.Windows.Forms.Button();
            this.btnRest8 = new System.Windows.Forms.Button();
            this.btnRest7 = new System.Windows.Forms.Button();
            this.btnRest6 = new System.Windows.Forms.Button();
            this.btnRest5 = new System.Windows.Forms.Button();
            this.btnRest3 = new System.Windows.Forms.Button();
            this.btnRest2 = new System.Windows.Forms.Button();
            this.btnRest1 = new System.Windows.Forms.Button();
            this.btnRest4 = new System.Windows.Forms.Button();
            this.btnRest10 = new System.Windows.Forms.Button();
            this.pnlDisplay = new System.Windows.Forms.Panel();
            this.txtRoundData = new System.Windows.Forms.TextBox();
            this.btnCloseRoundTimer = new System.Windows.Forms.Button();
            this.gbxMode = new System.Windows.Forms.GroupBox();
            this.btnStopwatchMode = new System.Windows.Forms.Button();
            this.btnRoundsMode = new System.Windows.Forms.Button();
            this.btnGoNow = new System.Windows.Forms.Button();
            this.lblNow = new System.Windows.Forms.Label();
            this.lbl5SecDelay = new System.Windows.Forms.Label();
            this.gbTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCountdown)).BeginInit();
            this.gbRest.SuspendLayout();
            this.pnlDisplay.SuspendLayout();
            this.gbxMode.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtRoundCounter
            // 
            this.txtRoundCounter.BackColor = System.Drawing.Color.Blue;
            this.txtRoundCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundCounter.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundCounter.ForeColor = System.Drawing.Color.White;
            this.txtRoundCounter.Location = new System.Drawing.Point(13, 203);
            this.txtRoundCounter.Name = "txtRoundCounter";
            this.txtRoundCounter.Size = new System.Drawing.Size(231, 38);
            this.txtRoundCounter.TabIndex = 39;
            this.txtRoundCounter.Text = "Round 1 of 10";
            this.txtRoundCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStatusIndicator
            // 
            this.lblStatusIndicator.AutoSize = true;
            this.lblStatusIndicator.BackColor = System.Drawing.Color.Blue;
            this.lblStatusIndicator.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusIndicator.ForeColor = System.Drawing.Color.White;
            this.lblStatusIndicator.Location = new System.Drawing.Point(0, 1);
            this.lblStatusIndicator.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatusIndicator.Name = "lblStatusIndicator";
            this.lblStatusIndicator.Size = new System.Drawing.Size(79, 28);
            this.lblStatusIndicator.TabIndex = 34;
            this.lblStatusIndicator.Text = "Ready";
            this.lblStatusIndicator.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblRoundMode
            // 
            this.lblRoundMode.AutoSize = true;
            this.lblRoundMode.Location = new System.Drawing.Point(21, 467);
            this.lblRoundMode.Name = "lblRoundMode";
            this.lblRoundMode.Size = new System.Drawing.Size(41, 13);
            this.lblRoundMode.TabIndex = 38;
            this.lblRoundMode.Text = "label12";
            this.lblRoundMode.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.Location = new System.Drawing.Point(763, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 72);
            this.btnClose.TabIndex = 37;
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.BackColor = System.Drawing.Color.Blue;
            this.lblCountdown.Font = new System.Drawing.Font("Arial Black", 70F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.White;
            this.lblCountdown.Location = new System.Drawing.Point(-5, 4);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(275, 132);
            this.lblCountdown.TabIndex = 36;
            this.lblCountdown.Text = "1:00";
            this.lblCountdown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Blue;
            this.btnReset.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(168, 483);
            this.btnReset.Margin = new System.Windows.Forms.Padding(2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 100);
            this.btnReset.TabIndex = 30;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnResume
            // 
            this.btnResume.BackColor = System.Drawing.Color.Brown;
            this.btnResume.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResume.ForeColor = System.Drawing.Color.White;
            this.btnResume.Location = new System.Drawing.Point(328, 483);
            this.btnResume.Margin = new System.Windows.Forms.Padding(2);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(150, 100);
            this.btnResume.TabIndex = 31;
            this.btnResume.Text = "Resume";
            this.btnResume.UseVisualStyleBackColor = false;
            this.btnResume.Visible = false;
            this.btnResume.Click += new System.EventHandler(this.btnResume_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.Crimson;
            this.btnPause.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(328, 483);
            this.btnPause.Margin = new System.Windows.Forms.Padding(2);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(150, 100);
            this.btnPause.TabIndex = 32;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnGo
            // 
            this.btnGo.BackColor = System.Drawing.Color.LawnGreen;
            this.btnGo.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGo.Location = new System.Drawing.Point(328, 483);
            this.btnGo.Margin = new System.Windows.Forms.Padding(2);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(150, 100);
            this.btnGo.TabIndex = 33;
            this.btnGo.Text = "GO";
            this.btnGo.UseVisualStyleBackColor = false;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // ddlRoundCounter
            // 
            this.ddlRoundCounter.Font = new System.Drawing.Font("Arial Narrow", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlRoundCounter.FormattingEnabled = true;
            this.ddlRoundCounter.Items.AddRange(new object[] {
            "Continuous",
            "1",
            "2",
            "3",
            "4",
            "5",
            "10",
            "15",
            "20",
            "25"});
            this.ddlRoundCounter.Location = new System.Drawing.Point(24, 361);
            this.ddlRoundCounter.Margin = new System.Windows.Forms.Padding(2);
            this.ddlRoundCounter.Name = "ddlRoundCounter";
            this.ddlRoundCounter.Size = new System.Drawing.Size(227, 54);
            this.ddlRoundCounter.TabIndex = 29;
            this.ddlRoundCounter.Text = "Continuous";
            this.ddlRoundCounter.SelectedIndexChanged += new System.EventHandler(this.ddlRoundCounter_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(56, 316);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(165, 46);
            this.label10.TabIndex = 26;
            this.label10.Text = "Rounds";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(421, 260);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 46);
            this.label9.TabIndex = 27;
            this.label9.Text = "Rest";
            // 
            // lblTime1
            // 
            this.lblTime1.AutoSize = true;
            this.lblTime1.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime1.Location = new System.Drawing.Point(412, 55);
            this.lblTime1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTime1.Name = "lblTime1";
            this.lblTime1.Size = new System.Drawing.Size(112, 46);
            this.lblTime1.TabIndex = 28;
            this.lblTime1.Text = "Time";
            // 
            // btnOpenAudio
            // 
            this.btnOpenAudio.BackColor = System.Drawing.Color.Wheat;
            this.btnOpenAudio.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenAudio.Location = new System.Drawing.Point(10, 483);
            this.btnOpenAudio.Name = "btnOpenAudio";
            this.btnOpenAudio.Size = new System.Drawing.Size(149, 96);
            this.btnOpenAudio.TabIndex = 40;
            this.btnOpenAudio.Text = "Audio";
            this.btnOpenAudio.UseVisualStyleBackColor = false;
            this.btnOpenAudio.Click += new System.EventHandler(this.btnOpenAudio_Click);
            // 
            // gbTime
            // 
            this.gbTime.BackColor = System.Drawing.Color.Gray;
            this.gbTime.Controls.Add(this.btnTime9);
            this.gbTime.Controls.Add(this.btnTime8);
            this.gbTime.Controls.Add(this.btnTime7);
            this.gbTime.Controls.Add(this.btnTime6);
            this.gbTime.Controls.Add(this.btnTime5);
            this.gbTime.Controls.Add(this.btnTime3);
            this.gbTime.Controls.Add(this.btnTime2);
            this.gbTime.Controls.Add(this.btnTime1);
            this.gbTime.Controls.Add(this.btnTime4);
            this.gbTime.Controls.Add(this.btnTime10);
            this.gbTime.Location = new System.Drawing.Point(296, 103);
            this.gbTime.Name = "gbTime";
            this.gbTime.Size = new System.Drawing.Size(324, 141);
            this.gbTime.TabIndex = 235;
            this.gbTime.TabStop = false;
            // 
            // btnTime9
            // 
            this.btnTime9.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime9.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime9.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime9.Location = new System.Drawing.Point(255, 11);
            this.btnTime9.Name = "btnTime9";
            this.btnTime9.Size = new System.Drawing.Size(60, 60);
            this.btnTime9.TabIndex = 9;
            this.btnTime9.Text = "4:30";
            this.btnTime9.UseVisualStyleBackColor = false;
            this.btnTime9.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime8
            // 
            this.btnTime8.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime8.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime8.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime8.Location = new System.Drawing.Point(194, 71);
            this.btnTime8.Name = "btnTime8";
            this.btnTime8.Size = new System.Drawing.Size(60, 60);
            this.btnTime8.TabIndex = 8;
            this.btnTime8.Text = "4:00";
            this.btnTime8.UseVisualStyleBackColor = false;
            this.btnTime8.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime7
            // 
            this.btnTime7.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime7.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime7.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime7.Location = new System.Drawing.Point(194, 11);
            this.btnTime7.Name = "btnTime7";
            this.btnTime7.Size = new System.Drawing.Size(60, 60);
            this.btnTime7.TabIndex = 7;
            this.btnTime7.Text = "3:30";
            this.btnTime7.UseVisualStyleBackColor = false;
            this.btnTime7.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime6
            // 
            this.btnTime6.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime6.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime6.Location = new System.Drawing.Point(133, 71);
            this.btnTime6.Name = "btnTime6";
            this.btnTime6.Size = new System.Drawing.Size(60, 60);
            this.btnTime6.TabIndex = 6;
            this.btnTime6.Text = "3:00";
            this.btnTime6.UseVisualStyleBackColor = false;
            this.btnTime6.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime5
            // 
            this.btnTime5.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime5.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime5.Location = new System.Drawing.Point(133, 11);
            this.btnTime5.Name = "btnTime5";
            this.btnTime5.Size = new System.Drawing.Size(60, 60);
            this.btnTime5.TabIndex = 5;
            this.btnTime5.Text = "2:30";
            this.btnTime5.UseVisualStyleBackColor = false;
            this.btnTime5.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime3
            // 
            this.btnTime3.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime3.Location = new System.Drawing.Point(72, 11);
            this.btnTime3.Name = "btnTime3";
            this.btnTime3.Size = new System.Drawing.Size(60, 60);
            this.btnTime3.TabIndex = 3;
            this.btnTime3.Text = "1:30";
            this.btnTime3.UseVisualStyleBackColor = true;
            this.btnTime3.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime2
            // 
            this.btnTime2.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnTime2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime2.Location = new System.Drawing.Point(11, 71);
            this.btnTime2.Name = "btnTime2";
            this.btnTime2.Size = new System.Drawing.Size(60, 60);
            this.btnTime2.TabIndex = 2;
            this.btnTime2.Text = "1:00";
            this.btnTime2.UseVisualStyleBackColor = false;
            this.btnTime2.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime1
            // 
            this.btnTime1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime1.Location = new System.Drawing.Point(11, 11);
            this.btnTime1.Name = "btnTime1";
            this.btnTime1.Size = new System.Drawing.Size(60, 60);
            this.btnTime1.TabIndex = 1;
            this.btnTime1.Text = "30s";
            this.btnTime1.UseVisualStyleBackColor = true;
            this.btnTime1.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime4
            // 
            this.btnTime4.BackColor = System.Drawing.Color.GhostWhite;
            this.btnTime4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime4.Location = new System.Drawing.Point(72, 71);
            this.btnTime4.Name = "btnTime4";
            this.btnTime4.Size = new System.Drawing.Size(60, 60);
            this.btnTime4.TabIndex = 4;
            this.btnTime4.Text = "2:00";
            this.btnTime4.UseVisualStyleBackColor = false;
            this.btnTime4.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnTime10
            // 
            this.btnTime10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnTime10.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTime10.Location = new System.Drawing.Point(255, 71);
            this.btnTime10.Name = "btnTime10";
            this.btnTime10.Size = new System.Drawing.Size(60, 60);
            this.btnTime10.TabIndex = 10;
            this.btnTime10.Text = "5:00";
            this.btnTime10.UseVisualStyleBackColor = true;
            this.btnTime10.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // tmrRounds
            // 
            this.tmrRounds.Enabled = true;
            this.tmrRounds.Interval = 1000;
            this.tmrRounds.Tick += new System.EventHandler(this.tmrRounds_Tick);
            // 
            // numCountdown
            // 
            this.numCountdown.Location = new System.Drawing.Point(296, 81);
            this.numCountdown.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numCountdown.Name = "numCountdown";
            this.numCountdown.Size = new System.Drawing.Size(50, 20);
            this.numCountdown.TabIndex = 237;
            this.numCountdown.Visible = false;
            // 
            // gbRest
            // 
            this.gbRest.BackColor = System.Drawing.Color.Gray;
            this.gbRest.Controls.Add(this.btnRest9);
            this.gbRest.Controls.Add(this.btnRest8);
            this.gbRest.Controls.Add(this.btnRest7);
            this.gbRest.Controls.Add(this.btnRest6);
            this.gbRest.Controls.Add(this.btnRest5);
            this.gbRest.Controls.Add(this.btnRest3);
            this.gbRest.Controls.Add(this.btnRest2);
            this.gbRest.Controls.Add(this.btnRest1);
            this.gbRest.Controls.Add(this.btnRest4);
            this.gbRest.Controls.Add(this.btnRest10);
            this.gbRest.Location = new System.Drawing.Point(296, 309);
            this.gbRest.Name = "gbRest";
            this.gbRest.Size = new System.Drawing.Size(324, 141);
            this.gbRest.TabIndex = 235;
            this.gbRest.TabStop = false;
            // 
            // btnRest9
            // 
            this.btnRest9.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest9.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest9.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest9.Location = new System.Drawing.Point(255, 11);
            this.btnRest9.Name = "btnRest9";
            this.btnRest9.Size = new System.Drawing.Size(60, 60);
            this.btnRest9.TabIndex = 9;
            this.btnRest9.Text = "4:30";
            this.btnRest9.UseVisualStyleBackColor = false;
            this.btnRest9.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest8
            // 
            this.btnRest8.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest8.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest8.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest8.Location = new System.Drawing.Point(194, 71);
            this.btnRest8.Name = "btnRest8";
            this.btnRest8.Size = new System.Drawing.Size(60, 60);
            this.btnRest8.TabIndex = 8;
            this.btnRest8.Text = "4:00";
            this.btnRest8.UseVisualStyleBackColor = false;
            this.btnRest8.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest7
            // 
            this.btnRest7.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest7.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest7.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest7.Location = new System.Drawing.Point(194, 11);
            this.btnRest7.Name = "btnRest7";
            this.btnRest7.Size = new System.Drawing.Size(60, 60);
            this.btnRest7.TabIndex = 7;
            this.btnRest7.Text = "3:30";
            this.btnRest7.UseVisualStyleBackColor = false;
            this.btnRest7.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest6
            // 
            this.btnRest6.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest6.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest6.Location = new System.Drawing.Point(133, 71);
            this.btnRest6.Name = "btnRest6";
            this.btnRest6.Size = new System.Drawing.Size(60, 60);
            this.btnRest6.TabIndex = 6;
            this.btnRest6.Text = "3:00";
            this.btnRest6.UseVisualStyleBackColor = false;
            this.btnRest6.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest5
            // 
            this.btnRest5.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest5.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest5.Location = new System.Drawing.Point(133, 11);
            this.btnRest5.Name = "btnRest5";
            this.btnRest5.Size = new System.Drawing.Size(60, 60);
            this.btnRest5.TabIndex = 5;
            this.btnRest5.Text = "2:30";
            this.btnRest5.UseVisualStyleBackColor = false;
            this.btnRest5.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest3
            // 
            this.btnRest3.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest3.Location = new System.Drawing.Point(72, 11);
            this.btnRest3.Name = "btnRest3";
            this.btnRest3.Size = new System.Drawing.Size(60, 60);
            this.btnRest3.TabIndex = 3;
            this.btnRest3.Text = "1:30";
            this.btnRest3.UseVisualStyleBackColor = true;
            this.btnRest3.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest2
            // 
            this.btnRest2.BackColor = System.Drawing.Color.White;
            this.btnRest2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest2.Location = new System.Drawing.Point(11, 71);
            this.btnRest2.Name = "btnRest2";
            this.btnRest2.Size = new System.Drawing.Size(60, 60);
            this.btnRest2.TabIndex = 2;
            this.btnRest2.Text = "1:00";
            this.btnRest2.UseVisualStyleBackColor = false;
            this.btnRest2.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest1
            // 
            this.btnRest1.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnRest1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest1.Location = new System.Drawing.Point(11, 11);
            this.btnRest1.Name = "btnRest1";
            this.btnRest1.Size = new System.Drawing.Size(60, 60);
            this.btnRest1.TabIndex = 1;
            this.btnRest1.Text = "30s";
            this.btnRest1.UseVisualStyleBackColor = false;
            this.btnRest1.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest4
            // 
            this.btnRest4.BackColor = System.Drawing.Color.GhostWhite;
            this.btnRest4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest4.Location = new System.Drawing.Point(72, 71);
            this.btnRest4.Name = "btnRest4";
            this.btnRest4.Size = new System.Drawing.Size(60, 60);
            this.btnRest4.TabIndex = 4;
            this.btnRest4.Text = "2:00";
            this.btnRest4.UseVisualStyleBackColor = false;
            this.btnRest4.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // btnRest10
            // 
            this.btnRest10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnRest10.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest10.Location = new System.Drawing.Point(255, 71);
            this.btnRest10.Name = "btnRest10";
            this.btnRest10.Size = new System.Drawing.Size(60, 60);
            this.btnRest10.TabIndex = 10;
            this.btnRest10.Text = "5:00";
            this.btnRest10.UseVisualStyleBackColor = true;
            this.btnRest10.Click += new System.EventHandler(this.processRestButtonPress);
            // 
            // pnlDisplay
            // 
            this.pnlDisplay.BackColor = System.Drawing.Color.Blue;
            this.pnlDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDisplay.Controls.Add(this.lblStatusIndicator);
            this.pnlDisplay.Controls.Add(this.lblCountdown);
            this.pnlDisplay.Location = new System.Drawing.Point(5, 82);
            this.pnlDisplay.Name = "pnlDisplay";
            this.pnlDisplay.Size = new System.Drawing.Size(279, 166);
            this.pnlDisplay.TabIndex = 238;
            // 
            // txtRoundData
            // 
            this.txtRoundData.BackColor = System.Drawing.Color.Blue;
            this.txtRoundData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundData.ForeColor = System.Drawing.Color.White;
            this.txtRoundData.Location = new System.Drawing.Point(181, 83);
            this.txtRoundData.Name = "txtRoundData";
            this.txtRoundData.Size = new System.Drawing.Size(100, 13);
            this.txtRoundData.TabIndex = 0;
            this.txtRoundData.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnCloseRoundTimer
            // 
            this.btnCloseRoundTimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseRoundTimer.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnCloseRoundTimer.Location = new System.Drawing.Point(552, 12);
            this.btnCloseRoundTimer.Name = "btnCloseRoundTimer";
            this.btnCloseRoundTimer.Size = new System.Drawing.Size(80, 72);
            this.btnCloseRoundTimer.TabIndex = 239;
            this.btnCloseRoundTimer.UseVisualStyleBackColor = true;
            this.btnCloseRoundTimer.Click += new System.EventHandler(this.btnCloseRoundTimer_Click);
            // 
            // gbxMode
            // 
            this.gbxMode.Controls.Add(this.btnStopwatchMode);
            this.gbxMode.Controls.Add(this.btnRoundsMode);
            this.gbxMode.Location = new System.Drawing.Point(0, 0);
            this.gbxMode.Name = "gbxMode";
            this.gbxMode.Size = new System.Drawing.Size(392, 75);
            this.gbxMode.TabIndex = 240;
            this.gbxMode.TabStop = false;
            this.gbxMode.Text = "groupBox1";
            // 
            // btnStopwatchMode
            // 
            this.btnStopwatchMode.Font = new System.Drawing.Font("Arial Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopwatchMode.Location = new System.Drawing.Point(181, 9);
            this.btnStopwatchMode.Name = "btnStopwatchMode";
            this.btnStopwatchMode.Size = new System.Drawing.Size(192, 60);
            this.btnStopwatchMode.TabIndex = 3;
            this.btnStopwatchMode.Text = "Stopwatch";
            this.btnStopwatchMode.UseVisualStyleBackColor = true;
            this.btnStopwatchMode.Click += new System.EventHandler(this.btnStopwatchMode_Click);
            // 
            // btnRoundsMode
            // 
            this.btnRoundsMode.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnRoundsMode.Font = new System.Drawing.Font("Arial Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoundsMode.Location = new System.Drawing.Point(6, 9);
            this.btnRoundsMode.Name = "btnRoundsMode";
            this.btnRoundsMode.Size = new System.Drawing.Size(142, 60);
            this.btnRoundsMode.TabIndex = 2;
            this.btnRoundsMode.Text = "Rounds";
            this.btnRoundsMode.UseVisualStyleBackColor = false;
            this.btnRoundsMode.Click += new System.EventHandler(this.btnRoundsMode_Click);
            // 
            // btnGoNow
            // 
            this.btnGoNow.BackColor = System.Drawing.Color.LawnGreen;
            this.btnGoNow.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoNow.Location = new System.Drawing.Point(482, 483);
            this.btnGoNow.Margin = new System.Windows.Forms.Padding(2);
            this.btnGoNow.Name = "btnGoNow";
            this.btnGoNow.Size = new System.Drawing.Size(150, 100);
            this.btnGoNow.TabIndex = 33;
            this.btnGoNow.Text = "GO\r\n";
            this.btnGoNow.UseVisualStyleBackColor = false;
            this.btnGoNow.Click += new System.EventHandler(this.btnGoNow_Click);
            // 
            // lblNow
            // 
            this.lblNow.AutoSize = true;
            this.lblNow.BackColor = System.Drawing.Color.LawnGreen;
            this.lblNow.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNow.Location = new System.Drawing.Point(527, 554);
            this.lblNow.Name = "lblNow";
            this.lblNow.Size = new System.Drawing.Size(49, 24);
            this.lblNow.TabIndex = 241;
            this.lblNow.Text = "Now";
            // 
            // lbl5SecDelay
            // 
            this.lbl5SecDelay.AutoSize = true;
            this.lbl5SecDelay.BackColor = System.Drawing.Color.LawnGreen;
            this.lbl5SecDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5SecDelay.Location = new System.Drawing.Point(349, 555);
            this.lbl5SecDelay.Name = "lbl5SecDelay";
            this.lbl5SecDelay.Size = new System.Drawing.Size(105, 24);
            this.lbl5SecDelay.TabIndex = 241;
            this.lbl5SecDelay.Text = "5 sec delay";
            // 
            // frmTimerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 611);
            this.Controls.Add(this.lblRoundMode);
            this.Controls.Add(this.lbl5SecDelay);
            this.Controls.Add(this.lblNow);
            this.Controls.Add(this.gbxMode);
            this.Controls.Add(this.lblTime1);
            this.Controls.Add(this.txtRoundData);
            this.Controls.Add(this.btnCloseRoundTimer);
            this.Controls.Add(this.numCountdown);
            this.Controls.Add(this.gbRest);
            this.Controls.Add(this.gbTime);
            this.Controls.Add(this.btnOpenAudio);
            this.Controls.Add(this.txtRoundCounter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.ddlRoundCounter);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.pnlDisplay);
            this.Controls.Add(this.btnGoNow);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.btnResume);
            this.Controls.Add(this.btnPause);
            this.Name = "frmTimerControl";
            this.Text = "Timer Control";
            this.Load += new System.EventHandler(this.frmTimerControl_Load);
            this.gbTime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCountdown)).EndInit();
            this.gbRest.ResumeLayout(false);
            this.pnlDisplay.ResumeLayout(false);
            this.pnlDisplay.PerformLayout();
            this.gbxMode.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRoundCounter;
        private System.Windows.Forms.Label lblStatusIndicator;
        private System.Windows.Forms.Label lblRoundMode;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.ComboBox ddlRoundCounter;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTime1;
        private System.Windows.Forms.Button btnOpenAudio;
        private System.Windows.Forms.GroupBox gbTime;
        private System.Windows.Forms.Button btnTime2;
        private System.Windows.Forms.Button btnTime1;
        private System.Windows.Forms.Button btnTime10;
        private System.Windows.Forms.Button btnTime3;
        private System.Windows.Forms.Button btnTime4;
        private System.Windows.Forms.Button btnTime5;
        private System.Windows.Forms.Button btnTime7;
        private System.Windows.Forms.Button btnTime6;
        private System.Windows.Forms.Button btnTime9;
        private System.Windows.Forms.Button btnTime8;
        private System.Windows.Forms.Timer tmrRounds;
        private System.Windows.Forms.NumericUpDown numCountdown;
        private System.Windows.Forms.GroupBox gbRest;
        private System.Windows.Forms.Button btnRest9;
        private System.Windows.Forms.Button btnRest8;
        private System.Windows.Forms.Button btnRest7;
        private System.Windows.Forms.Button btnRest6;
        private System.Windows.Forms.Button btnRest5;
        private System.Windows.Forms.Button btnRest3;
        private System.Windows.Forms.Button btnRest2;
        private System.Windows.Forms.Button btnRest1;
        private System.Windows.Forms.Button btnRest4;
        private System.Windows.Forms.Button btnRest10;
        private System.Windows.Forms.Panel pnlDisplay;
        private System.Windows.Forms.TextBox txtRoundData;
        private System.Windows.Forms.Button btnCloseRoundTimer;
        private System.Windows.Forms.GroupBox gbxMode;
        private System.Windows.Forms.Button btnStopwatchMode;
        private System.Windows.Forms.Button btnRoundsMode;
        private System.Windows.Forms.Button btnGoNow;
        private System.Windows.Forms.Label lblNow;
        private System.Windows.Forms.Label lbl5SecDelay;
    }
}