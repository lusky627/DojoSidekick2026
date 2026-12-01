namespace DojoSidekick.Forms
{
    partial class frmRoundTimerDisplay_small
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
            this.lblCountdown = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblRoundMode = new System.Windows.Forms.Label();
            this.txtRoundCounter = new System.Windows.Forms.TextBox();
            this.txtRoundData = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Arial Black", 300F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.White;
            this.lblCountdown.Location = new System.Drawing.Point(1, 232);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(1169, 564);
            this.lblCountdown.TabIndex = 6;
            this.lblCountdown.Text = "1:30";
            this.lblCountdown.Click += new System.EventHandler(this.lblCountdown_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 250;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Arial Black", 100F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(12, 9);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(529, 188);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Ready";
            this.lblStatus.Click += new System.EventHandler(this.lblCountdown_Click);
            // 
            // lblRoundMode
            // 
            this.lblRoundMode.AutoSize = true;
            this.lblRoundMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoundMode.ForeColor = System.Drawing.Color.White;
            this.lblRoundMode.Location = new System.Drawing.Point(40, 212);
            this.lblRoundMode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRoundMode.Name = "lblRoundMode";
            this.lblRoundMode.Size = new System.Drawing.Size(57, 20);
            this.lblRoundMode.TabIndex = 7;
            this.lblRoundMode.Text = "label1";
            this.lblRoundMode.Visible = false;
            // 
            // txtRoundCounter
            // 
            this.txtRoundCounter.BackColor = System.Drawing.Color.Blue;
            this.txtRoundCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundCounter.Font = new System.Drawing.Font("Arial Black", 50F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundCounter.ForeColor = System.Drawing.Color.White;
            this.txtRoundCounter.Location = new System.Drawing.Point(144, 788);
            this.txtRoundCounter.Name = "txtRoundCounter";
            this.txtRoundCounter.Size = new System.Drawing.Size(1026, 95);
            this.txtRoundCounter.TabIndex = 9;
            this.txtRoundCounter.Text = "Round 1";
            this.txtRoundCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtRoundData
            // 
            this.txtRoundData.BackColor = System.Drawing.Color.Blue;
            this.txtRoundData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundData.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundData.ForeColor = System.Drawing.Color.White;
            this.txtRoundData.Location = new System.Drawing.Point(1208, 9);
            this.txtRoundData.Name = "txtRoundData";
            this.txtRoundData.Size = new System.Drawing.Size(536, 91);
            this.txtRoundData.TabIndex = 10;
            this.txtRoundData.Text = "1:00 / 2:00";
            this.txtRoundData.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmRoundTimerDisplay_small
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.Blue;
            this.ClientSize = new System.Drawing.Size(1355, 912);
            this.Controls.Add(this.txtRoundData);
            this.Controls.Add(this.txtRoundCounter);
            this.Controls.Add(this.lblRoundMode);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblCountdown);
            this.Name = "frmRoundTimerDisplay_small";
            this.Text = "Round Timer Display";
            this.Load += new System.EventHandler(this.frmRoundTimerDisplay_small_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblRoundMode;
        private System.Windows.Forms.TextBox txtRoundCounter;
        private System.Windows.Forms.TextBox txtRoundData;
    }
}