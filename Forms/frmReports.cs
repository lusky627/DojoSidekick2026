using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DojoSidekick
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
        }

        private void btnActiveStudents_Click(object sender, EventArgs e)
        {
            
            Form frmStudentReport = new frmStudentReport();
            frmStudentReport.Show();

        }

        private void btnInactiveStudents_Click(object sender, EventArgs e)
        {
            Form frmStudentReportInactive = new frmStudentReportInactive();
            frmStudentReportInactive.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnStudentDetailReport_Click(object sender, EventArgs e)
        {
            Form frmStudentDetails = new frmStudentDetails();
            frmStudentDetails.Show();
        }

        private void btnActiveStudents_Click_1(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            
            cmd.CommandText = "exec procupdateattendance";
            cmd.ExecuteNonQuery();
            appGlobals.currentConnection.Close();

            Form studentReport = new frmStudentReport();
            studentReport.ShowDialog();
            this.Close();

                       
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Form frmMain = new Main();
            frmMain.ShowDialog();
            this.Close();
        }

        private void btnInactiveStudents_Click_1(object sender, EventArgs e)
        {
            Form frmStudentReportInactive = new frmStudentReportInactive();
            frmStudentReportInactive.Show();
        }

        private void btnActiveByAge_Click(object sender, EventArgs e)
        {
            //Form frmStudentReportByAge = new frmStudentReportByAge();
            //frmStudentReportByAge.Show();
        }
    }
}
