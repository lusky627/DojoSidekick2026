using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;
using DojoSidekick.Forms;
using System.Runtime.InteropServices;
using System.Media;

namespace DojoSidekick
{
    public partial class frmSignIn2 : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        
        public SoundPlayer roundChimePlayer = new SoundPlayer();
        public SoundPlayer restChimePlayer  = new SoundPlayer();
        public string roundChimeLocation    = "";
        public string restChimeLocation     = "";
        public string appPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData); 
        public TimeSpan ts;



        public frmSignIn2()
        {
            InitializeComponent();
        }

        private void frmSignin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DojoSidekickData.tblStudentsWithMemberTypes' table. You can move, or remove it, as needed.
            this.tblStudentsWithMemberTypesTableAdapter.Fill(this.DojoSidekickData.tblStudentsWithMemberTypes);

            dgInstructors.AutoGenerateColumns = false;
            dgStudents.AutoGenerateColumns = false;
            dgVisitors.AutoGenerateColumns = false;


            refreshTables();
            LoadLists(0,0);
            txtStudentName.Text = "Select Student";
            studentIDTextBox.Text = "";
            
 
            picAdultCheck.Image = Properties.Resources.martial_arts_2;
            picKidsCheck.Image  = Properties.Resources.martial_arts_2;

            HideShowControls(false);
            dtpCurrentDate.Value = DateTime.Now;
            ckbxAutoClearInactiveStudents.Checked = true;
        
            ToolTip toolTip1 = new ToolTip();
            toolTip1.SetToolTip(this.pnlStudent.Controls["txtNextPmtPanel"], "Next Payment Due Date");
            lblAdultPct.Visible = false;
            lblKidsPct.Visible = false;

            lstRest.SelectedIndex = 0;
            lstTime.SelectedIndex = 3;
            appGlobals.roundMode = -2;
            appGlobals.roundStatus = "Ready";
            appGlobals.roundCount = 1;
            appGlobals.roundMaxCount = 0;
        }

        public void loadSounds()
        {
            //SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            //if (appGlobals.currentConnection.State == ConnectionState.Closed)
            //    appGlobals.currentConnection.Open();

            //cmd.CommandText = "SELECT TOP 1 roundChime, restChime FROM tblSetup";

            //SqlDataReader rdr = cmd.ExecuteReader();
            //if (rdr.Read())
            //{
            //    roundChimeLocation = rdr["roundChime"].ToString();
            //    restChimeLocation  = rdr["restChime"].ToString();
            //}
            //else

            roundChimeLocation = "C:\\Windows\\Media\\chimes.wav";
            restChimeLocation = "C:\\Windows\\Media\\chimes.wav";
            
            
            //appGlobals.currentConnection.Close();
            //roundChimePlayer.SoundLocation = roundChimeLocation;

            roundChimePlayer.Stream = Properties.Resources._3BellDing;
            
            //restChimePlayer.SoundLocation = restChimeLocation;
            //restChimePlayer.LoadAsync();
         
        }
        public void refreshTables()
        {

            this.tblRankTableAdapter.Fill(this.DojoSidekickData.tblRank);
            
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            
            // Populate Students
            string sqlText = "SELECT * FROM tblStudents";
            SqlDataAdapter studentsTableAdapter = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            
            DataTable studentsTable = new DataTable();
            studentsTableAdapter.Fill(studentsTable);
            tblStudentsBindingSource.DataSource = studentsTable;

            DateTime selectedDate = this.dtpCurrentDate.Value;
            int selectedWeekday = (int)selectedDate.DayOfWeek;
            lblCurrentWeekday.Text = selectedWeekday.ToString();


            //// Populate Classes
            //sqlText = "SELECT classID, classSessionTitle FROM tblClassSetup where classWeekday = @selectedWeekday";            
            //SqlDataAdapter classesTableAdapter = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            //DataTable classesDataTable = new DataTable();
            //classesTableAdapter.SelectCommand.Parameters.AddWithValue("@selectedWeekday", selectedWeekday);
            //classesTableAdapter.Fill(classesDataTable);
            //dgClassesToday.DataSource = classesDataTable;


            appGlobals.currentConnection.Close();

        }
        public void LoadLists(int listSelect, int intSelectedRow)
        {
            // Load Instructor and Student List

            appGlobals.currentConnection.Open();

            // Instructor
            string sqlText = "SELECT fullName, KidsClassPresent, AdultClassPresent, StudentID, StudentUID, MemberType FROM vwstudentskidsadultclass WHERE MemberType <> 5 and MemberType <> 6 and Status = 'Active' ORDER BY FullName";
            SqlDataAdapter da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgInstructors.DataSource = tbl;


            // Student
            sqlText = "SELECT fullName, KidsClassPresent, AdultClassPresent, StudentID, StudentUID, MemberType FROM vwstudentskidsadultclass WHERE MemberType = 5 and Status = 'Active' ORDER BY FullName";
            SqlDataAdapter da2 = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl2 = new DataTable();
            da2.Fill(tbl2);
            dgStudents.DataSource = tbl2;

            //
            sqlText = "SELECT fullName, KidsClassPresent, AdultClassPresent, StudentID, StudentUID FROM vwstudentskidsadultclass WHERE MemberType = 6 and Status = 'Active' ORDER BY FullName";
            SqlDataAdapter da3 = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl3 = new DataTable();
            da3.Fill(tbl3);
            dgVisitors.DataSource = tbl3;

            if (listSelect == -1)
            {
                dgInstructors.ClearSelection();
                dgStudents.ClearSelection();
                dgVisitors.ClearSelection();
            }
            appGlobals.currentConnection.Close();

      
        }
        private void HideShowControls(bool hideshow)
        {
            picKidsCheck.Visible = hideshow;
            picAdultCheck.Visible = hideshow;

            picKidsX.Visible = hideshow;
            picAdultX.Visible = hideshow;

            pnlStudent.Visible = hideshow;

            lblClass.Visible = hideshow;

        }
        private void btnExit_Click(object sender, EventArgs e)
        {

            this.Close();
        }
        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpCurrentDate.Value = DateTime.Now;

        }     
        private void dgInstructors_SelectionChanged(object sender, EventArgs e)
        {
            dgStudents.ClearSelection();
            dgVisitors.ClearSelection();


            if (dgInstructors.SelectedRows.Count > 0)
            {
                txtStudentName.Text   = dgInstructors.SelectedRows[0].Cells["InstructorFullNameColumn"].Value.ToString();
                studentIDTextBox.Text = dgInstructors.SelectedRows[0].Cells["InstructorStudentIDColumn"].Value.ToString();
                string instructorType = dgInstructors.SelectedRows[0].Cells["MemberType"].Value.ToString();

                tblStudentsBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;
                //vwhoursanalysisBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;

                // We display the kids or adult column based on the selection in the current row cell for Kids / Adult
                if (dgInstructors.SelectedRows[0].Cells["InstructorKidsColumn"].Value.ToString() == "True")
                {
                    picKidsX.Visible = false;
                    picKidsCheck.Visible = true;
                }
                else
                {
                    picKidsX.Visible = true;
                    picKidsCheck.Visible = false;
                }

                if (dgInstructors.SelectedRows[0].Cells["InstructorAdultColumn"].Value.ToString() == "True")
                {
                    picAdultX.Visible = false;
                    picAdultCheck.Visible = true;
                }
                else
                {
                    picAdultX.Visible = true;
                    picAdultCheck.Visible = false;
                }
                lblClass.Visible = true;
                pnlStudent.Visible = true;
               
                if (currentRankTextBox.Text != "")
                {

                    // Get Rank Color

                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                    if (appGlobals.currentConnection.State == ConnectionState.Closed)
                        appGlobals.currentConnection.Open();

                    cmd.CommandText = "SELECT rankDescription, backColor, foreColor FROM tblRank WHERE kyuRank = @kyuRank;";
                    cmd.Parameters.AddWithValue("@kyuRank", currentRankTextBox.Text);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    rdr.Read();
                    string foreColor = rdr["foreColor"].ToString();
                    string backColor = rdr["backColor"].ToString();
                    string rankDescription = rdr["rankDescription"].ToString();

                    appGlobals.currentConnection.Close();

                    txtStudentName.BackColor = ColorTranslator.FromHtml(backColor);
                    txtStudentName.ForeColor = ColorTranslator.FromHtml(foreColor);
                }
                else
                {
                    txtStudentName.BackColor = ColorTranslator.FromHtml("#ffffff");
                    txtStudentName.ForeColor = ColorTranslator.FromHtml("#000000");
                }

                if (instructorType == "1" || instructorType == "2")
                if(studentIDTextBox.Text == "52")
                {

                    checkPmtDate();
                }

                //updateAttendance();
            }
        }
        private void dgStudents_SelectionChanged(object sender, EventArgs e)
        {
            dgInstructors.ClearSelection();
            dgVisitors.ClearSelection();


            if (dgStudents.SelectedRows.Count > 0)
            {
                txtStudentName.Text = dgStudents.SelectedRows[0].Cells["StudentFullNameColumn"].Value.ToString();
                studentIDTextBox.Text = dgStudents.SelectedRows[0].Cells["StudentStudentIDColumn"].Value.ToString();
                tblStudentsBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;

                //vwhoursanalysisBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;

                if (dgStudents.SelectedRows[0].Cells["StudentKidsColumn"].Value.ToString() == "True")
                {
                    picKidsX.Visible = false;
                    picKidsCheck.Visible = true;
                }
                else
                {
                    picKidsX.Visible = true;
                    picKidsCheck.Visible = false;
                }

                if (dgStudents.SelectedRows[0].Cells["StudentAdultColumn"].Value.ToString() == "True")
                {
                    picAdultX.Visible = false;
                    picAdultCheck.Visible = true;
                }
                else
                {
                    picAdultX.Visible = true;
                    picAdultCheck.Visible = false;
                }
                lblClass.Visible = true;
                pnlStudent.Visible = true;
                //txtNextPmtPanel.Visible = true;
                //checkPmtDate();

 
                if (currentRankTextBox.Text != "")
                {
                    // Get Rank Color

                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                    if (appGlobals.currentConnection.State == ConnectionState.Closed)
                        appGlobals.currentConnection.Open();
                    
                    cmd.Dispose();
                    cmd.CommandText = "SELECT rankDescription, backColor, foreColor FROM tblRank WHERE kyuRank = @kyuRank";
                    cmd.Parameters.AddWithValue("@kyuRank", currentRankTextBox.Text);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    rdr.Read();
                    string foreColor = rdr["foreColor"].ToString();
                    string backColor = rdr["backColor"].ToString();
                    string rankDescription = rdr["rankDescription"].ToString();
                    rdr.Close();

                    appGlobals.currentConnection.Close();

                    txtStudentName.BackColor = ColorTranslator.FromHtml(backColor);
                    txtStudentName.ForeColor = ColorTranslator.FromHtml(foreColor);
                }
                else
                {
                    txtStudentName.BackColor = ColorTranslator.FromHtml("#ffffff");
                    txtStudentName.ForeColor = ColorTranslator.FromHtml("#000000");
                }
                //updateAttendance();
            }
                
                


        }
        private void checkPmtDate()
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            
            string sqlText = "select studentID,firstname,lastname,comments,monthlydues,nextpaymentdue, datediff(DAY,getdate(),NextPaymentDue) as daysUntilDue  from tblstudents where datediff(DAY,getdate(),NextPaymentDue)<30 and datediff(DAY,getdate(),NextPaymentDue) >0";
            SqlDataAdapter da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgPrepay.AutoGenerateColumns = false;
            dgPrepay.Columns.Add("firstname", "First Name");
            dgPrepay.Columns.Add("lastname", "Last Name");
            dgPrepay.Columns.Add("comments", "Comment");
            dgPrepay.Columns.Add("monthlydues", "Prepay Amt");
            dgPrepay.Columns.Add("nextPaymentDue", "Next Due");
            dgPrepay.Columns.Add("daysUntilDue", "Days Until Due");

            dgPrepay.Columns["firstname"].Width = 200;
            dgPrepay.Columns["lastname"].Width = 200;
            dgPrepay.Columns["comments"].Width = 300;
            dgPrepay.Columns["monthlydues"].Width = 100;
            dgPrepay.Columns["nextPaymentDue"].Width = 200;
            dgPrepay.Columns["daysUntilDue"].Width = 100;
            dgPrepay.Columns[0].DataPropertyName = "firstname";
            dgPrepay.Columns[1].DataPropertyName = "lastname";
            dgPrepay.Columns[2].DataPropertyName = "comments";
            dgPrepay.Columns[3].DataPropertyName = "monthlydues";
            dgPrepay.Columns[4].DataPropertyName = "nextPaymentDue";
            dgPrepay.Columns[5].DataPropertyName = "daysUntilDue";

            //rdr.Read();
            if (tbl.Rows.Count > 0)
            {
                dgPrepay.DataSource = tbl;
                
                dgPrepay.Refresh();
                pnlPrepay.Visible = true;                
            }

            
            appGlobals.currentConnection.Close();

        }
        private void dgVisitors_SelectionChanged(object sender, EventArgs e)
        {
            dgInstructors.ClearSelection();
            dgStudents.ClearSelection();

            try
            {

                if (dgVisitors.SelectedRows.Count > 0)
                {
                    txtStudentName.Text = dgVisitors.SelectedRows[0].Cells["VisitorFullNameColumn"].Value.ToString();
                    studentIDTextBox.Text = dgVisitors.SelectedRows[0].Cells["VisitorStudentIDColumn"].Value.ToString();
                    tblStudentsBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;
                    //vwhoursanalysisBindingSource.Filter = "StudentID = " + studentIDTextBox.Text;

                    if (dgVisitors.SelectedRows[0].Cells["VisitorKidsColumn"].Value.ToString() == "True")
                    {
                        picKidsX.Visible = false;
                        picKidsCheck.Visible = true;
                    }
                    else
                    {
                        picKidsX.Visible = true;
                        picKidsCheck.Visible = false;
                    }

                    if (dgVisitors.SelectedRows[0].Cells["VisitorAdultColumn"].Value.ToString() == "True")
                    {
                        picAdultX.Visible = false;
                        picAdultCheck.Visible = true;
                    }
                    else
                    {
                        picAdultX.Visible = true;
                        picAdultCheck.Visible = false;
                    }
                    lblClass.Visible = true;
                    pnlStudent.Visible = true;

                    // Get Rank Color

                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                    if (appGlobals.currentConnection.State == ConnectionState.Closed)
                        appGlobals.currentConnection.Open();
                    cmd.CommandText = "SELECT rankDescription, backColor, foreColor FROM tblRank WHERE kyuRank = @kyuRank";
                    cmd.Parameters.AddWithValue("@kyuRank", currentRankTextBox.Text);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    rdr.Read();
                    string foreColor = rdr["foreColor"].ToString();
                    string backColor = rdr["backColor"].ToString();
                    string rankDescription = rdr["rankDescription"].ToString();

                    appGlobals.currentConnection.Close();

                    if (currentRankTextBox.Text != "")
                    {
                        txtStudentName.BackColor = ColorTranslator.FromHtml(backColor);
                        txtStudentName.ForeColor = ColorTranslator.FromHtml(foreColor);
                    }
                    else
                    {
                        txtStudentName.BackColor = ColorTranslator.FromHtml("#ffffff");
                        txtStudentName.ForeColor = ColorTranslator.FromHtml("#000000");
                    }
                }
            }

            catch (Exception e2)
            {
                Console.WriteLine(e2.ToString());
                //MessageBox.Show(e2.ToString());
            }   
                
        }

        private void updateStudentStatus(string ClassToUpdate, bool PresentStatus, int studentID)
        {
            
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            cmd.Parameters.AddWithValue("@classDate", dtpCurrentDate.Value.ToShortDateString());
            cmd.Parameters.AddWithValue("@kidsHrs", txtKidsHrs.Text);
            cmd.Parameters.AddWithValue("@adultHrs", txtAdultHrs.Text);
            cmd.Parameters.AddWithValue("@PresentStatus",  PresentStatus);
            cmd.Parameters.AddWithValue("@StudentUID",  txtStudentUID.Text);

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            // If studentID is supplied, then we update the tblStudents table before refreshing data
            if (studentID > 0)
            {
                if (ClassToUpdate == "Kids")
                {
                    cmd.CommandText = "UPDATE tblStudents SET KidsClassPresent = @PresentStatus WHERE StudentUID = @StudentUID";
                }
                else
                {
                    cmd.CommandText = "UPDATE tblStudents SET AdultClassPresent = @PresentStatus WHERE StudentUID = @StudentUID";
                }
                
                cmd.ExecuteNonQuery();

            }

        
            // These commands sync events with the events table for this date for every checkbox that is active in the tblStudents table.
            cmd.CommandText = "DELETE FROM tblevents WHERE EventDate = @classDate AND (EventCode = 26 or eventCode = 27)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO tblevents (StudentID, StudentUID, EventDate, InstructionHours, EventComments, EventCode) SELECT StudentID, StudentUID, @classDate as EventDate, @kidsHrs as InstructionHours, 'Kids Class', 26 FROM tblstudents WHERE (KidsClassPresent = 1)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO tblevents (StudentID, StudentUID, EventDate, InstructionHours, EventComments, EventCode) SELECT StudentID, StudentUID, @classDate as EventDate, @adultHrs as InstructionHours, 'Adult Class', 27 FROM tblstudents WHERE (AdultClassPresent = 1)";
            cmd.ExecuteNonQuery();
          
            appGlobals.currentConnection.Close();
            
        }
        private void picKidsX_Click(object sender, EventArgs e)
        {
            picKidsX.Visible = false;
            picKidsCheck.Visible = true;
 
            if (dgInstructors.SelectedRows.Count > 0)
            {
                dgInstructors.SelectedRows[0].Cells["InstructorKidsColumn"].Value = true;
                dgInstructors.SelectedRows[0].Cells["instructorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }

            if (dgStudents.SelectedRows.Count > 0)
            {
                dgStudents.SelectedRows[0].Cells["StudentKidsColumn"].Value = true;
                dgStudents.SelectedRows[0].Cells["studentKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }

            if (dgVisitors.SelectedRows.Count > 0)
            {
                dgVisitors.SelectedRows[0].Cells["VisitorKidsColumn"].Value = true;
                dgVisitors.SelectedRows[0].Cells["visitorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }

            updateStudentStatus("Kids", true, Int32.Parse(studentIDTextBox.Text));
            refreshClassCount();
            dgInstructors.Refresh();
        }
        private void picKidsCheck_Click(object sender, EventArgs e)
        {
            
            picKidsX.Visible = true;
            picKidsCheck.Visible = false;

            if (dgInstructors.SelectedRows.Count > 0)
            {
                dgInstructors.SelectedRows[0].Cells["InstructorKidsColumn"].Value = false;
                dgInstructors.SelectedRows[0].Cells["instructorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }


            if (dgStudents.SelectedRows.Count > 0)
            {
                dgStudents.SelectedRows[0].Cells["StudentKidsColumn"].Value = false;
                dgStudents.SelectedRows[0].Cells["studentKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }

            if (dgVisitors.SelectedRows.Count > 0)
            {
                dgVisitors.SelectedRows[0].Cells["VisitorKidsColumn"].Value = false;
                dgVisitors.SelectedRows[0].Cells["studentKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }

            updateStudentStatus("Kids", false, Int32.Parse(studentIDTextBox.Text));
            refreshClassCount();


            
        }
        private void picAdultCheck_Click(object sender, EventArgs e)
        {
            picAdultX.Visible = true;
            picAdultCheck.Visible = false;

            if (dgInstructors.SelectedRows.Count > 0)
            {
                dgInstructors.SelectedRows[0].Cells["InstructorAdultColumn"].Value = false;
                dgInstructors.SelectedRows[0].Cells["instructorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }

            if (dgStudents.SelectedRows.Count > 0)
            {
                dgStudents.SelectedRows[0].Cells["StudentAdultColumn"].Value = false;
                dgStudents.SelectedRows[0].Cells["studentAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }

            if (dgVisitors.SelectedRows.Count > 0)
            {
                dgVisitors.SelectedRows[0].Cells["VisitorAdultColumn"].Value = false;
                dgVisitors.SelectedRows[0].Cells["visitorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
            }

            updateStudentStatus("Adult", false, Int32.Parse(studentIDTextBox.Text));
            refreshClassCount();

        }
        private void picAdultX_Click(object sender, EventArgs e)
        {
            picAdultX.Visible = false;
            picAdultCheck.Visible = true;

            if (dgInstructors.SelectedRows.Count > 0)
            {
                dgInstructors.SelectedRows[0].Cells["InstructorAdultColumn"].Value = true;
                dgInstructors.SelectedRows[0].Cells["instructorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }
            if (dgStudents.SelectedRows.Count > 0)
            {
                dgStudents.SelectedRows[0].Cells["StudentAdultColumn"].Value = true;
                dgStudents.SelectedRows[0].Cells["studentAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }
            if (dgVisitors.SelectedRows.Count > 0)
            {
                dgVisitors.SelectedRows[0].Cells["VisitorAdultColumn"].Value = true;
                dgVisitors.SelectedRows[0].Cells["visitorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
            }
            updateStudentStatus("Adult", true, Int32.Parse(studentIDTextBox.Text));
            refreshClassCount();
        }
        private void refreshClassCount()
        {

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();

            cmd.CommandText = "select count(eventcode) as AdultCount from tblevents where eventdate = @classDate and eventcode = 26";
            cmd.Parameters.AddWithValue("@classDate", dtpCurrentDate.Value.ToShortDateString());
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
                kidsClassCountTextBox.Text = rdr[0].ToString();
            else
                kidsClassCountTextBox.Text = "N/A";

            rdr.Close();

            cmd.CommandText = "select count(eventcode) as AdultCount from tblevents where eventdate = @classDate and eventcode = 27";
            rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
                adultsClassCountTextBox.Text = rdr[0].ToString();
            else
                adultsClassCountTextBox.Text = "N/A";

            appGlobals.currentConnection.Close();

 
        }
        private void btnClearClass_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Do you want to Clear the class count@", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                appGlobals.currentConnection.Open();

                cmd.CommandText = "UPDATE tblStudents SET AdultClassPresent = 0, KidsClassPresent = 0";
                cmd.ExecuteNonQuery();

                appGlobals.currentConnection.Close();
                refreshClassCount();
                LoadLists(0, 0);
                HideShowControls(false);
            }
        }
        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            Forms.frmStudents3_small studentForm = new Forms.frmStudents3_small();
            string strStudentUID = txtStudentUID.Text;
            studentForm.ShowDialog(strStudentUID);
            refreshTables();
        }
        private void btnVisitor_Click(object sender, EventArgs e)
        {
            Form frmManageVisitors = new frmManageVisitors();
            frmManageVisitors.Show();
        }
        private void tmrDateCheck_Tick(object sender, EventArgs e)
        {
            string nowTime = DateTime.Now.ToString("hh:mm");
            lblTime.Text = nowTime;
            lblStatus.Text = "Date Comparison: now-" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + " - Form-" + dtpCurrentDate.Value.ToString("MM/dd/yyyy");
            if (dtpCurrentDate.Value.ToString("MM/dd/yyyy") == DateTime.Now.ToString("MM/dd/yyyy")) 
            {
                lblTimerCheck.Text = "Date matches...";
            }
            else
            {
                if (cbxAutoUpdate.Checked == true)
                {
                    dtpCurrentDate.Value = DateTime.Now;
                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                    if (appGlobals.currentConnection.State == ConnectionState.Closed)
                        appGlobals.currentConnection.Open();

                    //Clear class
                    cmd.CommandText = "UPDATE tblStudents SET AdultClassPresent = 0, KidsClassPresent = 0";
                    cmd.ExecuteNonQuery();

                    if (ckbxAutoClearInactiveStudents.Checked == true)
                    {
                        //Clear students that have not been present for 6 months (checks daily)
                        cmd.CommandText =
                          @"UPDATE tblstudents
                            SET    Status = N'Inactive'
                            FROM   tblstudents INNER JOIN
                            (SELECT StudentUID, MAX(EventDate) AS lastAttendDate
                            FROM tblevents
                            WHERE (EventCode = 26) OR (EventCode = 27)
                            GROUP BY StudentUID) AS lastAttended ON tblstudents.StudentUID = lastAttended.StudentUID
                            WHERE (lastAttended.lastAttendDate < DATEADD(month, - 6, GETDATE())) AND (tblstudents.Status = 'Active')";
                        cmd.ExecuteNonQuery();
                    }

                    appGlobals.currentConnection.Close();

                    refreshClassCount();
                    LoadLists(0, 0);
                    HideShowControls(false);
                    txtStudentName.Text = "Select Student";

                }
                lblTimerCheck.Text = "Date changed";
            }
        }
        private void btnRefreshClassDate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();

            cmd.CommandText = "UPDATE tblStudents SET AdultClassPresent = 0, KidsClassPresent = 0";
            cmd.ExecuteNonQuery();

            //cmd.CommandText  = "UPDATE tblstudents INNER JOIN tblevents ON tblstudents.StudentID = tblevents.StudentID SET tblstudents.kidsclasspresent = 1 ";
            //cmd.CommandText += "WHERE (tblevents.EventComments = 'Kids Class') AND (tblevents.EventDate = @ClassDate)";

            cmd.CommandText  = @"UPDATE tblstudents SET KidsClassPresent = 1 FROM tblevents INNER JOIN tblstudents ON tblevents.StudentID = tblstudents.StudentID 
                                 WHERE (tblevents.EventComments = 'Kids Class') AND (tblevents.EventDate = @ClassDate)";
            cmd.Parameters.AddWithValue("@classDate",dtpCurrentDate.Value.ToShortDateString());
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"UPDATE tblstudents SET AdultClassPresent = 1 FROM tblevents INNER JOIN tblstudents ON tblevents.StudentID = tblstudents.StudentID 
                                WHERE (tblevents.EventComments = 'Adult Class') AND (tblevents.EventDate = @ClassDate)";
            cmd.ExecuteNonQuery();

            appGlobals.currentConnection.Close();

            refreshClassCount();
            LoadLists(0, 0);
            HideShowControls(false);

            lblStatus.Text = "Class Date Refreshed... Synced to " + dtpCurrentDate.Value.ToString();

        }
        private void dtpCurrentDate_ValueChanged(object sender, EventArgs e)
        {
            btnRefreshClassDate_Click(sender, e);
            refreshTables();
        }
        private void txtPaymentType_TextChanged(object sender, EventArgs e)
        {
            if (txtPaymentType.Text == "6")
            {
                txtNextPmtPanel.Visible = true;
                

            }
        }
        private void btnAttendance_Click(object sender, EventArgs e)
        {
            frmStudentReview studentReview = new frmStudentReview();
            string strStudentUID = txtStudentUID.Text;
            studentReview.ShowDialog(strStudentUID);

        }
        private void btnInstructorScrollDown_Click(object sender, EventArgs e)
        {
            
            dgInstructors.FirstDisplayedScrollingRowIndex = dgInstructors.RowCount - 1;

        }       
        private void btnVisitorUP_Click(object sender, EventArgs e)
        {
            //dgVisitors.FirstDisplayedScrollingRowIndex = 0;
            int newRow = dgVisitors.FirstDisplayedCell.RowIndex - 1;
            if (newRow >= 0)
                dgVisitors.FirstDisplayedScrollingRowIndex = newRow;
        }
        private void btnVisitorDN_Click(object sender, EventArgs e)
        {
            //dgVisitors.FirstDisplayedScrollingRowIndex = dgVisitors.RowCount - 1;
            int newRow = dgVisitors.FirstDisplayedCell.RowIndex + 1;
            if (newRow <= dgVisitors.RowCount)
                dgVisitors.FirstDisplayedScrollingRowIndex = newRow;
        }
        private void btnStudentUP_Click(object sender, EventArgs e)
        {
            dgStudents.FirstDisplayedScrollingRowIndex = 0;
        }
        private void btnStudentDown_Click(object sender, EventArgs e)
        {
            dgStudents.FirstDisplayedScrollingRowIndex = dgStudents.RowCount - 1;
        }
        private void btnInstructorUp_Click(object sender, EventArgs e)
        {
            dgInstructors.FirstDisplayedScrollingRowIndex = 0;
        }
        private void btnNewVisitor_Click(object sender, EventArgs e)
        {
            frmNewVisitor newVisitorForm = new frmNewVisitor();
            newVisitorForm.ShowDialog();
            LoadLists(0,0);

        }
        private void dgInstructors_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            //DataGridViewImageColumn img = new DataGridViewImageColumn();
            //img.Name = "img";
            //img.HeaderText = "Kids";
            //img.ReadOnly = true;
            int number_of_rows = dgInstructors.RowCount;
            if (number_of_rows > 0)
            {
                string kidsIcon;
                string adultIcon;

                for (int i = 0; i < number_of_rows; i++)
                {
                    
                    kidsIcon = dgInstructors.Rows[i].Cells["InstructorKidsColumn"].Value.ToString();
                    if (kidsIcon == "")
                        kidsIcon = "false";

                    if (bool.Parse(kidsIcon) == true)
                        dgInstructors.Rows[i].Cells["instructorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
                    else
                        dgInstructors.Rows[i].Cells["instructorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;

                    adultIcon = dgInstructors.Rows[i].Cells["InstructorAdultColumn"].Value.ToString();
                    if (adultIcon == "")
                        adultIcon = "false";

                    if (bool.Parse(adultIcon) == true)
                        dgInstructors.Rows[i].Cells["instructorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
                    else
                        dgInstructors.Rows[i].Cells["instructorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
                }

                }
            }
        private void dgVisitors_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                int number_of_rows = dgVisitors.RowCount;
                if (number_of_rows > 0)
                {
                    string kidsIcon;
                    string adultIcon;

                    for (int i = 0; i < number_of_rows; i++)
                    {

                        kidsIcon = dgVisitors.Rows[i].Cells["VisitorKidsColumn"].Value.ToString();
                        if (kidsIcon == "")
                            kidsIcon = "false";

                        if (bool.Parse(kidsIcon) == false)
                            dgVisitors.Rows[i].Cells["visitorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
                        else
                            dgVisitors.Rows[i].Cells["visitorKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;

                        adultIcon = dgVisitors.Rows[i].Cells["VisitorAdultColumn"].Value.ToString();
                        if (adultIcon == "")
                            adultIcon = "false";

                        if (bool.Parse(adultIcon) == true)
                            dgVisitors.Rows[i].Cells["visitorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
                        else
                            dgVisitors.Rows[i].Cells["visitorAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
                    }

                }
            }
            catch (Exception e2)
                {
                Debug.Print(e2.ToString());
                }
            finally
            {
                Debug.Print ("Field Visitor, Kids or Adult icon is null");
            }
        }
        private void dgStudents_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int number_of_rows = dgStudents.RowCount;
            if (number_of_rows > 0)
            {

                string kidsIcon;
                string adultIcon;

                for (int i = 0; i < number_of_rows; i++)
                {
                    kidsIcon = dgStudents.Rows[i].Cells["StudentKidsColumn"].Value.ToString();
                    if (kidsIcon == "")
                        kidsIcon = "false";

                    if (bool.Parse(kidsIcon) == true)
                        dgStudents.Rows[i].Cells["studentKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
                    else
                        dgStudents.Rows[i].Cells["studentKidsIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;

                    adultIcon = dgStudents.Rows[i].Cells["StudentAdultColumn"].Value.ToString();
                    if (adultIcon == "")
                        adultIcon = "false";

                    if (bool.Parse(adultIcon) == true)
                        dgStudents.Rows[i].Cells["studentAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.ok_16x16;
                    else
                        dgStudents.Rows[i].Cells["studentAdultIcon"].Value = (System.Drawing.Image)Properties.Resources.blank_16x16;
                }

            }

        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPrePayOK_Click_1(object sender, EventArgs e)
        {
            pnlPrepay.Visible = false;
        }

        

        private void kidsClassCountTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnMoveWindow_Click(object sender, EventArgs e)
        {
            // Replace "WindowName" with the actual title of the window you want to move
            IntPtr hWnd = FindWindow(null, "Browser");

            if (hWnd == IntPtr.Zero)
            {
                MessageBox.Show("Window Not Found");
                Console.WriteLine("Window not found");
                return;
            }


            //SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            //if (appGlobals.currentConnection.State == ConnectionState.Closed)
            //    appGlobals.currentConnection.Open();
            //cmd.CommandText = "SELECT TOP 1 slideshowXLocation, slideshowYLocation, slideshowOption, slideshowRefreshInterval FROM tblSettings";
            //SqlDataReader rdr = cmd.ExecuteReader();
            //rdr.Read();
            //int slideshowXLocation = Convert.ToInt16(rdr["slideshowXLocation"]);
            //int slideshowYLocation = Convert.ToInt16(rdr["slideshowYLocation"]);

            int slideshowXLocation = -3840;
            int slideshowYLocation = 0;
            // Set the position (X, Y) to move the window to the second monitor
            // Replace X and Y with the coordinates you want for the second monitor

            SetWindowPos(hWnd, Program.HWND_TOP, slideshowXLocation, slideshowYLocation, 0, 0, Program.SWP_NOSIZE);

            Console.WriteLine("Window moved successfully");
        }

        private void btnSlideshow_Click(object sender, EventArgs e)
        {
            IntPtr hWnd = FindWindow(null, "DojoSidekick Slideshow");

            if (hWnd == IntPtr.Zero)    // If window is not found, then open it
            {
                frmWebBrowser frmWebBrowser = new frmWebBrowser();
                frmWebBrowser.Show();
                

                frmWebBrowser.Location = new Point(appGlobals.slideshowXLocation, appGlobals.slideshowYLocation);
                
                if(appGlobals.slideshowMaximized)
                    frmWebBrowser.WindowState = FormWindowState.Maximized;
                else
                {
                    frmWebBrowser.WindowState = FormWindowState.Normal;
                    frmWebBrowser.Height      = appGlobals.slideshowHeight;
                    frmWebBrowser.Width       = appGlobals.slideshowWidth;
                }
                    

            }
            else
            {
                //SendMessage(hWnd, WM_SYSCOMMAND, SC_CLOSE, 0);
                SendMessage(hWnd, Program.WM_CLOSE, 0, 0);
            }
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {


        }

        private void btnTimer_Click_1(object sender, EventArgs e)
        {
            1   appGlobals.roundMode = -2;  // Ready Status
            // Try to open spotify
            try
            {
                if (cbxOpenSpotify.Checked)
                {
                    Process p = new Process();
                    // p.StartInfo.FileName = "C:\\Users\\TheLebanonDojo\\AppData\\Roaming\\Spotify\\Spotify.exe";                
                    //p.StartInfo.FileName = appPath + "\\Spotify\\Spotify.exe";
                    p.StartInfo.FileName = appGlobals.audioPlayer;
                    p.Start();
                }
            }
            catch { }

            
            
            IntPtr hWnd = FindWindow(null, "Round Timer Display");
            if (hWnd == IntPtr.Zero)    // If Display window is not found, then open it
            {
                frmRoundTimerDisplay frmRoundTimer = new frmRoundTimerDisplay();
                frmRoundTimer.Show();
                frmRoundTimer.Location = new Point(appGlobals.timerXLocation, appGlobals.timerYLocation);
                if (appGlobals.timerMaximized == true)
                    frmRoundTimer.WindowState = FormWindowState.Maximized;
                else
                {
                    frmRoundTimer.WindowState = FormWindowState.Normal;
                    frmRoundTimer.Height = appGlobals.timerHeight;
                    frmRoundTimer.Width  = appGlobals.timerWidth;
                }

                IntPtr hWnd2 = FindWindow(null, "Round Timer Control");
                if (hWnd2 == IntPtr.Zero)
                {
                    frmTimerControl frmTimerControl = new frmTimerControl();
                    frmTimerControl.Show();
                    frmTimerControl.TopMost = true;
                    frmTimerControl.Location = new Point(0, 0);
                    frmTimerControl.WindowState = FormWindowState.Normal;
                }
                else
                {

                }
                    
            }
            else
            {                

               //Close timer display
               SendMessage(hWnd, Program.WM_CLOSE, 0, 0);
               
                // Close Timer Control window
                IntPtr hWnd2 = FindWindow(null, "Round Timer Control");
                if (hWnd2 != IntPtr.Zero)
                {
                    SendMessage(hWnd, Program.WM_CLOSE, 0, 0);
                }
            }

        }



            
    

        private void tmrRounds_Tick(object sender, EventArgs e)
        {
            lblRoundMode.Text = appGlobals.roundMode.ToString();

            if (appGlobals.roundMaxCount > 0)    // counting down
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString() + " of " + appGlobals.roundMaxCount.ToString();
            else
                txtRoundCounter.Text = "Round " + appGlobals.roundCount.ToString();


            // 0 = Paused, 1=running, 2 = resting, -1 = starting, -2=Ready 3 = Rounds Complete
            if (appGlobals.roundMode == 0)
            {
                appGlobals.roundStatus = "Paused";
                setControlColors(Color.Black, Color.Orange);
                ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    roundChimePlayer.Stream = Properties.Resources._2BellDing;
                    roundChimePlayer.Play();
                    if (cbxTest.Checked)
                        appGlobals.countdown = 10;
                    else
                        appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
                    lblCountdown.Text = appGlobals.countdown.ToString();
                    ts = TimeSpan.FromSeconds(appGlobals.countdown);
                    lblCountdown.Text = ts.ToString(@"m\:ss");
                    appGlobals.roundMode = 1;

                }
            }
            else if (appGlobals.roundMode == -1)
            {
                appGlobals.roundStatus = "Starting...";
                setControlColors(Color.White, Color.Black);
                appGlobals.countdown = appGlobals.countdown - 1;
                ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    roundChimePlayer.Stream = Properties.Resources._3BellDing;
                    roundChimePlayer.Play();
                    if (cbxTest.Checked)
                        appGlobals.countdown = 10;
                    else
                        appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
                    ts = TimeSpan.FromSeconds(appGlobals.countdown);
                    lblCountdown.Text = ts.ToString(@"m\:ss");
                    appGlobals.roundMode = 1;
                }

            }
            else if (appGlobals.roundMode == 1)
            {
                setControlColors(Color.White, Color.Green);               
                appGlobals.roundStatus = "Active";
                appGlobals.countdown = appGlobals.countdown - 1;


                ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    if (manageRoundCount() == 0)    // Not expired
                    {
                        roundChimePlayer.Stream = Properties.Resources._3BellDing;
                        roundChimePlayer.Play();
                        if (cbxTest.Checked)
                            appGlobals.countdown = 10;
                        else
                            appGlobals.countdown = (lstRest.SelectedIndex + 1) * 30;
                        ts = TimeSpan.FromSeconds(appGlobals.countdown);
                        lblCountdown.Text = ts.ToString(@"m\:ss");
                        appGlobals.roundMode = 2;
                    }
                }
            }
            else if (appGlobals.roundMode == 2)
            {
                appGlobals.roundStatus = "Rest";
                setControlColors(Color.White, Color.Red);
                appGlobals.countdown = appGlobals.countdown - 1;
                ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = ts.ToString(@"m\:ss");
                if (appGlobals.countdown == 0)
                {
                    if (manageRoundCount() == 0)    // Not expired
                    {
                        roundChimePlayer.Stream = Properties.Resources._2BellDing;
                        roundChimePlayer.Play();
                        if (cbxTest.Checked)
                            appGlobals.countdown = 10;
                        else
                            appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
                        lblCountdown.Text = appGlobals.countdown.ToString();
                        ts = TimeSpan.FromSeconds(appGlobals.countdown);
                        lblCountdown.Text = ts.ToString(@"m\:ss");
                        appGlobals.roundMode = 1;
                    }

                }
            }

            else
            {
                setControlColors(Color.White, Color.Blue);
                appGlobals.roundStatus       = "Ready";
            }

            lblStatusIndicator.Text = appGlobals.roundStatus;
        }

        private void setControlColors(Color foreGround, Color backGround)
        {
            lblCountdown.BackColor       = backGround;
            lblCountdown.ForeColor       = foreGround;
            lblStatusIndicator.BackColor = backGround;
            lblStatusIndicator.ForeColor = foreGround;
            txtRoundCounter.BackColor    = backGround;
            txtRoundCounter.ForeColor    = foreGround;
        }

        private int manageRoundCount()
        {
            if (appGlobals.roundMode == 2)
            {
                if (appGlobals.roundCount == appGlobals.roundMaxCount)
                {
                    appGlobals.roundMode = 3;  //Rounds complete
                    roundChimePlayer.Stream = Properties.Resources._3BellDing;
                    roundChimePlayer.Play();
                    roundChimePlayer.Play();
                    return 1;   // roundCount not expired
                }

                appGlobals.roundCount++;
                return 0;
            }
            else
                return 0;
            
        }


        private void btnPlayChime_Click(object sender, EventArgs e)
        {
            roundChimePlayer.Stream = Properties.Resources._3BellDing;
            roundChimePlayer.Play();
        }

        private void btn2Bells_Click(object sender, EventArgs e)
        {
            roundChimePlayer.Stream = Properties.Resources._2BellDing;
            roundChimePlayer.Play();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            // 0= stopped, 1=running, 2 = resting, -1 = starting, -2 = ready

            appGlobals.roundMode = -1;
            appGlobals.countdown = 5;
            tmrRounds.Enabled = true;
            tmrRounds.Start();


        }

        private void lstTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (appGlobals.roundMode == 0 || appGlobals.roundMode == -2)  // only set countdown if counter is not active, otherwise it will update on next cycle
            {   
                appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
                ts = TimeSpan.FromSeconds(appGlobals.countdown);
                lblCountdown.Text = ts.ToString(@"m\:ss");
            }
            
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (appGlobals.roundMode == 0)
            {
                btnResume.Visible = false;
                appGlobals.roundMode = 1;
            }
            else
            {
                btnResume.Visible = true;
                appGlobals.roundMode = 0;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            appGlobals.roundMode = -2;
            if (appGlobals.roundMaxCount == 0)
                appGlobals.roundCount = 1;
            else
                appGlobals.roundCount = appGlobals.roundMaxCount;

            appGlobals.countdown = (lstTime.SelectedIndex + 1) * 30;
            ts = TimeSpan.FromSeconds(appGlobals.countdown);
            lblCountdown.Text = ts.ToString(@"m\:ss");
            btnResume.Visible = false;
        }

        private void lstRest_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            pnlTimer.Visible = false;
            appGlobals.roundMode = 0;
            tmrRounds.Stop();

            IntPtr hWnd = FindWindow(null, "Round Timer");
            if (hWnd != IntPtr.Zero)    // If window is found, then close it
                SendMessage(hWnd, Program.WM_CLOSE, 0, 0);
        }

        private void btnSpotify_Click(object sender, EventArgs e)
        {
            try
            {
                Process p = new Process();
                // p.StartInfo.FileName = "C:\\Users\\TheLebanonDojo\\AppData\\Roaming\\Spotify\\Spotify.exe";                
                p.StartInfo.FileName = appPath + "\\Roaming\\Spotify\\Spotify.exe";
                p.Start();
            }
            catch { }
        }

        private void ddlRoundCounter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRoundCounter.SelectedIndex == 0)
            {
                appGlobals.roundMaxCount = 0;   // Indicates we're in continuous mode
                appGlobals.roundCount    = 0;   // Resets the counter
            }                
            else
            {
                appGlobals.roundMaxCount = Convert.ToInt16(ddlRoundCounter.Items[ddlRoundCounter.SelectedIndex].ToString());
                appGlobals.roundCount = 1;
            }
                
        }

        private void cbxTestMode_Click(object sender, EventArgs e)
        {

        }

        private void tmrRounds_Tick_1(object sender, EventArgs e)
        {

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {

        }
    }
}
