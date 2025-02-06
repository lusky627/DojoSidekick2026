using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace DojoSidekick.Forms
{
    public partial class frmWebBrowser : Form

    {
        private WebView2 webView;

        public frmWebBrowser()
        {
            InitializeComponent();
            InitializeWebView();

        }

        private void btnTLD_Click(object sender, EventArgs e)
        {

        }

        private void frmWebBrowser_Load_1(object sender, EventArgs e)
        {
            //webView2_1.NavigateToString("http://www.thelebanondojo.com");

        }

        private async void InitializeWebView()
        {
            webView = new WebView2
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(webView);
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.Navigate("https://docs.google.com/presentation/d/e/2PACX-1vTxTgCPbhiorQcNQQr1AcmYykGoINcPyA0X-CiwSIgrjmHG3RL2BDBRs6Gq80hQmDA0MKdR1-j_OAmT/pub?start=true&loop=true&delayms=3000&slide=id.g2bc582bb28f_0_1145");

            webView.CoreWebView2.NavigationCompleted += async (sender, args) =>
            {
                //string result = await webView.CoreWebView2.ExecuteScriptAsync("document.title");
                //MessageBox.Show($"Page title is: {result}");
            };
        }
    }
}
