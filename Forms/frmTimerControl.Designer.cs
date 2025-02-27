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
            this.label11 = new System.Windows.Forms.Label();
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.btnRest1 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.gbTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCountdown)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtRoundCounter
            // 
            this.txtRoundCounter.BackColor = System.Drawing.Color.Blue;
            this.txtRoundCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundCounter.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundCounter.ForeColor = System.Drawing.Color.White;
            this.txtRoundCounter.Location = new System.Drawing.Point(362, 251);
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
            this.lblStatusIndicator.Location = new System.Drawing.Point(357, 130);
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
            this.lblRoundMode.Location = new System.Drawing.Point(24, 464);
            this.lblRoundMode.Name = "lblRoundMode";
            this.lblRoundMode.Size = new System.Drawing.Size(41, 13);
            this.lblRoundMode.TabIndex = 38;
            this.lblRoundMode.Text = "label12";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.Location = new System.Drawing.Point(764, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 72);
            this.btnClose.TabIndex = 37;
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.BackColor = System.Drawing.Color.Blue;
            this.lblCountdown.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblCountdown.Font = new System.Drawing.Font("Arial Black", 40F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.White;
            this.lblCountdown.Location = new System.Drawing.Point(358, 170);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(160, 78);
            this.lblCountdown.TabIndex = 36;
            this.lblCountdown.Text = "1:30";
            this.lblCountdown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Black", 50F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(68, -10);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(504, 95);
            this.label11.TabIndex = 35;
            this.label11.Text = "Round Timer";
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Blue;
            this.btnReset.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(186, 488);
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
            this.btnResume.Location = new System.Drawing.Point(343, 488);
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
            this.btnPause.Location = new System.Drawing.Point(343, 488);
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
            this.btnGo.Location = new System.Drawing.Point(497, 488);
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
            this.ddlRoundCounter.Location = new System.Drawing.Point(354, 387);
            this.ddlRoundCounter.Margin = new System.Windows.Forms.Padding(2);
            this.ddlRoundCounter.Name = "ddlRoundCounter";
            this.ddlRoundCounter.Size = new System.Drawing.Size(227, 54);
            this.ddlRoundCounter.TabIndex = 29;
            this.ddlRoundCounter.Text = "Continuous";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(386, 342);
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
            this.label9.Location = new System.Drawing.Point(137, 268);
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
            this.lblTime1.Location = new System.Drawing.Point(131, 85);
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
            this.btnOpenAudio.Location = new System.Drawing.Point(12, 488);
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
            this.gbTime.Location = new System.Drawing.Point(15, 130);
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
            // numCountdown
            // 
            this.numCountdown.Location = new System.Drawing.Point(15, 108);
            this.numCountdown.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numCountdown.Name = "numCountdown";
            this.numCountdown.Size = new System.Drawing.Size(50, 20);
            this.numCountdown.TabIndex = 237;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gray;
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.button5);
            this.groupBox1.Controls.Add(this.button6);
            this.groupBox1.Controls.Add(this.button7);
            this.groupBox1.Controls.Add(this.btnRest1);
            this.groupBox1.Controls.Add(this.button9);
            this.groupBox1.Controls.Add(this.button10);
            this.groupBox1.Location = new System.Drawing.Point(12, 317);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(324, 141);
            this.groupBox1.TabIndex = 235;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.GhostWhite;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(255, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(60, 60);
            this.button1.TabIndex = 9;
            this.button1.Text = "4:30";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.GhostWhite;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(194, 71);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(60, 60);
            this.button2.TabIndex = 8;
            this.button2.Text = "4:00";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.GhostWhite;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button3.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(194, 11);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 60);
            this.button3.TabIndex = 7;
            this.button3.Text = "3:30";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.GhostWhite;
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(133, 71);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(60, 60);
            this.button4.TabIndex = 6;
            this.button4.Text = "3:00";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.GhostWhite;
            this.button5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button5.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(133, 11);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(60, 60);
            this.button5.TabIndex = 5;
            this.button5.Text = "2:30";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(72, 11);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(60, 60);
            this.button6.TabIndex = 3;
            this.button6.Text = "1:30";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.DarkTurquoise;
            this.button7.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.Location = new System.Drawing.Point(11, 71);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(60, 60);
            this.button7.TabIndex = 2;
            this.button7.Text = "1:00";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // btnRest1
            // 
            this.btnRest1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest1.Location = new System.Drawing.Point(11, 11);
            this.btnRest1.Name = "btnRest1";
            this.btnRest1.Size = new System.Drawing.Size(60, 60);
            this.btnRest1.TabIndex = 1;
            this.btnRest1.Text = "30s";
            this.btnRest1.UseVisualStyleBackColor = true;
            this.btnRest1.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.GhostWhite;
            this.button9.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button9.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button9.Location = new System.Drawing.Point(72, 71);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(60, 60);
            this.button9.TabIndex = 4;
            this.button9.Text = "2:00";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // button10
            // 
            this.button10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button10.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button10.Location = new System.Drawing.Point(255, 71);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(60, 60);
            this.button10.TabIndex = 10;
            this.button10.Text = "5:00";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.processTimeButtonPress);
            // 
            // frmTimerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(645, 611);
            this.Controls.Add(this.numCountdown);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbTime);
            this.Controls.Add(this.btnOpenAudio);
            this.Controls.Add(this.txtRoundCounter);
            this.Controls.Add(this.lblStatusIndicator);
            this.Controls.Add(this.lblRoundMode);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnResume);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.ddlRoundCounter);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblTime1);
            this.Name = "frmTimerControl";
            this.Text = "Timer Control";
            this.Load += new System.EventHandler(this.frmTimerControl_Load);
            this.gbTime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCountdown)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRoundCounter;
        private System.Windows.Forms.Label lblStatusIndicator;
        private System.Windows.Forms.Label lblRoundMode;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Label label11;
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button btnRest1;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
    }
}