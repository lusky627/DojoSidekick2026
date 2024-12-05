using System;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace DojoSidekick
{
    public partial class frmAttendanceEventInput : Form
    {
        public frmAttendanceEventInput()
        {
            InitializeComponent();
        }

        private void tblStudentsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tblStudentsBindingSource.EndEdit();
            //this.tableAdapterManager.UpdateAll(this.dbLebanonDojoDataSet);



        }

        private void frmAttendanceEventInput_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbLebanonDojoDataSet.tblStudents' table. You can move, or remove it, as needed.
            //this.tblStudentsTableAdapter.Fill(this.dbLebanonDojoDataSet.tblStudents);

      
        }

        private void tblStudentsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            this.Validate();
            this.tblStudentsBindingSource.EndEdit();
            //this.tblStudentsTableAdapter.Update()
            //this.tblStudentsTableAdapter.Update(this.tblStudentsDataGridView);           
            //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
        }

        private void tblStudentsDataGridView_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            Console.WriteLine("row validated");
        }

        private void tblStudentsBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void tblStudentsDataGridView_CellStateChanged(object sender, DataGridViewCellStateChangedEventArgs e)
        {
            this.Validate();
            this.tblStudentsBindingSource.EndEdit();
            //this.tableAdapterManager.UpdateAll(this.dbLebanonDojoDataSet);
        }

        private void tblStudentsDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.tblStudentsBindingSource.EndEdit();
            //this.tableAdapterManager.UpdateAll(this.dbLebanonDojoDataSet);
        }

        private void fillBlackBeltsActiveToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                //this.tblStudentsTableAdapter.FillBlackBeltsActive(this.dbLebanonDojoDataSet.tblStudents);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void tblStudentsDataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.bsBlackBeltsOnly.EndEdit();
            
            //this.tableAdapterManager.UpdateAll(this.dbLebanonDojoDataSet);
        }

        private void bsBlackBeltsOnly_CurrentChanged(object sender, EventArgs e)
        {

        }  

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            string sqlText = "UPDATE tblStudents SET KidsClassPresent = 0, AdultClassPresent=0";
            SqlCommand cmd = new SqlCommand(sqlText, appGlobals.currentConnection);
            appGlobals.currentConnection.Open();
            cmd.ExecuteNonQuery();
            appGlobals.currentConnection.Close();
            //this.tblStudentsTableAdapter.Fill(this.dbLebanonDojoDataSet.tblStudents);
        }

        private void btnCreateAttendance_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            appGlobals.currentConnection.Open();
            cmd.Parameters.AddWithValue("?classDate", dtpClassDate.Value);
            cmd.Parameters.AddWithValue("?kidsHrs", txtKidsHrs.Text);
            cmd.Parameters.AddWithValue("?adultHrs", txtAdultHrs.Text);

            cmd.CommandText = "DELETE FROM tblevents WHERE EventDate = ?classDate AND EventCode = 1";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO tblevents (StudentID, EventDate, InstructionHours, EventComments, EventCode) SELECT StudentID, ?classDate as EventDate, ?kidsHrs as InstructionHours, 'Kids Class', 1 FROM tblstudents WHERE (KidsClassPresent = 1)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO tblevents (StudentID, EventDate, InstructionHours, EventComments, EventCode) SELECT StudentID, ?classDate as EventDate, ?adultHrs as InstructionHours, 'Adult Class', 1 FROM tblstudents WHERE (AdultClassPresent = 1)";
            cmd.ExecuteNonQuery();
            appGlobals.currentConnection.Close();

            //tblStudentsTableAdapter.Fill(dbLebanonDojoDataSet.tblStudents);
        }

        private void activeOnlyToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                //this.tblStudentsTableAdapter.ActiveOnly(this.dbLebanonDojoDataSet.tblStudents);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }
    }
}
