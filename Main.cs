using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;



namespace DojoSidekick
{
    public partial class Main : Form
    {
        bool dskConfigWriteActive = false;

        //public string webConnString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dbLebanonDojoConnectionStringLocal"].ConnectionString;
        public string localConnString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dojoSidekickConnectionString"].ConnectionString;
        
        public Main()
        {
            InitializeComponent();
            appGlobals.currentConnection.Close();
            
            //appGlobals.currentConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dbLebanonDojoConnectionStringLocal"].ConnectionString;
            appGlobals.currentConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dojoSidekickConnectionString"].ConnectionString; 
            appGlobals.localConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dojoSidekickConnectionString"].ConnectionString;
           
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (Screen.PrimaryScreen.Bounds.Width > 1600)
            {
                Form students3 = new Forms.frmStudents3();
                students3.ShowDialog();
                this.Close();

            }
            else
            {
                Form students3_small = new Forms.frmStudents3_small();
                students3_small.ShowDialog();
                this.Close();
            }
        }
        private void Main_Load(object sender, EventArgs e)
        {
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                //AssemblyConfiguration("8-23-2019")
            lblVersion.Text = String.Format("Software Version: {0}", version);

        }        
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (Screen.PrimaryScreen.Bounds.Width > 1600)
                
            {
                Form frmSignin = new frmSignIn2();
                frmSignin.ShowDialog();
                this.Close();
            }
            else
            {
                Form frmSignin = new frmSignIn2_small();
                frmSignin.ShowDialog();
                this.Close();
            }

        }

        

        private void btnAttendanceInput_Click(object sender, EventArgs e)
        {
            Form frmAttendanceInput = new frmAttendanceEventInput();
            frmAttendanceInput.Show();
        }

        private void btnStudentDetailReport_Click(object sender, EventArgs e)
        {
            Form frmStudentDetails = new frmStudentDetails();
            frmStudentDetails.Show();
        }

        private void rbLocalConn_CheckedChanged(object sender, EventArgs e)
        {
            appGlobals.currentConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dbLebanonDojoConnectionStringLocal"].ConnectionString;
            txtConnectionString.Text = appGlobals.currentConnection.ConnectionString;
        }

        private void rbRemoteConn_CheckedChanged(object sender, EventArgs e)
        {
            appGlobals.currentConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dbLebanonDojoConnectionStringRemote"].ConnectionString;
            txtConnectionString.Text = appGlobals.currentConnection.ConnectionString;
        }

        private void btnActiveStudents_Click(object sender, EventArgs e)
        {

            Form frmReports = new frmReports();
            frmReports.ShowDialog();
            this.Close();
        }

        private void btnInactiveStudents_Click(object sender, EventArgs e)
        {
            Form frmStudentReportInactive = new frmStudentReportInactive();
            frmStudentReportInactive.Show();
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            Form frmSetup = new frmSetup();
            frmSetup.Show();

        }

        private void btnClassHistory_Click(object sender, EventArgs e)
        {
            Form frmStudentReview = new frmStudentReview();
            frmStudentReview.Show();
                   
        }

        private void btnPrintPDFs_Click(object sender, EventArgs e)
        {
            Form frmPrintPDFs = new frmPrintPDFs();

            frmPrintPDFs.ShowDialog();
            
            
        }



        private void btnAttendanceRanking_Click(object sender, EventArgs e)
        {
            Form frmAttendanceRanking = new frmAttendanceRankings();
            frmAttendanceRanking.Show();
        }

       

        private void btnStudents2_Click(object sender, EventArgs e)
        {
            Form students2 = new Forms.frmStudents3_small();
            students2.Show();
        }

        private void btnRank_Click(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
    }
}