namespace DojoSidekick.Forms
{
    partial class frmWebBrowser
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
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.wvBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.wvBrowser)).BeginInit();
            this.SuspendLayout();
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 0);
            this.webBrowser1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(30, 31);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.ScriptErrorsSuppressed = true;
            this.webBrowser1.Size = new System.Drawing.Size(1524, 900);
            this.webBrowser1.TabIndex = 0;
            this.webBrowser1.Url = new System.Uri("https://docs.google.com/presentation/d/e/2PACX-1vTxTgCPbhiorQcNQQr1AcmYykGoINcPyA" +
        "0X-CiwSIgrjmHG3RL2BDBRs6Gq80hQmDA0MKdR1-j_OAmT/pub?start=true&loop=true&delayms=" +
        "3000&slide=id.g325977a15f7_0_15", System.UriKind.Absolute);
            // 
            // wvBrowser
            // 
            this.wvBrowser.AllowExternalDrop = true;
            this.wvBrowser.CreationProperties = null;
            this.wvBrowser.DefaultBackgroundColor = System.Drawing.Color.White;
            this.wvBrowser.Location = new System.Drawing.Point(0, 0);
            this.wvBrowser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.wvBrowser.Name = "wvBrowser";
            this.wvBrowser.Size = new System.Drawing.Size(1482, 829);
            this.wvBrowser.TabIndex = 1;
            this.wvBrowser.ZoomFactor = 1D;
            // 
            // frmWebBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1524, 900);
            this.Controls.Add(this.wvBrowser);
            this.Controls.Add(this.webBrowser1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmWebBrowser";
            this.Text = "webBrowser";
            ((System.ComponentModel.ISupportInitialize)(this.wvBrowser)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.WebBrowser webBrowser1;
        private Microsoft.Web.WebView2.WinForms.WebView2 wvBrowser;
    }
}