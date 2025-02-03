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
            this.webView2_1 = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webView2_1)).BeginInit();
            this.SuspendLayout();
            // 
            // webView2_1
            // 
            this.webView2_1.AllowExternalDrop = true;
            this.webView2_1.CreationProperties = null;
            this.webView2_1.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView2_1.Location = new System.Drawing.Point(12, 25);
            this.webView2_1.Name = "webView2_1";
            this.webView2_1.Size = new System.Drawing.Size(999, 508);
            this.webView2_1.TabIndex = 0;
            this.webView2_1.ZoomFactor = 1D;
            // 
            // frmWebBrowser
            // 
            this.ClientSize = new System.Drawing.Size(1023, 535);
            this.Controls.Add(this.webView2_1);
            this.Name = "frmWebBrowser";
            this.Load += new System.EventHandler(this.frmWebBrowser_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.webView2_1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private System.Windows.Forms.Button btnTLD;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView2_1;
    }
}