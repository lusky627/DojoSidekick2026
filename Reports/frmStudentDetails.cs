using System;
using System.Windows.Forms;

using System.Data.SqlClient;


namespace DojoSidekick
{
    public partial class frmStudentDetails : Form
    {
        public frmStudentDetails()
        {
            InitializeComponent();
        }

        public void frmStudentDetails_ShowSingle(string strStudentUID)
        {
            txtStudentID.Text = strStudentUID;
            this.ShowDialog();

        }
        private void frmStudentDetails_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DojoSidekickData.tblstudents' table. You can move, or remove it, as needed.
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);
            // TODO: This line of code loads data into the 'DojoSidekickData.tblEvents' table. You can move, or remove it, as needed.
            this.tblEventsTableAdapter.Fill(this.DojoSidekickData.tblEvents);
            if (txtStudentID.Text != "")
            {   
                                
                string strStudentUID = txtStudentID.Text;
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                appGlobals.currentConnection.Open();
                cmd.CommandText = "SELECT* from vwstudentstatus where studentUID = @studentUID";
                cmd.Parameters.AddWithValue("@studentUID", strStudentUID);
                
                SqlDataReader rdr = cmd.ExecuteReader();
                System.Data.DataSet ds = new System.Data.DataSet();
                //dbLebanonDojoDataSet.dtStudentsWithHoursDataTable dataTable = new dbLebanonDojoDataSet.dtStudentsWithHoursDataTable();                
                System.Data.DataTable dataTable = new System.Data.DataTable();
                dataTable.Load(rdr);
                ds.Tables.Add(dataTable);
                

                //this.reportViewer1.Reset();
                //this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                ////this.reportViewer1.LocalReport.ReportPath = "rptStudentDetails.rdlc";
                //this.reportViewer1.LocalReport.ReportEmbeddedResource = "DojoSidekick.Reports.rptStudentDetails.rdlc";
                //ReportDataSource mainReportDataSource = new ReportDataSource();
                //mainReportDataSource.Name = "dsStudentDetails";
                //mainReportDataSource.Value = ds.Tables[0];
                //this.reportViewer1.LocalReport.DataSources.Add(mainReportDataSource);

                //ReportDataSource eventsDataSource = new ReportDataSource();
                //eventsDataSource.Name = "dsEvents";
                //eventsDataSource.Value = new System.Data.DataTable();
                //this.reportViewer1.LocalReport.DataSources.Add(eventsDataSource);

                //this.reportViewer1.RefreshReport();
                //this.dtStudentsWithHoursTableAdapter.FillByStudentUID(dataTable, strStudentUID);
                rdr.Close();

                appGlobals.currentConnection.Close();

                //this.vwhoursanalysisTableAdapter.Fill(this.dbLebanonDojoDataSet.vwhoursanalysis);
                
                //this.vwhoursanalysisBindingSource.DataSource = this.vwhoursanalysisTableAdapter;
                //this.reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SubreportProcessingEventHandler);
                
            }
            else
            {
                
                //this.vwhoursanalysisTableAdapter.Fill(this.dbLebanonDojoDataSet.vwhoursanalysis);
                //this.dtStudentsWithHoursTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsWithHours);
                //this.reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SubreportProcessingEventHandler);
            }

            //this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

    

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //reportViewer1.PrintDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
