using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DojoSidekick.Forms
{
    public partial class frmRoundTimerDisplay_small : Form
    {
        TimeSpan ts;

        public frmRoundTimerDisplay_small()
        {
            InitializeComponent();
        }

        private void lblCountdown_Click(object sender, EventArgs e)
        {

        }

        private void setControlColors(Color foreGround, Color backGround)
        {
            this.BackColor            = backGround;
            this.ForeColor            = foreGround;
            lblCountdown.BackColor    = backGround;
            lblCountdown.ForeColor    = foreGround;
            lblStatus.BackColor       = backGround;
            lblStatus.ForeColor       = foreGround;
            txtRoundCounter.BackColor = backGround;
            txtRoundCounter.ForeColor = foreGround;
            txtRoundData.BackColor    = backGround;
            txtRoundData.ForeColor    = foreGround;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            txtRoundData.Text = TimeSpan.FromSeconds(appGlobals.countdownReset).ToString(@"m\:ss") + " / " + TimeSpan.FromSeconds(appGlobals.restSecs).ToString(@"m\:ss") + " rest";
            
            if (appGlobals.roundMaxCount > 0)    // counting down
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString() + " of " + appGlobals.roundMaxCount.ToString();
            else
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString();

            switch (appGlobals.roundMode)
            {
                case -1:
                    setControlColors(Color.White, Color.Black);
                   break;
                case 0:
                    setControlColors(Color.Black, Color.Orange);
                    break;
                case 1:
                    setControlColors(Color.White, Color.Green);
                    break;
                case 2:
                    setControlColors(Color.White, Color.Red);
                    break;
                case 3:
                    setControlColors(Color.White, Color.Green);
                    break;
                default:
                    setControlColors(Color.White, Color.Blue);
                    break;
            }

            ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = ts.ToString(@"m\:ss");
            lblStatus.Text    = appGlobals.roundStatus;
            lblRoundMode.Text = appGlobals.roundMode.ToString();
        }

        private void frmRoundTimerDisplay_small_Load(object sender, EventArgs e)
        {

        }
    }
}
