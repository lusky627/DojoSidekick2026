using DojoSidekick;
using iText.IO.Font;
using iText.StyledXmlParser.Jsoup.Parser;
using Microsoft.ReportingServices.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DojoSidekick.Forms
{
    public partial class frmTimerControl : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public SoundPlayer roundChimePlayer = new SoundPlayer();
        public SoundPlayer restChimePlayer = new SoundPlayer();


        public frmTimerControl()
        {
            InitializeComponent();
        }

        private void frmTimerControl_Load(object sender, EventArgs e)
        {
            appGlobals.roundMode = -2;  // Ready Status
            appGlobals.countdown = 60;

            IntPtr hWnd = FindWindow(null, "Round Timer Display");
            if (hWnd == IntPtr.Zero)    // If window is not found, then open it
            {
                frmRoundTimerDisplay frmRoundTimer = new frmRoundTimerDisplay();
                frmRoundTimer.Show();
                frmRoundTimer.Location = new Point(appGlobals.timerXLocation, appGlobals.timerYLocation);
                if (appGlobals.timerMaximized == true)
                    frmRoundTimer.WindowState = FormWindowState.Maximized;
                else
                {
                    frmRoundTimer.WindowState = FormWindowState.Normal;
                    frmRoundTimer.Height      = appGlobals.timerHeight;
                    frmRoundTimer.Width       = appGlobals.timerWidth;
                }
            }


        }

        private void btnOpenAudio_Click(object sender, EventArgs e)
        {
            try
            {
                Process p = new Process();
                p.StartInfo.FileName = appGlobals.audioPlayer;
                p.Start();
            }
            catch { }
        }

       
        private void setCountdown(int secs)
        {
            appGlobals.countdown = secs;
            Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = Program.ts.ToString(@"m\:ss");
        }

        private void clearTimeButtonGroup()
        {
            Color clrBackground = Color.GhostWhite;
            foreach (Control btnTime in gbTime.Controls)
                btnTime.BackColor = clrBackground;
        }    
        private void processTimeButtonPress(object sender, EventArgs e)
        {
            Button btnTime = ( Button ) sender;
            int buttonIndex = btnTime.TabIndex;
            manageTimeButtonGroup(ref btnTime,buttonIndex * 30);
            appGlobals.countdownReset = buttonIndex * 30;            
        }                
        private void manageTimeButtonGroup(ref Button btnTimeSelection, int countDownSecs)
        {
            clearTimeButtonGroup();
            btnTimeSelection.BackColor = Color.DarkTurquoise;
            if (appGlobals.roundMode == -2)
                setCountdown(countDownSecs);
        }

        private void clearRestButtonGroup()
        {
            Color clrBackground = Color.GhostWhite;
            foreach (Control btnRest in gbRest.Controls)
                btnRest.BackColor = clrBackground;
        }
        private void processRestButtonPress(object sender, EventArgs e)
        {
            Button btnRest = (Button)sender;
            int buttonIndex = btnRest.TabIndex;
            manageRestButtonGroup(ref btnRest, buttonIndex * 30);
            appGlobals.restSecs = buttonIndex * 30;
            txtRoundData.Text =  TimeSpan.FromSeconds(appGlobals.countdownReset).ToString(@"m\:ss") + " - " + TimeSpan.FromSeconds(appGlobals.restSecs).ToString(@"m\:ss");
        }
        private void manageRestButtonGroup(ref Button btnRestSelection, int restSecs)
        {
            clearRestButtonGroup();
            btnRestSelection.BackColor = Color.DarkTurquoise;
            appGlobals.restSecs = restSecs;
        }


        private void btnGo_Click(object sender, EventArgs e)
        {
            // 0= stopped, 1=running, 2 = resting, -1 = starting, -2 = ready 4 = countdown done
            if (appGlobals.stopwatchMode == true)
            {
                appGlobals.roundMode = 1;
                tmrRounds.Enabled = true;
                tmrRounds.Start();
            }
            else
            {
                appGlobals.roundMode = -1;
                appGlobals.countdown = 5;
                tmrRounds.Enabled = true;
                tmrRounds.Start();
            }
            btnGo.Visible = false;
            btnGoNow.Visible = false;
            lbl5SecDelay.Visible = false;
            lblNow.Visible = false;
            btnPause.Visible = true;
            btnResume.Visible = false;

        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            btnResume.Visible = false;
            appGlobals.roundMode = appGlobals.lastRoundMode;            
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            appGlobals.lastRoundMode = appGlobals.roundMode;

            if (appGlobals.roundMode == 0)
            {
                btnResume.Visible = false;
                appGlobals.roundMode = 1;
            }
            else
            {
                btnResume.Visible = true;
                appGlobals.roundMode = 0;
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            appGlobals.roundMode = -2;

            if (appGlobals.roundMaxCount == 0)
                appGlobals.roundCount = 1;
            else
                appGlobals.roundCount = appGlobals.roundMaxCount;

            appGlobals.countdown = (int) numCountdown.Value;

            if (appGlobals.stopwatchMode == true)
                Program.ts = TimeSpan.FromSeconds(0);
            else
            {
                //clearTimeButtonGroup();
                //btnTime2.BackColor = Color.DarkTurquoise;
                //appGlobals.countdownReset = 60;
                Program.ts = TimeSpan.FromSeconds(appGlobals.countdownReset);
                appGlobals.countdown = appGlobals.countdownReset;
            }
                

            lblCountdown.Text = Program.ts.ToString(@"m\:ss");
            
            btnResume.Visible = false;
            btnGo.Visible     = true;
            btnGoNow.Visible = true;
            lbl5SecDelay.Visible = true;
            lblNow.Visible = true;
            btnPause.Visible  = false;
        }        

        private void tmrRounds_Tick(object sender, EventArgs e)
        {
            lblRoundMode.Text = appGlobals.roundMode.ToString();
            txtRoundData.Text = TimeSpan.FromSeconds(appGlobals.countdownReset).ToString(@"m\:ss") + " - " + TimeSpan.FromSeconds(appGlobals.restSecs).ToString(@"m\:ss");

            if (appGlobals.roundMaxCount > 0)    // counting down
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString() + " of " + appGlobals.roundMaxCount.ToString();
            else
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString();


            // 0 = Paused, 1=running, 2 = resting, -1 = starting, -2=Ready 3 = Rounds Complete
            if (appGlobals.roundMode == 0)
            {
                appGlobals.roundStatus = "Paused";
                setControlColors(Color.Black, Color.Orange);
                Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    roundChimePlayer.Stream = Properties.Resources._2BellDing;
                    roundChimePlayer.Play();
                    
                    lblCountdown.Text = appGlobals.countdown.ToString();
                    Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                    lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                    appGlobals.roundMode = 1;

                }
            }
            else if (appGlobals.roundMode == -1) // -1 = starting
            {
                if (appGlobals.stopwatchMode == true)
                {
                    roundChimePlayer.Stream = Properties.Resources._3BellDing;
                    roundChimePlayer.Play();
                    appGlobals.countdown = appGlobals.countdownReset;
                    Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                    lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                    appGlobals.roundMode = 1;
                }
                else
                {
                    appGlobals.roundStatus = "Starting...";
                    setControlColors(Color.White, Color.Black);
                    appGlobals.countdown = appGlobals.countdown - 1;
                    Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                    lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                    if (appGlobals.countdown == 0)
                    {
                        roundChimePlayer.Stream = Properties.Resources._3BellDing;
                        roundChimePlayer.Play();
                        appGlobals.countdown = appGlobals.countdownReset;
                        Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                        lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                        appGlobals.roundMode = 1;
                    }
                }
            }
            else if (appGlobals.roundMode == 1) //  1=running
            {
                setControlColors(Color.White, Color.Green);
                appGlobals.roundStatus = "Active";

                if (appGlobals.stopwatchMode == true)
                    appGlobals.countdown = appGlobals.countdown + 1 ;
                else
                    appGlobals.countdown = appGlobals.countdown - 1;

                Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = Program.ts.ToString(@"m\:ss");

                if (appGlobals.countdown == 0) //0 = Paused
                {
                    if (manageRoundCount() == 0)    // Not expired
                    {
                        roundChimePlayer.Stream = Properties.Resources._3BellDing;
                        roundChimePlayer.Play();
                        appGlobals.countdown = appGlobals.restSecs;
                        Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                        lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                        appGlobals.roundMode = 2;
                    }
                }
            }
            else if (appGlobals.roundMode == 2) //2 = resting
            {
                appGlobals.roundStatus = "Rest";
                setControlColors(Color.White, Color.Red);
                appGlobals.countdown = appGlobals.countdown - 1;
                Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    if (manageRoundCount() == 0)    // Not expired
                    {
                        roundChimePlayer.Stream = Properties.Resources._2BellDing;
                        roundChimePlayer.Play();
                        appGlobals.countdown = appGlobals.countdownReset;
                        lblCountdown.Text = appGlobals.countdown.ToString();
                        Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                        lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                        appGlobals.roundMode = 1;
                    }

                }
            }
            else // -2 = Ready 
            {
                if (appGlobals.stopwatchMode == true)
                {
                    appGlobals.roundStatus = "Stopwatch";
                    Program.ts = TimeSpan.FromSeconds(0);
                    lblCountdown.Text = Program.ts.ToString(@"m\:ss");
                }
                else
                    appGlobals.roundStatus = "Ready";
                
                setControlColors(Color.White, Color.Blue);
                
            }

            lblStatusIndicator.Text = appGlobals.roundStatus;
        }

       
       

        private void setControlColors(Color foreGround, Color backGround)
        {
            lblCountdown.BackColor = backGround;
            lblCountdown.ForeColor = foreGround;
            lblStatusIndicator.BackColor = backGround;
            lblStatusIndicator.ForeColor = foreGround;
            txtRoundCounter.BackColor = backGround;
            txtRoundCounter.ForeColor = foreGround;
            pnlDisplay.BackColor = backGround;
            txtRoundData.BackColor = backGround;
        }

