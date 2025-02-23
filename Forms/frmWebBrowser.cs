using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using System.Data.SqlClient;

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

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            cmd.CommandText = "SELECT TOP 1 slideshowURL FROM tblSetup";
            SqlDataReader rdr = cmd.ExecuteReader();
            string slideshowURL = "https://thelebanondojo.com";

            if (rdr.Read())
            {
                slideshowURL = rdr["slideshowURL"].ToString();                
            }

            rdr.Close();
            cmd.Dispose();
            appGlobals.currentConnection.Close();


            Controls.Add(webView);
            await webView.EnsureCoreWebView2Async(null);
            //webView.CoreWebView2.Navigate("https://docs.google.com/presentation/d/e/2PACX-1vTxTgCPbhiorQcNQQr1AcmYykGoINcPyA0X-CiwSIgrjmHG3RL2BDBRs6Gq80hQmDA0MKdR1-j_OAmT/pub?start=true&loop=true&delayms=3000&slide=id.g2bc582bb28f_0_1145");
            webView.CoreWebView2.Navigate(appGlobals.slideshowURL);

            webView.CoreWebView2.NavigationCompleted += async (sender, args) =>
            {
                string result = await webView.CoreWebView2.ExecuteScriptAsync("document.title");
                Console.WriteLine($"Page title is: {result}");
            };
        }
    }
}
