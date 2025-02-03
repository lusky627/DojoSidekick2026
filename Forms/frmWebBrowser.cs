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
    public partial class frmWebBrowser : Form
    {
        public frmWebBrowser()
        {
            InitializeComponent();

        }

            private void btnTLD_Click(object sender, EventArgs e)
        {

        }

        private void frmWebBrowser_Load_1(object sender, EventArgs e)
        {
            webView2_1.NavigateToString("http://www.thelebanondojo.com");

        }
    }
}
