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
                   break;
                case 0:
                    this.BackColor = Color.Red;
                    break;
                case 1:
                    this.BackColor = Color.Green;
                    break;
                case 2:
                    this.BackColor = Color.Red;
                    break;
                default:
                    this.BackColor = Color.Blue;
                    break;
            }

            ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = ts.ToString(@"m\:ss");
            lblStatus.Text = appGlobals.roundStatus;
            lblRoundMode.Text = appGlobals.roundMode.ToString();
        }
    }
}
