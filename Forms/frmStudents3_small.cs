using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Reporting.WinForms;


namespace DojoSidekick.Forms
{
    public partial class frmStudents3_small : Form
    {
        public int btnClearLeft = 367;
        public int btnTodayLeft = 395;

        public int btnClearRight = 780;
        public int btnTodayRight = 808;
        public string strStudentIDFilter;
        public string strCallingForm;

        public frmStudents3_small()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        public void ShowDialog(string strStudentID,string strCallingFormLocal)
        {
            strStudentIDFilter = strStudentID; 
            strCallingForm = strCallingFormLocal;
            this.Show();
        }


        private void frmStudents2_Load(object sender, EventArgs e)
        {

            this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);

            this.tblRankTableAdapter.Fill(this.DojoSidekickData.tblRank);
            appGlobals.boolPasswordActive = false;
            dgPayments.Visible = false;
            monthlyDuesTextBox.Visible = false;


            this.tblMemberTypesTableAdapter.Fill(this.DojoSidekickData.tblMemberTypes);
            this.tblRankTableAdapter.Fill(this.DojoSidekickData.tblRank);
            this.tblPaymentTypesTableAdapter.Fill(this.DojoSidekickData.tblPaymentTypes);
            this.tblDojosTableAdapter.Fill(this.DojoSidekickData.tblDojos);
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);


