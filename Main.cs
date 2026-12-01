using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Drawing;
using System.Windows.Forms;



namespace DojoSidekick
{
    public partial class Main : Form
    {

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
           
            Forms.frmStudents3_small studentForm = new Forms.frmStudents3_small();
            studentForm.ShowDialog(null, "Main");
        }
        private void Main_Load(object sender, EventArgs e)
        {
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            lblVersion.Text = String.Format("Software Version: {0}", version);

            Functions.loadSetupGlobals();
            // Determine zoom scale percent (used in timer display)

            float dpi;
            using (Graphics g = this.CreateGraphics())
            {
                dpi = g.DpiX;
            }

            float scalePercent = (dpi / 96f) * 100;
            appGlobals.displayZoomFactor = scalePercent;

        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            
            if (Screen.PrimaryScreen.Bounds.Width > 1700)
                
            {
                Form frmSignin = new frmSignIn2();
                frmSignin.ShowDialog();
            }
            else
            {
                Form frmSignin = new frmSignIn2_small();
                frmSignin.ShowDialog();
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
        }

        private void btnInactiveStudents_Click(object sender, EventArgs e)
        {
            Form frmStudentReportInactive = new frmStudentReportInactive();
            frmStudentReportInactive.Show();
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            //Form frmSetup = new frmSetup();
            //frmSetup.ShowDialog();
            Functions.navigateForm("Setup");
            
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