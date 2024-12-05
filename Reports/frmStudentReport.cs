using Microsoft.Reporting.WinForms;
using Microsoft.ReportingServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DojoSidekick
{
    public partial class frmStudentReport : Form
    {
        public frmStudentReport()
        {
            InitializeComponent();
        }

        private void frmStudentReport_Load(object sender, EventArgs e)
        {
            this.tblStudentsWithMemberTypesTableAdapter1.Fill(this.dojoSidekickData1.tblStudentsWithMemberTypes);
            var reportDataSource1 = new ReportDataSource("dsStudents", this.tblStudentsWithMemberTypesBindingSource);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            //this.reportViewer1.LocalReport.ReportPath = "reports/rptStudents.rdlc";

            string dojoName = Functions.getSetupParameter("dojoName", "string");
            ReportParameter[] parms = new ReportParameter[1];
            
            parms[0] = new ReportParameter("dojoName", dojoName, false);

            reportViewer1.LocalReport.SetParameters(parms);

            this.reportViewer1.RefreshReport();
            getEmailDistribution();

        }

        private void getEmailDistribution ()
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            else
            {
                appGlobals.currentConnection.Close();
                appGlobals.currentConnection.Open();
            }
            cmd.CommandText = @"SELECT setupValueString 
                            FROM  tblSetup
                            WHERE setupParameter = 'emailDistribution'";

            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
            {
                txtDistribution.Text = rdr["setupValueString"].ToString();
            }
            rdr.Close();
            cmd.Dispose();
        }
        private void btnPrint_MouseClick(object sender, MouseEventArgs e)
        {
            this.reportViewer1.PrintDialog();
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            string dateTimeString = DateTime.Now.ToString("MM-d-yyyy_hh-mm-ss");

            string attachmentFileName = "c:\\temp\\StudentStatusReport_" + dateTimeString + ".pdf";
            SavePDF(this.reportViewer1, attachmentFileName);
            Functions.sendGmail_WithAttachment(attachmentFileName,txtDistribution.Text);
            MessageBox.Show("Email Successfully Sent.");
        }

        public void SavePDF(ReportViewer viewer, string savePath)

        {
            byte[] Bytes = viewer.LocalReport.Render(format: "PDF", deviceInfo: "");

            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            {
                stream.Write(Bytes, 0, Bytes.Length);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Form frmMain = new Main();
            frmMain.ShowDialog();
            this.Close();

        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveDefaultEmail_Click(object sender, EventArgs e)
        {
            string distributionString = txtDistribution.Text;
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            if (appGlobals.currentConnection.State == ConnectionState.Open)
                appGlobals.currentConnection.Close();
            appGlobals.currentConnection.Open();

            cmd.CommandText = "UPDATE tblSetup SET setupValueString = @distribution WHERE setupParameter = 'emailDistribution'";
            cmd.Parameters.AddWithValue("@distribution", txtDistribution.Text);
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Close();
            
            appGlobals.currentConnection.Close();

        }
    }
}
