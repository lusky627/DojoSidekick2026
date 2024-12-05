namespace DojoSidekick
{
    partial class subReportTest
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            //this.reportViewer1*/ = new Microsoft.Reporting.WinForms.ReportViewer();
           // this.dbLebanonDojoDataSet = new DojoSidekick.dbLebanonDojoDataSet();
            this.vwattendanceanalysispercentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            //this.vwattendanceanalysispercentTableAdapter = new DojoSidekick.dbLebanonDojoDataSetTableAdapters.vwattendanceanalysispercentTableAdapter();
           // ((System.ComponentModel.ISupportInitialize)(this.dbLebanonDojoDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwattendanceanalysispercentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "vwattendanceanalysispercent";
            reportDataSource1.Value = this.vwattendanceanalysispercentBindingSource;
            //this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            //this.reportViewer1.LocalReport.ReportEmbeddedResource = "DojoSidekick.Reports.rptSubReport.rdlc";
            //this.reportViewer1.Location = new System.Drawing.Point(52, 58);
            //this.reportViewer1.Name = "reportViewer1";
            //this.reportViewer1.Size = new System.Drawing.Size(958, 450);
            //this.reportViewer1.TabIndex = 0;
            // 
            // dbLebanonDojoDataSet
            // 
            ///this.dbLebanonDojoDataSet.DataSetName = "dbLebanonDojoDataSet";
           // this.dbLebanonDojoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vwattendanceanalysispercentBindingSource
            // 
            this.vwattendanceanalysispercentBindingSource.DataMember = "vwattendanceanalysispercent";
            //this.vwattendanceanalysispercentBindingSource.DataSource = this.dbLebanonDojoDataSet;
            // 
            // vwattendanceanalysispercentTableAdapter
            // 
            //this.vwattendanceanalysispercentTableAdapter.ClearBeforeFill = true;
            // 
            // subReportTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 554);            
            this.Name = "subReportTest";
            this.Text = "subReportTest";
            this.Load += new System.EventHandler(this.subReportTest_Load);
            //((System.ComponentModel.ISupportInitialize)(this.dbLebanonDojoDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwattendanceanalysispercentBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

       // private dbLebanonDojoDataSet dbLebanonDojoDataSet;
        private System.Windows.Forms.BindingSource vwattendanceanalysispercentBindingSource;
       // private dbLebanonDojoDataSetTableAdapters.vwattendanceanalysispercentTableAdapter vwattendanceanalysispercentTableAdapter;
    }
}