            this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);

            //refreshStudentSelector();

            btnRefreshRank.Visible = true;

            btnPaste.Enabled = false;
            txtCopyFromStudentUID.Clear();
            getTotals();

            btnClearSingleRank.Visible = false;
            btnToday2.Visible = false;
            btnToday.Visible = false;

            ToolTip toolTip1 = new ToolTip();
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 1000;
            toolTip1.ReshowDelay = 500;
            toolTip1.ShowAlways = true;


            toolTip1.SetToolTip(this.btnToday, "Click to set date to Today");
            toolTip1.SetToolTip(this.btnToday2, "Click to set date to Today");
            toolTip1.SetToolTip(this.btnClearSingleRank, "Click to clear Rank Date");



            kyu7CalendarDurationMonthsTextBox.DataBindings["Text"].DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
            kyu7HoursDurationTextBox.DataBindings["Text"].DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;

            refreshStudentSelector();
            rbFilterActive.Checked = true;
            rbFilterActive_CheckedChanged(sender, e);

            setCertificateParameters();
            this.reportViewer1.RefreshReport();

            if (strStudentIDFilter != null && strStudentIDFilter != "")
            {
                tblStudentsBindingSource.Filter = "studentID = '" + strStudentIDFilter + "'";
                foreach (DataGridViewRow thisRow in dgStudentSelector.Rows) 
                {
                    if(thisRow.Cells[0].Value.ToString() == strStudentIDFilter)
                    {
                        dgStudentSelector.Rows[thisRow.Index].Selected = true;
                        tblStudentsBindingSource.Filter = "studentID = " + strStudentIDFilter;
                        getTotals();
                        btnRefreshAttendance_Click(sender, e);
                        btnRefreshEvents_Click(sender, e);
                        setCertificateParameters();
                        this.tblStudentsByRankBindingSource.Filter = "currentRank = '" + ddlCurrentRank.Text + "'";

                        this.tblAdvancePaymentBindingSource.Filter = "studentID = '" + strStudentIDFilter + "'";
                        this.tblAdvancePaymentTableAdapter.FillStudentFormAdvancePaymentInfo(this.DojoSidekickData.tblAdvancePayment);

                        break;
                    }
                }
            }

        }

        public void setRankLabels()
        {

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            string labelName;
            string textBoxName;
            string rankID;

            cmd.CommandText = @"SELECT * from tblRank";
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (Int16.Parse(rdr["id"].ToString()) < 9)
                {
                    rankID = rdr["id"].ToString();
                    labelName = "_" + rankID + "kyuLabel1";
                    textBoxName = "txtKyu" + rankID;
                    this.pnlRank.Controls[labelName].Text = rdr["rankDescription"].ToString() + " (" + rdr["kyuRank"].ToString() + ")";
                    //this.pnlRank.Controls[textBoxName].BackColor = System.Drawing.Color.Blue;   

                    this.pnlRank.Controls[textBoxName].BackColor = System.Drawing.Color.FromName(rdr["backColor"].ToString());
                    this.pnlRank.Controls[textBoxName].ForeColor = System.Drawing.Color.FromName(rdr["foreColor"].ToString());
                    Debug.Print(rdr["id"].ToString());
                    Debug.Print(this.pnlRank.Controls[labelName].BackColor.ToString());
                }

            }
            rdr.Close();


            appGlobals.currentConnection.Close();

            //finally
            //{
            //    if (appGlobals.currentConnection.State == ConnectionState.Open)
            //        appGlobals.currentConnection.Close();
            //}
        }

        public void getTotals()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                double totalHours;

                cmd.Parameters.AddWithValue("@startDate", txtLastPromotion.Text);
                cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);

                cmd.CommandText = @"SELECT sum(instructionHours) as hours  
                                    FROM tblEvents WHERE eventDate > @startDate and studentUID = @studentUID";

                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                if (rdr["hours"].ToString() != "")
                    totalHours = Convert.ToInt32(rdr["hours"]);
                else
                    totalHours = 0;
                rdr.Close();
                DateTime startDate = DateTime.Now;
                TimeSpan totalTime;
                double months;
                if (txtLastPromotion.Text != "")
                {
                    startDate = Convert.ToDateTime(txtLastPromotion.Text);
                    totalTime = System.DateTime.Now.Subtract(startDate);
                    months = totalTime.Days / 30.0;
                    txtTotalTime.Text = Functions.getCalendarDurationString(months);
                }
                else
                    txtTotalTime.Text = "";


                txtTotalHours.Text = totalHours.ToString("#.0") + " hrs";

                appGlobals.currentConnection.Close();
            }
            finally
            {
                if (appGlobals.currentConnection.State == ConnectionState.Open)
                    appGlobals.currentConnection.Close();
            }
        }

        public void refreshStudentSelector()
        {
            try
            {


                string sqlText = @"SELECT tblstudents.StudentID, tblstudents.Lastname + N',' + tblstudents.Firstname + N' (' + SUBSTRING(tblMemberTypes.typeDesc, 1, 1) + ')' AS FullName
                                FROM tblstudents INNER JOIN
                                tblMemberTypes ON tblstudents.Type = tblMemberTypes.typeID
                                ORDER BY tblstudents.Lastname, tblstudents.Firstname";

                SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
                da.SelectCommand.CommandText = sqlText;
                DataTable tbl = new DataTable();
                da.Fill(tbl);
                dgStudentSelector.DataSource = tbl;

                rbFilterActive.Checked = true;



                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                cmd.CommandText = @"select count(studentID) as activeCount from tblstudents where status = 'Active'";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                txtActive.Text = rdr[0].ToString();

                rdr.Close();
                cmd.CommandText = @"select count(studentID) as InactiveCount from tblstudents where status = 'Inactive'";
                rdr = cmd.ExecuteReader();
                rdr.Read();
                txtInactive.Text = rdr[0].ToString();
                rdr.Close();

                cmd.CommandText = @"select count(studentID) as totalMembers from tblstudents ";
                rdr = cmd.ExecuteReader();
                rdr.Read();
                txtTotal.Text = rdr[0].ToString();
                rdr.Close();


            }
            finally
            {
                if (appGlobals.currentConnection.State == ConnectionState.Open)
                    appGlobals.currentConnection.Close();
            }

        }

        public void refreshDojoDropdown()
        {
            this.tblDojosTableAdapter.Fill(this.DojoSidekickData.tblDojos);
            cbxDojo.Refresh();
        }

        private void dgStudentSelector_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgStudentSelector.CurrentRow != null)
            {
                string studentID = dgStudentSelector.Rows[e.RowIndex].Cells["studentID"].Value.ToString();
                tblStudentsBindingSource.Filter = "studentID = " + studentID;
                getTotals();
                btnRefreshAttendance_Click(sender, e);
                btnRefreshEvents_Click(sender, e);
                setCertificateParameters();
                this.tblStudentsByRankBindingSource.Filter = "currentRank = '" + ddlCurrentRank.Text + "'";

                this.tblAdvancePaymentBindingSource.Filter = "studentID = '" + studentID + "'";
                this.tblAdvancePaymentTableAdapter.FillStudentFormAdvancePaymentInfo(this.DojoSidekickData.tblAdvancePayment);

            }
            btnRefreshRank.Visible = true;
        }

        private void rbFilterInactive_CheckedChanged(object sender, EventArgs e)
        {
            string sqlText = @"SELECT tblstudents.StudentID, tblstudents.Lastname + N',' + tblstudents.Firstname + N' (' + SUBSTRING(tblMemberTypes.typeDesc, 1, 1) + ')' AS FullName
                                FROM tblstudents INNER JOIN
                                tblMemberTypes ON tblstudents.Type = tblMemberTypes.typeID
                                WHERE tblStudents.status = 'InActive'
                                ORDER BY tblstudents.Lastname, tblstudents.Firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;
        }

        private void rbFilterActive_CheckedChanged(object sender, EventArgs e)
        {
            string sqlText = @"SELECT tblstudents.StudentID, tblstudents.Lastname + N',' + tblstudents.Firstname + N' (' + SUBSTRING(tblMemberTypes.typeDesc, 1, 1) + ')' AS FullName
                                FROM tblstudents INNER JOIN
                                tblMemberTypes ON tblstudents.Type = tblMemberTypes.typeID
                                WHERE tblStudents.status = 'Active'
                                ORDER BY tblstudents.Lastname, tblstudents.Firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;
        }

        private void btnClearDue_Click(object sender, EventArgs e)
        {
            txtNextDue.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            monthlyDuesTextBox.Visible = false;
            dgPayments.Visible = false;

            btnSave_Click(sender, e);

            this.Close();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            txtLastUpdated.Text = DateTime.Now.ToString();

            this.Validate();
            this.tblStudentsBindingSource.EndEdit();

            this.tableAdapterManager.UpdateAll(this.DojoSidekickData);

            studentIDTextBox.ReadOnly = true;
            btnRefreshRank2_Click(sender, e);
            setCertificateParameters();

        }

        private void EndEditOnAllBindingSources()
        {
            var BindingSourcesQuery =
                from Component bindingSources in this.components.Components
                where bindingSources is BindingSource
                select bindingSources;

            foreach (BindingSource bindingSource in BindingSourcesQuery)
            {
                bindingSource.EndEdit();
            }
        }

        private void btnNewDojo_Click(object sender, EventArgs e)
        {
            frmNewDojo newDojoForm = new frmNewDojo();
            string newDojo = newDojoForm.createNewDojo();
            refreshDojoDropdown();
            setDojo(newDojo);

        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            //frmChangeRank frmRank = new Forms.frmChangeRank();
            //string strStudentUID = studentIDTextBox.Text; 
            //frmRank.ShowDialog(strStudentUID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            refreshDojoDropdown();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {

            btnSave_Click(sender, e);

            DialogResult result = MessageBox.Show("Do you want to add a new student?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {

                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                int maxID;

                cmd.CommandText = @"SELECT MAX(studentID) as MaxID  
                                    FROM tblStudents";
                //WHERE studentID >= @setupIDOffset and studentID < @setupIDOffsetMax";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                maxID = Convert.ToInt32(rdr["MaxID"]) + 1;

                rdr.Close();
                appGlobals.currentConnection.Close();

                tblStudentsBindingSource.AddNew();
                studentIDTextBox.Text = maxID.ToString();
                Guid rowguid = Guid.NewGuid();
                txtStudentUID.Text = rowguid.ToString();
                firstnameTextBox.Text = "New FirstName";
                lastnameTextBox.Text = "New LastName";
                ddlCurrentRank.SelectedValue = "8th Kyu";
                txtCurrentRank_Text.Text = "8th Kyu White";
                cbxStatus.Text = "Active";
                cbxStudentType.Text = "Student";
                cbxDojo.Text = "Crossville Isshinryu";
                kidsClassPresentCheckBox.Checked = false;
                adultClassPresentCheckBox.Checked = false;

                string nowString = DateTime.Now.ToString("MM-dd-yyyy");
                txtLastPromotion.Text = nowString;
                dateStartTextBox.Text = nowString;
                txtKyu8.Text = nowString;
                btnSave_Click(sender, e);
                tblStudentsBindingSource.Filter = "StudentUID = '" + rowguid + "'";


                this.ActiveControl = firstnameTextBox;

            }
        }

        private void ddlCurrentRank_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (ddlCurrentRank.SelectedIndex > -1)
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();
                else
                {
                    appGlobals.currentConnection.Close();
                    appGlobals.currentConnection.Open();
                }
                cmd.Parameters.AddWithValue("@kyuRank", ddlCurrentRank.SelectedValue);

                cmd.CommandText = "SELECT RankDescription FROM tblRank where KyuRank = @kyuRank";
                //cmd.CommandText += "VALUES                (@StudentID, @eventDate,             @hrs,    @eventDesc,        21) ";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                if (rdr.HasRows)
                    txtCurrentRank_Text.Text = rdr["RankDescription"].ToString();
                rdr.Dispose();
                rdr.Close();
                appGlobals.currentConnection.Close();
                setCertificateParameters();
            }

        }

        private void setDojo(string dojoToSet)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            cmd.Parameters.AddWithValue("@searchDojo", dojoToSet);

            cmd.CommandText = "SELECT dojoID FROM tblDojos where dojoName = @searchDojo";

            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
                cbxDojo.SelectedValue = Convert.ToInt32(rdr["dojoID"].ToString());
            rdr.Dispose();
            rdr.Close();
            appGlobals.currentConnection.Close();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult queryUser = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (queryUser == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);

                cmd.CommandText = @"DELETE FROM tblStudents WHERE studentUID = @studentUID";
                cmd.ExecuteNonQuery();
                appGlobals.currentConnection.Close();


                frmStudents2_Load(sender, e);



            }

        }

        private void btnRefreshRank_Click(object sender, EventArgs e)
        {
            DateTime date1;
            DateTime date2;
            TimeSpan timeSpan;
            double months;

            if (txtKyu8.Text != "" && txtKyu7.Text != "")
            {
                date1 = Convert.ToDateTime(txtKyu8.Text);
                date2 = Convert.ToDateTime(txtKyu7.Text);
                timeSpan = date2.Subtract(date1);
                months = timeSpan.Days / 30.0;
                //kyu7CalendarDurationMonthsTextBox.Focus();
                kyu7CalendarDurationMonthsTextBox.Text = months.ToString("#.0");
                kyu7CalendarDurationMonthsTextBox.DataBindings["Text"].WriteValue();

                //kyu7CalendarDurationTextTextBox.Focus();
                kyu7CalendarDurationTextTextBox.Text = Functions.getCalendarDurationString(months);
                kyu7CalendarDurationTextTextBox.DataBindings["Text"].WriteValue();

                //kyu7HoursDurationTextBox.Focus();
                kyu7HoursDurationTextBox.Text = Functions.getTotalHours(txtStudentUID.Text, date1, date2).ToString();
                kyu7HoursDurationTextBox.DataBindings["Text"].WriteValue();

            }
            else
            {
                kyu7CalendarDurationMonthsTextBox.Clear();
                kyu7CalendarDurationTextTextBox.Clear();
                kyu7HoursDurationTextBox.Clear();
            }



        }

        private void btnClearSingleRank_Click(object sender, EventArgs e)
        {
            string rankFieldName = lblSelectedRankField.Text;
            Functions.clearRankDate(txtStudentUID.Text, rankFieldName);
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);
            btnClearSingleRank.Visible = false;
            monthCalendar.Visible = false;
            btnCancelMonthCalendar.Visible = false;
        }
        private void showMonthCalendar(TextBox callingTextBox, object sender, EventArgs e)
        {
            btnClearSingleRank.Visible = true;
            btnClearSingleRank.Top = callingTextBox.Top;
            btnClearSingleRank.Left = callingTextBox.Left - 120;
            lblSelectedTextBox.Text = callingTextBox.Name;
            monthCalendar.Visible = true;

            monthCalendar.Left = callingTextBox.Right;

            if (callingTextBox.Top < 75)
                monthCalendar.Top = callingTextBox.Top + callingTextBox.Height;
            else
                monthCalendar.Top = 80;

            btnCancelMonthCalendar.Visible = true;
            btnCancelMonthCalendar.Top = monthCalendar.Top - 27;
            btnCancelMonthCalendar.Left = monthCalendar.Left;

            if (callingTextBox.Text != "")
                monthCalendar.SetDate(System.DateTime.Parse(callingTextBox.Text));


            btnSave_Click(sender, e);

            EndEditOnAllBindingSources();
        }

        private void txtKyu8_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu8, sender, e);
            lblSelectedRankField.Text = "kyu8";
        }
        private void txtKyu7_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu7, sender, e);
            lblSelectedRankField.Text = "kyu7";
        }
        private void txtKyu6_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu6, sender, e);
            lblSelectedRankField.Text = "kyu6";
        }
        private void txtKyu5_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu5, sender, e);
            lblSelectedRankField.Text = "kyu5";
        }
        private void txtKyu4_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu4, sender, e);
            lblSelectedRankField.Text = "kyu4";
        }
        private void txtKyu3_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu3, sender, e);
            lblSelectedRankField.Text = "kyu3";
        }
        private void txtKyu2_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu2, sender, e);
            lblSelectedRankField.Text = "kyu2";
        }
        private void txtKyu1_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this.txtKyu1, sender, e);
            lblSelectedRankField.Text = "kyu1";
        }

        private void _1stDan_Enter(object sender, EventArgs e)
        {
            lblSelectedRankField.Text = "dan1";
            showMonthCalendar(this._1stDan, sender, e);
        }
        private void _2ndDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._2ndDan, sender, e);
            lblSelectedRankField.Text = "dan2";
        }
        private void _3rdDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._3rdDan, sender, e);
            lblSelectedRankField.Text = "dan3";
        }
        private void _4thDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._4thDan, sender, e);
            lblSelectedRankField.Text = "dan4";
        }
        private void _5thDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._5thDan, sender, e);
            lblSelectedRankField.Text = "dan5";
        }
        private void _6thDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._6thDan, sender, e);
            lblSelectedRankField.Text = "dan6";
        }
        private void _7thDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._7thDan, sender, e);
            lblSelectedRankField.Text = "dan7";
        }
        private void _8thDan_Enter(object sender, EventArgs e)
        {
            showMonthCalendar(this._8thDan, sender, e);
            lblSelectedRankField.Text = "dan8";

        }


        private void btnCopy_Click(object sender, EventArgs e)
        {
            txtCopyFromStudentUID.Text = txtStudentUID.Text;
            txtCopyFromStudentName.Text = firstnameTextBox.Text + " " + lastnameTextBox.Text;
            btnPaste.Enabled = true;

        }
        private void btnPaste_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Do you want to Paste Data from " + txtCopyFromStudentName.Text + "?", "Confirmation", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                string studentFrom = txtCopyFromStudentUID.Text;

                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                cmd.Parameters.AddWithValue("@studentUID", txtCopyFromStudentUID.Text);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                cmd.CommandText = @"SELECT  Type, FamilyLink, Address1, Address2, City, Zip, State, HomePhone, 
                                            Workphone, Cellphone, Previous, Emergency1, 
                                            Emergency1Phone, Emergency2, Emergency2Phone, email, comments, parents
                                    FROM            tblstudents
                                    WHERE(StudentUID = @studentUID)";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                if (rdr.HasRows)
                {
                    cbxStudentType.SelectedValue = rdr["Type"].ToString();
                    txtRankID.Text = rdr["FamilyLink"].ToString();
                    address1TextBox.Text = rdr["Address1"].ToString();
                    address2TextBox.Text = rdr["Address2"].ToString();
                    cityTextBox.Text = rdr["City"].ToString();
                    stateTextBox.Text = rdr["State"].ToString();
                    zipTextBox.Text = rdr["zip"].ToString();
                    homePhoneTextBox.Text = rdr["HomePhone"].ToString();
                    // workphoneTextBox.Text        = rdr["Workphone"].ToString();
                    cellphoneTextBox.Text = rdr["Cellphone"].ToString();
                    emergency1TextBox.Text = rdr["Emergency1"].ToString();
                    emergency1PhoneTextBox.Text = rdr["Emergency1Phone"].ToString();
                    emergency2TextBox.Text = rdr["Emergency2"].ToString();
                    emergency2PhoneTextBox.Text = rdr["Emergency2Phone"].ToString();
                    emailTextBox.Text = rdr["email"].ToString();
                    txtComments.Text = rdr["Comments"].ToString();
                    parentsTextBox.Text = rdr["parents"].ToString();

                }
                rdr.Close();
                appGlobals.currentConnection.Close();
            }
        }

        private void btnToday_Click_1(object sender, EventArgs e)
        {
            string controlBoxName = lblSelectedTextBox.Text;
            TextBox txtBox = this.Controls.Find(controlBoxName, true).FirstOrDefault() as TextBox;

            //txtBox.Text = DateTime.Now.ToString("yyyy-MM-dd");
            monthCalendar.Visible = true;
            if (txtBox.Top < 80)
            {
                monthCalendar.Top = txtBox.Top + txtBox.Height;
                monthCalendar.Left = txtBox.Left;
            }
            else
            {
                monthCalendar.Top = 80;
                monthCalendar.Left = txtBox.Right;
            }

            //dtPicker.Select();
            //SendKeys.Send("%{DOWN}");
            //monthCalendar.Visible = true;

            EndEditOnAllBindingSources();
            //this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);

        }
        private void txtLastPromotion_Enter(object sender, EventArgs e)
        {

            btnToday2.Visible = true;
            //btnToday2.Left = 308;
            //btnToday2.Top = txtLastPromotion.Top;
        }
        private void btnToday2_Click(object sender, EventArgs e)
        {
            txtLastPromotion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            EndEditOnAllBindingSources();
        }
        private void dgStudentSelector_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            EndEditOnAllBindingSources();
        }
        private void rbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            string sqlText = @"SELECT tblstudents.StudentID, tblstudents.Lastname + N',' + tblstudents.Firstname + N' (' + SUBSTRING(tblMemberTypes.typeDesc, 1, 1) + ')' AS FullName
                                FROM tblstudents INNER JOIN
                                tblMemberTypes ON tblstudents.Type = tblMemberTypes.typeID
                                ORDER BY tblstudents.Lastname, tblstudents.Firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;
        }
        private void ultraTabPageControl2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnRefreshAttendance_Click(object sender, EventArgs e)
        {
            string studentUID = txtStudentUID.Text;
            Functions.refreshAttendance(studentUID, "Single");
            refreshClassEvents();

            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);

        }

        public void refreshClassEvents()
        {
            string studentUID = txtStudentUID.Text;

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            else
            {
                appGlobals.currentConnection.Close();
                appGlobals.currentConnection.Open();
            }
            cmd.CommandText = @"SELECT eventDate 
                            FROM  tblEvents
                            WHERE studentUID = @studentUID and eventCode = 26                              
                            ORDER BY EventDate DESC";

            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(rdr);
            dgvKidsClassesEvents.DataSource = dataTable;
            rdr.Close();
            cmd.Dispose();


            SqlCommand cmd2 = new SqlCommand("", appGlobals.currentConnection);
            cmd2.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
            cmd2.CommandText = @"SELECT eventDate 
                        FROM  tblEvents
                        WHERE studentUID = @studentUID and eventCode = 27                              
                        ORDER BY EventDate DESC";
            SqlDataReader rdr2 = cmd2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(rdr2);
            dgvAdultClassesEvents.DataSource = dataTable2;
            rdr2.Close();
            cmd2.Dispose();

            SqlCommand cmd3 = new SqlCommand("", appGlobals.currentConnection);
            cmd3.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
            cmd3.CommandText = @"SELECT        tblevents.EventDate, tblEventCodes.eventDescription, tblevents.EventComments, tblevents.EventValue, tblevents.InstructionHours, tblevents.TournamentName, tblevents.EventData, tblevents.PaymentAmount
                                FROM            tblevents INNER JOIN
                                                         tblEventCodes ON tblevents.EventCode = tblEventCodes.eventCode
                                WHERE studentUID = @studentUID 
                                ORDER BY EventDate DESC";
            //WHERE studentUID = @studentUID and eventCode <> 27 and eventCode <> 26

            SqlDataReader rdr3 = cmd3.ExecuteReader();
            DataTable dataTable3 = new DataTable();
            dataTable3.Load(rdr3);
            dgvAllEvents.DataSource = dataTable3;
            rdr3.Close();
            cmd3.Dispose();


            appGlobals.currentConnection.Close();
        }

        private void btnRefreshEvents_Click(object sender, EventArgs e)
        {
            refreshClassEvents();
        }

        private void ultraTabControl1_MouseClick(object sender, MouseEventArgs e)
        {
            btnRefreshAttendance_Click(sender, e);
        }

        private void btnRefreshRank2_Click(object sender, EventArgs e)
        {
            Functions.refreshRank(txtStudentUID.Text);
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);


        }

        private void _7thDan_Leave(object sender, EventArgs e)
        {
            btnRefreshRank2.Visible = true;
        }

        private void _8thDan_Leave(object sender, EventArgs e)
        {
            btnRefreshRank2.Visible = true;
        }

        private void btnNewEvent_Click(object sender, EventArgs e)
        {

            frmNewEvent newEventForm = new frmNewEvent();
            string strStudentUID = txtStudentUID.Text;
            string strStudentID = studentIDTextBox.Text;
            string strStudentName = firstnameTextBox.Text + " " + lastnameTextBox.Text;

            newEventForm.ShowDialog(strStudentUID, strStudentName, strStudentID);

            refreshClassEvents();
        }

        private void dtPicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtPicker_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            string controlBoxName = lblSelectedTextBox.Text;
            TextBox txtBox = this.Controls.Find(controlBoxName, true).FirstOrDefault() as TextBox;
            txtBox.Text = monthCalendar.SelectionRange.Start.ToString("MM/dd/yyyy");
            monthCalendar.Visible = false;
            btnCancelMonthCalendar.Visible = false;
            btnClearSingleRank.Visible = false;
            btnSave_Click(sender, e);
        }

        private void btnCancelMonthCalendar_Click(object sender, EventArgs e)
        {
            monthCalendar.Visible = false;
            btnClearSingleRank.Visible = false;
            btnCancelMonthCalendar.Visible = false;
            EndEditOnAllBindingSources();
        }

        private void btnCancelMonthCalendar_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnCancelMonthCalendar, "Cancel Date Selection");
        }

        private void btnClearSingleRank_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnClearSingleRank, "Clear Date in TextBox");
        }

        private void btnPrintCertificate_Click(object sender, EventArgs e)
        {

            this.reportViewer1.PrintDialog();


        }

        private void setCertificateParameters()
        {
            string studentName = firstnameTextBox.Text + " " + lastnameTextBox.Text;
            string studentRank = txtCurrentRank_Text.Text;
            DateTime rankDate;
            if (txtLastPromotion.Text != "")
            {
                rankDate = DateTime.Parse(txtLastPromotion.Text);
                string studentID = studentIDTextBox.Text;
                ReportParameter[] parms = new ReportParameter[5];

                parms[0] = new ReportParameter("studentName", studentName, false);
                parms[1] = new ReportParameter("currentRankText", studentRank, false);
                parms[2] = new ReportParameter("certificateDate", rankDate.ToString("MMM dd, yyyy"), false);
                parms[3] = new ReportParameter("studentID", studentID, false);
                parms[4] = new ReportParameter("rankID", txtRankID.Text, false);

                reportViewer1.LocalReport.SetParameters(parms);

                this.reportViewer1.RefreshReport();
            }
        }

        private void cityTextBox_TextChanged(object sender, EventArgs e)
        {
            if (btnPaste.Enabled == false)      // Only do this if we're not trying to paste
            {

                SqlCommand cmd2 = new SqlCommand("", appGlobals.currentConnection);
                cmd2.Parameters.AddWithValue("@city", cityTextBox.Text);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                cmd2.CommandText = @"SELECT zipCode, state FROM tblzipCodes WHERE city = @city";
                SqlDataReader rdr2 = cmd2.ExecuteReader();
                rdr2.Read();
                if (rdr2.HasRows)
                {
                    stateTextBox.Text = rdr2["State"].ToString();
                    zipTextBox.Text = rdr2["zipCode"].ToString();
                }
                rdr2.Close();

                appGlobals.currentConnection.Close();
            }
        }

        private void btnPromote_Click(object sender, EventArgs e)
        {
            // First determine current rank
            string currentRank = ddlCurrentRank.Text;

            // Now find out the next rank
            //select kyuSort from tblrank where kyuRank = '3rd Kyu'
            //select kyuRank from tblrank where kyuSort = 6 + 1

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            cmd.Parameters.AddWithValue("@currentRank", ddlCurrentRank.Text);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            cmd.CommandText = @"select kyuSort from tblrank where kyuRank = @currentRank";
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
            {
                int kyuSort = Convert.ToInt16(rdr["kyuSort"].ToString());
                rdr.Close();

                int newKyuSort = kyuSort + 1;

                cmd.Parameters.AddWithValue("@newKyuSort", newKyuSort);
                cmd.CommandText = "SELECT kyuRank FROM tblRank WHERE kyuSort = @newKyuSort";

                SqlDataReader rdr2 = cmd.ExecuteReader();
                rdr2.Read();
                string newKyuRank = rdr2["kyuRank"].ToString();
                rdr2.Close();
                if (MessageBox.Show("OK to Promote " + firstnameTextBox.Text + " " + lastnameTextBox.Text + " from " + currentRank + " to " + newKyuRank + "?", "Confirm", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    string todaysDate = DateTime.Today.ToString("yyyy-MM-dd");
                    txtLastPromotion.Text = todaysDate;
                    string newTextBoxName = "txtKyu" + (8 - kyuSort).ToString();  // For some reason I reversed the numbering system here... wish I had not done that ;(

                    Control[] foundControls = this.Controls.Find(newTextBoxName, true);
                    Control newControl = foundControls[0];
                    newControl.Text = todaysDate;

                    // Update the rankID for this rank level to the max of existing + 1 
                    cmd.Parameters.AddWithValue("@newKyuRank", newKyuRank);
                    cmd.CommandText = "select max(rankid) as maxRankID from tblstudents where status = 'Active' and currentRank = @newKyuRank";
                    rdr = cmd.ExecuteReader();
                    rdr.Read();

                    int maxRankID = 0;

                    if (rdr["maxRankID"].ToString() == "")
                        maxRankID = 1;
                    else
                        maxRankID = Convert.ToInt16(rdr["maxRankID"].ToString());

                    rdr.Close();
                    maxRankID = maxRankID + 1;

                    txtRankID.Text = maxRankID.ToString();

                    ddlCurrentRank.Text = newKyuRank;
                    btnSave_Click(sender, e);

                    getTotals();
                    btnRefreshAttendance_Click(sender, e);
                    btnRefreshEvents_Click(sender, e);
                    setCertificateParameters();

                    this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);
                    this.tblStudentsByRankBindingSource.Filter = "currentRank = '" + ddlCurrentRank.Text + "'";
                    dataGridView1.Refresh();
                    dataGridView1.Update();


                }

            }

            appGlobals.currentConnection.Close();


        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.tblStudentsByRankBindingSource.EndEdit();
            int selectedCol = e.ColumnIndex;
            int selectedRow = e.RowIndex;
            this.tblStudentsByRankTableAdapter.Update(this.DojoSidekickData.tblStudentsByRank);
            btnRefreshRankID_Click(sender, e);


        }

        private void btnRefreshRankID_Click(object sender, EventArgs e)
        {

            this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);
            this.tblStudentsByRankBindingSource.Filter = "currentRank = '" + ddlCurrentRank.Text + "'";
            dataGridView1.Refresh();
            dataGridView1.Update();


        }

        private void button1_Click_1(object sender, EventArgs e)
        {


        }

        private void btnRefreshAllStudentsAttendance_Click(object sender, EventArgs e)
        {
            string[] studentIDArray = new string[100];
            int i = 0;
            //using (SqlConnection connection = new SqlConnection("connection string"))
            using (appGlobals.currentConnection)
            {
                appGlobals.currentConnection.Open();
                //connection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT studentUID FROM tblStudents WHERE status = 'active';", appGlobals.currentConnection))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr != null)
                        {
                            while (rdr.Read())
                            {
                                studentIDArray[i] = rdr["studentUID"].ToString();
                                Console.WriteLine("Building Array - StudentID: " + studentIDArray[i].ToString());
                                i++;
                            }
                        }
                    } // reader closed and disposed up here

                } // command disposed here

            } //connection closed and disposed here

            for (int k = 0; k < i; k++)
            {
                Functions.refreshAttendance(studentIDArray[k].ToString(), "update");
                Console.WriteLine("Updating StudentID: " + studentIDArray[k].ToString());
            }
            MessageBox.Show("Attendance Update Complete...");
        }

        private void btnShowPaymentInfo_Click(object sender, EventArgs e)
        {
            var value = "";
            DialogResult dlgResult = Functions.InputBox("Password Needed", "Enter Password:", ref value, true);
            if (value == "tld1")
            {
                appGlobals.boolPasswordActive = true;
                dgPayments.Visible = true;
                monthlyDuesTextBox.Visible = true;
                btnAdvancePayments.Visible = true;

            }
            else
            {
                dgPayments.Visible = false;
                monthlyDuesTextBox.Visible = false;
                appGlobals.boolPasswordActive = false;
                btnAdvancePayments.Visible = false;

            }
        }

        private void dgPayments_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.tblAdvancePaymentBindingSource.EndEdit();
            int selectedCol = e.ColumnIndex;
            int selectedRow = e.RowIndex;
            int studentID = System.Convert.ToInt32(dgPayments.Rows[selectedRow].Cells["studentID"].Value);
            decimal monthlyDues = System.Convert.ToDecimal(dgPayments.Rows[selectedRow].Cells["monthlyDues"].Value);
            DateTime dateTime = System.DateTime.Parse(dgPayments.Rows[selectedRow].Cells["nextPaymentDue"].Value.ToString());

            this.tblAdvancePaymentTableAdapter.Update1(monthlyDues, dateTime, studentID);
            dgPayments.Refresh();

        }

        private void btnRefreshPayments_Click(object sender, EventArgs e)
        {
            dgPayments.Refresh();
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);

        }

        private void btnNewAdvancePayment_Click(object sender, EventArgs e)
        {

            frmNewEvent newEventForm = new frmNewEvent();
            string strStudentUID = txtStudentUID.Text;
            string strStudentID = studentIDTextBox.Text;
            string strStudentName = firstnameTextBox.Text + " " + lastnameTextBox.Text;
            int paymentType;
            if (cbxPaymentType.SelectedIndex == 1)
                paymentType = 10;
            else
                paymentType = 9;


            string monthlyDues = monthlyDuesTextBox.Text;
            decimal paymentValue;
            if (monthlyDues != "" && monthlyDues != null)
                paymentValue = Convert.ToDecimal(monthlyDuesTextBox.Text);
            else
                paymentValue = 0;



            newEventForm.ShowNewPayment(strStudentUID, strStudentName, strStudentID, paymentType, paymentValue);


            this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);

            this.tblRankTableAdapter.Fill(this.DojoSidekickData.tblRank);

            this.tblAdvancePaymentBindingSource.Filter = "studentID = '" + strStudentID + "'";
            this.tblAdvancePaymentTableAdapter.FillStudentFormAdvancePaymentInfo(this.DojoSidekickData.tblAdvancePayment);
            this.tblstudentsTableAdapter.Fill(this.DojoSidekickData.tblstudents);
            tblStudentsBindingSource.Filter = "studentID = " + strStudentID;
            this.tblStudentsByRankTableAdapter.Fill(this.DojoSidekickData.tblStudentsByRank);

            refreshClassEvents();
            btnRefreshPayments_Click(sender, e);
        }

        private void dgPayments_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            btnDeletePayment.Enabled = true;
        }

        private void btnDeletePayment_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("OK to Delete this Payment Entry? ", "Confirm", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                int selectedRow = dgPayments.SelectedCells[0].RowIndex;
                string eventUID = dgPayments.Rows[selectedRow].Cells["eventUID"].Value.ToString();
                Console.Write(eventUID);
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                cmd.Parameters.AddWithValue("@eventUID", eventUID);

                cmd.CommandText = @"DELETE FROM tblEvents WHERE eventUID = @eventUID";
                cmd.ExecuteNonQuery();
                appGlobals.currentConnection.Close();

                this.tblAdvancePaymentTableAdapter.FillStudentFormAdvancePaymentInfo(this.DojoSidekickData.tblAdvancePayment);
                dgPayments.Refresh();
            }

        }

        private void btnAdvancePayments_Click(object sender, EventArgs e)
        {
            frmAdvancePaymentStudents advancePaymentForm = new frmAdvancePaymentStudents();
            advancePaymentForm.ShowDialog();
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlRank_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void dgStudentSelector_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                setCertificateParameters();
                this.reportViewer1.RefreshReport();
            }
        }

        private void txtLastPromotion_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void frmStudents3_small_FormClosed(object sender, FormClosedEventArgs e)
        {
            Functions.navigateForm(strCallingForm);
        }

        private void txtLastPromotion_Leave(object sender, EventArgs e)
        {
            setCertificateParameters();

            this.reportViewer1.RefreshReport();
        }
    }
}