private int manageRoundCount()
{
    if (appGlobals.roundMode == 2)
    {
        if (appGlobals.roundCount == appGlobals.roundMaxCount)
        {
            appGlobals.roundMode = 4;  //Rounds complete
            roundChimePlayer.Stream = Properties.Resources._3BellDing;
            roundChimePlayer.Play();
            roundChimePlayer.Play();
            return 1;   
        }
        appGlobals.roundCount++;
        return 0; // roundCount not expired
            }
    else
        return 0;
}

        private void btnCloseRoundTimer_Click(object sender, EventArgs e)
        {
            IntPtr hWnd = FindWindow(null, "Round Timer Display");
            if (hWnd == IntPtr.Zero)    // If window is found, then close it
                Console.WriteLine("Window not found");
            else
                //Close timer display
                SendMessage(hWnd, Program.WM_CLOSE, 0, 0);
            this.Close();
        }

        private void btnRoundsMode_Click(object sender, EventArgs e)
        {
            btnRoundsMode.BackColor = Color.DarkTurquoise;
            btnStopwatchMode.BackColor = Color.White;            
            manageTimeButtonGroup(ref btnTime2, 60);
            manageRestButtonGroup(ref btnRest1, 30);
            appGlobals.stopwatchMode = false;
            enableDisableTimeRest(true);
        }

        private void enableDisableTimeRest(bool state)
        {
            gbTime.Enabled = state;
            gbRest.Enabled = state;
            ddlRoundCounter.Enabled = state;
            btnTime1.Enabled = state;
            btnTime2.Enabled = state;
            btnTime3.Enabled = state;
            btnTime4.Enabled = state;
            btnTime5.Enabled = state;
            btnTime6.Enabled = state;
            btnTime7.Enabled = state;
            btnTime8.Enabled = state;
            btnTime9.Enabled = state;
            btnTime10.Enabled = state;
            btnRest1.Enabled = state;
            btnRest2.Enabled = state;
            btnRest3.Enabled = state;
            btnRest4.Enabled = state;
            btnRest5.Enabled = state;
            btnRest6.Enabled = state;
            btnRest7.Enabled = state;
            btnRest8.Enabled = state;
            btnRest9.Enabled = state;
            btnRest10.Enabled = state;
        }

        private void btnStopwatchMode_Click(object sender, EventArgs e)
        {
            // 0 = Paused, 1=running, 2 = resting, -1 = starting, -2=Ready 4 = Rounds complete
            appGlobals.roundMode = -2;
            btnRoundsMode.BackColor = Color.White;
            btnStopwatchMode.BackColor = Color.DarkTurquoise;
            appGlobals.countdownReset = 0;
            appGlobals.countdown = 0;
            appGlobals.stopwatchMode = true;
            txtRoundCounter.Text = "Stopwatch";
            enableDisableTimeRest(false);
            ddlRoundCounter.Enabled = false;
        }

        private void ddlRoundCounter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRoundCounter.SelectedIndex == 0)
                appGlobals.roundMaxCount = 0;
            else
                appGlobals.roundMaxCount = Convert.ToInt16( ddlRoundCounter.Items[ddlRoundCounter.SelectedIndex]);
        }

        private void btnGoNow_Click(object sender, EventArgs e)
        {
            // 0= stopped, 1=running, 2 = resting, -1 = starting, -2 = ready 4 = countdown done
            if (appGlobals.stopwatchMode == true)
            {
                appGlobals.roundMode = 1;
                tmrRounds.Enabled = true;
                tmrRounds.Start();
            }
            else
            {
                appGlobals.roundMode = 1;                
                tmrRounds.Enabled = true;
                tmrRounds.Start();
            }
            btnGo.Visible     = false;
            btnGoNow.Visible  = false;
            btnGoNow.Visible = false;
            lbl5SecDelay.Visible = false;
            lblNow.Visible = false;
            btnPause.Visible  = true;
            btnResume.Visible = false;
        }
    }
}
