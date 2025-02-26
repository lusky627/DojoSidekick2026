using iText.IO.Font;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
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




        public frmTimerControl()
        {
            InitializeComponent();
        }

        private void frmTimerControl_Load(object sender, EventArgs e)
        {
            appGlobals.roundMode = -2;  // Ready Status
            

          
            IntPtr hWnd = FindWindow(null, "Round Timer");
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
                    frmRoundTimer.Height = appGlobals.timerHeight;
                    frmRoundTimer.Width = appGlobals.timerWidth;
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

        private void lstTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (appGlobals.roundMode == 0 || appGlobals.roundMode == -2)  // only set countdown if counter is not active, otherwise it will update on next cycle
            {
                appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
                Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = Program.ts.ToString(@"m\:ss");
            }
        }
        private void setCountdown(int secs)
        {
            appGlobals.countdown = secs;
            Program.ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = Program.ts.ToString(@"m\:ss");
        }

        private void clearButtonGroup()
        {
            Color clrBackground = Color.GhostWhite;
            foreach (Control btnTime in gbTime.Controls)
                btnTime.BackColor = clrBackground;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            Button btnTime =  (Button) sender;
            btnTime.BackColor = Color.DarkTurquoise;
            setCountdown(60);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button2.BackColor = Color.DarkTurquoise;
            setCountdown(30);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            manageButtonGroup(ref button1, 300);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button4.BackColor = Color.DarkTurquoise;
            setCountdown(90);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button5.BackColor = Color.DarkTurquoise;
            setCountdown(120);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            clearButtonGroup(); 
            button6.BackColor = Color.DarkTurquoise;
            setCountdown(150);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button7.BackColor = Color.DarkTurquoise;
            setCountdown(180);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button8.BackColor = Color.DarkTurquoise;
            setCountdown(210);                    
        }

        private void button9_Click(object sender, EventArgs e)
        {
            clearButtonGroup();
            button9.BackColor = Color.DarkTurquoise;
            setCountdown(240);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            manageButtonGroup(ref button10,270); 
        }

        private void manageButtonGroup(ref Button btnTimeSelection, int countDownSecs)
        {
            clearButtonGroup();
            btnTimeSelection.BackColor = Color.DarkTurquoise;
            setCountdown(countDownSecs);
        }
    }
}
