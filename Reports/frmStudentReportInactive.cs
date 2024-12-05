using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;


namespace DojoSidekick
{
    public partial class frmStudentReportInactive : Form
    {
        public frmStudentReportInactive()
        {
            InitializeComponent();
        }

        private void frmStudentReport_Load(object sender, EventArgs e)
        {
            
            //this.dtLastClassEntryTableAdapter.Fill(this.dbLebanonDojoDataSet.dtLastClassEntry);            
            //this.dtStudentsWithHoursTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsWithHours);            
            //this.dtStudentsWithMemberTypeTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsWithMemberType);
            //this.dtLastClassEntryTableAdapter1.Fill(this.dbLebanonDojoDataSet.dtLastClassEntry);
            //this.reportViewer1.RefreshReport();
        }

        private void btnActiveStudents_Click(object sender, EventArgs e)
        {
            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("status", "Active");
                        
            //reportViewer1.LocalReport.SetParameters(para);
            //reportViewer1.LocalReport.ReportEmbeddedResource = "DojoSidekick.Reports.rptStudents.rdlc";
            //reportViewer1.LocalReport.ReportPath = "";
            //reportViewer1.Refresh();
        }

        private void btnInactive_Click(object sender, EventArgs e)
        {
            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("status", "Inactive");

            //reportViewer1.LocalReport.SetParameters(para);
            //reportViewer1.LocalReport.ReportEmbeddedResource = "DojoSidekick.Reports.rptStudentsInactive.rdlc";
            //reportViewer1.Refresh();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //reportViewer1.PrintDialog();
        }
    }
}
