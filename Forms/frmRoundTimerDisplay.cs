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
    public partial class frmRoundTimerDisplay : Form
    {
        TimeSpan ts;

        public frmRoundTimerDisplay()
        {
            InitializeComponent();
        }

        private void lblCountdown_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
      
            switch (appGlobals.roundMode)
            {
                case -1:
                    this.BackColor = Color.Black;
                    this.ForeColor = Color.White;
                    lblCountdown.BackColor = Color.Black;
                    lblCountdown.ForeColor = Color.White;
                    lblStatus.BackColor = Color.Black;
                    lblStatus.ForeColor = Color.White;
                   break;
                case 0:
                    this.BackColor = Color.Orange;
                    lblCountdown.BackColor = Color.Orange;
                    lblCountdown.ForeColor = Color.Black;
                    lblStatus.BackColor = Color.Orange;
                    lblStatus.ForeColor = Color.Black;
                    break;
                case 1:
                    this.BackColor = Color.Green;
                    lblCountdown.BackColor = Color.Green;
                    lblCountdown.ForeColor = Color.White;
                    lblStatus.BackColor = Color.Green;
                    lblStatus.ForeColor = Color.White;
                    break;
                case 2:
                    this.BackColor = Color.Red;
                    lblCountdown.BackColor = Color.Red;
                    lblCountdown.ForeColor = Color.White;
                    lblStatus.BackColor = Color.Red;
                    lblStatus.ForeColor = Color.White;
                    break;
                default:
                    this.BackColor = Color.Blue;
                    lblCountdown.BackColor = Color.Blue ;
                    lblCountdown.ForeColor = Color.White;
                    lblStatus.BackColor = Color.Blue;
                    lblStatus.ForeColor = Color.White;
                    break;
            }

            ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = ts.ToString(@"m\:ss");
            lblStatus.Text = appGlobals.roundStatus;
            lblRoundMode.Text = appGlobals.roundMode.ToString();
        }
    }
}
