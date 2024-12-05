using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;




namespace DojoSidekick
{
    public partial class frmStudents : Form
    {
        Form frmMain = new Main();

        public frmStudents()
        {
            InitializeComponent();
        }

        public void ShowDialog(string strStudentUID)
        {
            txtIDTest.Text = strStudentUID;
            this.ShowDialog();
        }

        private void refreshDatasets()
        {
            //this.tblpaymenttypesTableAdapter.Fill(this.dbLebanonDojoDataSet.tblpaymenttypes);
            //this.tbldojosTableAdapter.Fill(this.dbLebanonDojoDataSet.tbldojos);
            //this.tbleventsTableAdapter1.Fill(this.dbLebanonDojoDataSet.tblevents);
            //this.dtStudentsWithHoursTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsWithHours);
            //this.dtStudentsOnlyTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsOnly);
            //this.tblMemberTypesTableAdapter.Fill(this.dbLebanonDojoDataSet.tblMemberTypes);
            //this.tblStudentsTableAdapter1.Fill(this.dbLebanonDojoDataSet.tblStudents);

            this.rbFilterActive.Checked = true;
            btnClearRankBox.Visible = false;
            txtSelectedRank.Text = "";
        }

        private void frmStudents_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dojoSideKickData.tblMemberTypes' table. You can move, or remove it, as needed.
            this.tblMemberTypesTableAdapter.Fill(this.dojoSideKickData.tblMemberTypes);
            // TODO: This line of code loads data into the 'dojoSideKickData.tblDojos' table. You can move, or remove it, as needed.
            this.tblDojosTableAdapter.Fill(this.dojoSideKickData.tblDojos);
            // TODO: This line of code loads data into the 'dojoSideKickData.tblRank' table. You can move, or remove it, as needed.
            this.tblRankTableAdapter.Fill(this.dojoSideKickData.tblRank);
            // TODO: This line of code loads data into the 'dojoSideKickData.tblstudents' table. You can move, or remove it, as needed.
            this.tblstudentsTableAdapter.Fill(this.dojoSideKickData.tblstudents);
            refreshDatasets();            
            
            if (txtIDTest.Text != "")
            {
                string studentUID = txtIDTest.Text;
                //tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, studentUID);
            }

            
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            
            try
            {
                this.Validate();
                this.tblstudentsBindingSource.EndEdit();
                //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
                this.studentIDTextBox.ReadOnly = true;
                //this.customersTableAdapter.Update(this.northwindDataSet.Customers);
                //MessageBox.Show("Update successful");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Update failed" + ex.ToString());
            }

        }

        private void studentIDTextBox_TextChanged(object sender, EventArgs e)
        {
           
           
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           
            frmMain.Show();
            this.Close();

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            studentIDTextBox.ReadOnly = false;
        }
      
        private void btnCopyFrom_Click(object sender, EventArgs e)
        {
            cbxCopyFrom.Visible = true;
            btnCopyFromGo.Visible = true;        
        }

        private string convertNulls(string strInputString)
        {
            if (strInputString == "")
            {
                return null;
            }
            else
            {
                return strInputString;
            }
        }

        private void btnJumpTo_Click(object sender, EventArgs e)
        {
            // Save this form first...
            this.Validate();
            this.tblstudentsBindingSource.EndEdit();
            //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
            this.studentIDTextBox.ReadOnly = true;

            string studentUID = ddlSelectStudent.SelectedValue.ToString();

            //tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, studentUID);
            
            
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            //tblStudentsTableAdapter1.Fill(this.dbLebanonDojoDataSet.tblStudents);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            //if (dbLebanonDojoDataSet.HasChanges())
            //{
            //    btnSave_Click(sender, e);
            //}
            
            tblstudentsBindingSource.MoveNext();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            tblstudentsBindingSource.MovePrevious();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            txtLastUpdated.Text = DateTime.Now.ToString();
            bool validateOK = Validate();

            tblstudentsBindingSource.EndEdit();
            //tblStudentsTableAdapter1.Update(dbLebanonDojoDataSet.tblStudents);
            studentIDTextBox.ReadOnly = true;
            //tbleventsBindingSource.EndEdit();
            //tbleventsTableAdapter1.Update(dbLebanonDojoDataSet.tblevents);         
        }


        public static DialogResult InputBox(string title, string promptText, ref string value)
        {
            Form form = new Form();
            Label label = new Label();
            TextBox textBox = new TextBox();
            Button buttonOk = new Button();
            Button buttonCancel = new Button();

            form.Text = title;
            label.Text = promptText;
            textBox.Text = value;

            buttonOk.Text = "OK";
            buttonCancel.Text = "Cancel";
            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize = true;
            textBox.Anchor = textBox.Anchor | AnchorStyles.Right;
            buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            form.ClientSize = new Size(396, 107);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.AcceptButton = buttonOk;
            form.CancelButton = buttonCancel;

            DialogResult dialogResult = form.ShowDialog();
            value = textBox.Text;
            return dialogResult;
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {

            btnSave_Click(sender,e);
            string newFirstName = "New";
            string newLastName = "Student";
            DialogResult result = MessageBox.Show("Do you want to add a new student@", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {

                if (InputBox("New Student's First Name", "Enter New Student's First Name:", ref newFirstName) == DialogResult.OK)
                {
                    if (InputBox("New Student's Last Name:", "Enter New Studen's Last Name:", ref newLastName) == DialogResult.OK)
                    {

                        if (newFirstName != "New" && newLastName != "Student")
                        {
                            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                            appGlobals.currentConnection.Open();

                            int maxID;

                            // Get this db's setup studentIDOffset - we use this so we can create somewhat unique student numbers between databases

                            cmd.CommandText = "SELECT setupValueInt FROM tblsetup WHERE setupParameter = 'StudentIDOffset'";
                            SqlDataReader rdr = cmd.ExecuteReader();
                            rdr.Read();

                            int setupIDOffset = Convert.ToInt32(rdr["setupValueInt"]);

                            rdr.Close();

                            cmd.Parameters.AddWithValue("@setupIDOffset", setupIDOffset);
                            cmd.Parameters.AddWithValue("@setupIDOffsetMax", setupIDOffset + 999);

                            cmd.CommandText = "SELECT MAX(studentID) as MaxID ";
                            cmd.CommandText += "FROM tblStudents ";
                            cmd.CommandText += "WHERE studentID >= @setupIDOffset and studentID < @setupIDOffsetMax";
                            rdr = cmd.ExecuteReader();
                            rdr.Read();
                            if (rdr.GetValue(0).ToString() != "")
                            {
                                maxID = Convert.ToInt32(rdr["MaxID"]) + 1;
                            }
                            else
                            {
                                maxID = setupIDOffset;
                            }
                            rdr.Close();
                            appGlobals.currentConnection.Close();


                            tblstudentsBindingSource.AddNew();
                            studentIDTextBox.Text = maxID.ToString();
                            Guid rowguid = Guid.NewGuid();
                            txtStudentUID.Text = rowguid.ToString();
                            firstnameTextBox.Text = newFirstName;
                            lastnameTextBox.Text = newLastName;
                            ddlCurrentRank.Text = "8th Kyu";
                            cbxStatus.Text = "Active";
                            cbxStudentType.Text = "Student";
                            cbxDojo.Text = "The Lebanon Dojo";

                            dtLastPromotion.Text = DateTime.Now.ToString("MM-dd-yyyy");
                            dateStartTextBox.Text = DateTime.Now.ToString("MM-dd-yyyy");
                            btnSave_Click(sender, e);
                            tblstudentsBindingSource.Filter = "StudentUID = '" + rowguid + "'";
                        }
                        else
                            MessageBox.Show("You must enter a new First and Last Name", "Invalid Student Name", MessageBoxButtons.OK);
                    }
                }

             }
        }

        private void txtTimeSince_TextChanged(object sender, EventArgs e)
        {

        }

        private void cityTextBox_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            btnSave_Click(sender, e);

            string studentName = firstnameTextBox.Text + " " + lastnameTextBox.Text;
            string studentID = studentIDTextBox.Text;
            string studentUID = txtStudentUID.Text;

            DialogResult result = MessageBox.Show("Do you want to delete student " + studentName + ", ID-" + studentID + "@", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                appGlobals.currentConnection.Open();

                cmd.CommandText = "DELETE FROM tblStudents WHERE StudentUID = @studentUID";
                cmd.Parameters.AddWithValue("@studentUID",studentUID);

                cmd.ExecuteNonQuery();
                             
                appGlobals.currentConnection.Close();
                frmStudents_Load(sender, e);


            }
        }

        private void cityTextBox_Validated(object sender, EventArgs e)
        {
            if (zipTextBox.Text == "" && cityTextBox.Text != "")
            {

                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                appGlobals.currentConnection.Open();

                cmd.CommandText = "SELECT  zipcode, State ";
                cmd.CommandText += "FROM tblZipCodes WHERE City = @city";
                cmd.Parameters.AddWithValue("@city", cityTextBox.Text);

                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                if (rdr.HasRows)
                {
                    zipTextBox.Text = rdr["zipcode"].ToString();
                    stateTextBox.Text = rdr["State"].ToString();
                }
                appGlobals.currentConnection.Close();
            }
        }

        private void rbFilterAll_CheckedChanged(object sender, EventArgs e)
        {
            this.tblstudentsBindingSource.RemoveFilter();
            //dtStudentsOnlyBindingSource.RemoveFilter();
        }

        private void rbFilterActive_CheckedChanged(object sender, EventArgs e)
        {
            tblstudentsBindingSource.Filter = "Status = 'Active'";
            //dtStudentsOnlyBindingSource.Filter = "Status = 'Active'";
            
        }

        private void rbFilterInactive_CheckedChanged(object sender, EventArgs e)
        {
            tblstudentsBindingSource.Filter = "Status = 'Inactive'";
            //dtStudentsOnlyBindingSource.Filter = "Status = 'Inactive'";
        }

        private void ddlSelectStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            rbSelect.Checked = true;
            try
            {
                string  selectedStudentID = ddlSelectStudent.SelectedValue.ToString();
                if ( ddlSelectStudent.SelectedIndex > -1)
                    tblstudentsBindingSource.Filter = "StudentUID = '" + selectedStudentID + "'";    
            }

            catch (Exception e2)
            {
                Console.WriteLine(e2.ToString());
                //MessageBox.Show(e2.ToString());
            }   
                
            
        }

        private void rbSelect_CheckedChanged(object sender, EventArgs e)
        {

            if (ddlSelectStudent.SelectedValue != null)
            {
                tblstudentsBindingSource.Filter = "StudentUID = '" + ddlSelectStudent.SelectedValue + "'";
            }
        }
      
        private void btnCopyFromGo_Click(object sender, EventArgs e)
        {
            try
            {
                string copyFromStudent = cbxCopyFrom.Text;

                DialogResult result = MessageBox.Show("Do you want to copy student data from " + copyFromStudent + "@", "Confirmation", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {

                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                    appGlobals.currentConnection.Open();
                    //cmd.Parameters.Add("@studentUID", SqlDbType.VarChar).Value = cbxCopyFrom.SelectedValue;
                    cmd.Parameters.AddWithValue("@studentUID", cbxCopyFrom.SelectedValue);

                    cmd.CommandText = "SELECT Address1, Address2, City, State, Zip, HomePhone, Workphone, Cellphone, Emergency1, Emergency1Phone, Emergency2, Emergency2Phone, email, MonthlyDues, Parents ";
                    cmd.CommandText += "FROM tblStudents WHERE studentUID = @studentUID";
                    SqlDataReader rdr = cmd.ExecuteReader();
                    rdr.Read();
                    
                    parentsTextBox.Text     = rdr["Parents"].ToString();
                    address1TextBox.Text    = rdr["Address1"].ToString();
                    //address2TextBox.Text  = rdr.GetString("Address2");
                    cityTextBox.Text        = rdr["City"].ToString();
                    stateTextBox.Text       = rdr["State"].ToString();
                    zipTextBox.Text         = rdr["Zip"].ToString();
                    homePhoneTextBox.Text   = rdr["HomePhone"].ToString();
                    workphoneTextBox.Text   = rdr["Workphone"].ToString();
                    //cellphoneTextBox.Text = convertNulls(rdr.GetString("Cellphone"));
                    emergency1TextBox.Text  = rdr["Emergency1"].ToString();
                    emergency1PhoneTextBox.Text = rdr["Emergency1Phone"].ToString();
                    emergency2TextBox.Text      = rdr["Emergency2"].ToString();
                    emergency2PhoneTextBox.Text = rdr["Emergency2Phone"].ToString();
                    emailTextBox.Text           = rdr["email"].ToString();
                    monthlyDuesTextBox.Text     = rdr["MonthlyDues"].ToString();


                    appGlobals.currentConnection.Close();


                    this.Validate();
                    this.tblstudentsBindingSource.EndEdit();
                    //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
                    this.studentIDTextBox.ReadOnly = true;
                    btnCopyFromGo.Visible = false;
                    cbxCopyFrom.Visible = false;

                }
            }
            catch (Exception e3)
            {
                MessageBox.Show(e3.ToString());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Save without updating last updated field

            this.Validate();
            this.tblstudentsBindingSource.EndEdit();
            //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
            this.studentIDTextBox.ReadOnly = true;

            this.Close();
        }



        private void txtStudentUID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string studentUID = txtStudentUID.Text;
                
                
                txtTimeSince.Text = "";
                
                //tbleventsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblevents);
                if (dtLastPromotion.Text == "")
                {
                    dtLastPromotion.Text = "1/1/1990";
                }
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

                appGlobals.currentConnection.Open();
                cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
                cmd.Parameters.AddWithValue("@LastPromotion", dtLastPromotion.Text);

                //cmd.Parameters.Add("@studentUID", MySqlDbType.VarChar).Value = txtStudentUID.Text;
                //cmd.Parameters.Add("@LastPromotion", MySqlDbType.Date).Value = dtLastPromotion.Text;

                cmd.CommandText = "SELECT Sum(InstructionHours) as InstructionHours FROM tblEvents WHERE StudentUID = @studentUID";
                //cmd.CommandText += "VALUES                (@StudentID, @eventDate,             @hrs,    @eventDesc,        21) ";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                string intTotalHours = rdr["InstructionHours"].ToString();
                rdr.Dispose();
                rdr.Close();

                cmd.CommandText = "SELECT sum(InstructionHours) as HrsSincePromotion FROM tblEvents WHERE eventDate < @LastPromotion and StudentUID = @studentUID";
                rdr = cmd.ExecuteReader();
                rdr.Read();
                string intHrsSincePromotion = rdr["HrsSincePromotion"].ToString();

                txtTimeSince.Text = intTotalHours.ToString() + " Total, " + intHrsSincePromotion.ToString() + " Since Promotion";
                rdr.Dispose();
                rdr.Close();
                appGlobals.currentConnection.Close();
            }

            catch (Exception e3)
            {
                Console.WriteLine(e3);
            }

            finally
            {

            }

        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            frmNewEvent newEventForm = new frmNewEvent();
            string strStudentUID = txtStudentUID.Text;
            string strStudentID = studentIDTextBox.Text;
            string strStudentName = firstnameTextBox.Text + " " + lastnameTextBox.Text;
         
            

            newEventForm.ShowDialog(strStudentUID, strStudentName, strStudentID);

            refreshDatasets();
            if (txtIDTest.Text != "")
            {
                //tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, strStudentUID);
            }

        }

        private void frmStudents_Validating(object sender, CancelEventArgs e)
        {
            
            
        }

        private void cbxPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cbxPaymentType.SelectedValue == 1)
            //    txtNextDue.Enabled = false;
            //else
            //    txtNextDue.Enabled = true;
        }

        private void btnClearDue_Click(object sender, EventArgs e)
        {

            string studentUID = txtStudentUID.Text;

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();
            cmd.CommandText = "UPDATE tblStudents SET NextPaymentDue = null WHERE StudentUID = @studentUID";
            cmd.Parameters.AddWithValue("@studentUID", studentUID);
            cmd.ExecuteNonQuery();
            appGlobals.currentConnection.Close();
            //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
            string strFilter = tblstudentsBindingSource.Filter;

            refreshDatasets();

            if (txtIDTest.Text != "")
            {
                //tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, studentUID);
            }
        }

        private void _8kyuTextBox_TextChanged(object sender, EventArgs e)
        {
            // To help keep things in sync, we need to ask the user if they want to update this date to the latest rank / date
            //TextBox textBox = sender as TextBox;
            //string newText = "";
            //string rank = "8th Kyu";
            //if (textBox != null)
            //    newText = textBox.Text;
            //    askToUpdateLastPromotion(newText, rank);
            //getLatestRank();
        }

        private void askToUpdateLastPromotion(string promotionDate, string currentRank)
        {
            DialogResult dialogResult = MessageBox.Show("Set this as the Currant Rank and Last Promotion Date@", "Update Current Rank", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                string studentUID = studentIDTextBox.Text;

                appGlobals.currentConnection.Open();
                cmd.CommandText = "UPDATE tblStudents SET currentRank = @currentRank, lastPromotion = @promotionDate WHERE StudentUID = @studentUID";               
                cmd.Parameters.AddWithValue("@currentRank", currentRank);
                cmd.Parameters.AddWithValue("@promotionDate", promotionDate);
                cmd.Parameters.AddWithValue("@studentUID", studentUID);

                cmd.ExecuteNonQuery();
                appGlobals.currentConnection.Close();
                //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
                refreshDatasets();
                //if (txtIDTest.Text != "")
                    //tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, studentUID);
                
            }
         

        }

        private void getLatestRank()
        {
            string strCurrentPromotionDate = "";
            string strCurrentRank = "";
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();

            cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
            cmd.Parameters.AddWithValue("@LastPromotion", dtLastPromotion.Text);

            cmd.CommandText = "SELECT * FROM tblStudents WHERE StudentUID = @studentUID";
            
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            // Find highest rank and promotion date for that rank

            for (int i = 8; i>=1; --i)
            {
                
                strCurrentPromotionDate = rdr["dan" + i].ToString();
                if (strCurrentPromotionDate.Length > 0)
                {
                    strCurrentRank = i + "th Dan";
                    break;                  
                }
            }

            if(strCurrentPromotionDate.Length == 0)
            {
                for (int i = 8; i<=1; --i)
                {
                    strCurrentPromotionDate = rdr["kyu" + i].ToString();
                    if (strCurrentPromotionDate.Length > 0)
                    {
                        strCurrentRank = i + "th kyu";
                        break;
                    }
                }

            }
            
            rdr.Dispose();
            rdr.Close();

        }

        private void lastPromotionTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string kyuRank = ddlCurrentRank.SelectedValue.ToString();
                string lastPromotion = dtLastPromotion.Text;
                string textBoxName = "";
                if (lastPromotion.Length > 0)
                    textBoxName = "_" + kyuRank.Substring(0, 3) + kyuRank.Substring(4, kyuRank.Length - 4);
                    Control[] rankData = this.Controls.Find(textBoxName, true);
                    rankData[0].Text = lastPromotion;
            }
            catch
            {

            }
        }

        private void ddlCurrentRank_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (dtLastPromotion.Text != "")
            //    lastPromotionTextBox_TextChanged(sender, e);
            //setCurrentRankText(sender, e);

        }
        
        private void setCurrentRankText(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();
            //cmd.Parameters.Add("@kyuRank", MySqlDbType.VarChar).Value = ddlCurrentRank.SelectedValue;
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

        }

        private void button1_Click(object sender, EventArgs e)
        {
            setCurrentRankText(sender, e);


        }

        private void dtStudentsOnlyBindingSource_DataMemberChanged(object sender, EventArgs e)
        {
            this.Text = this.Text + "*";
        }

        private void dtStudentsOnlyBindingSource_BindingComplete(object sender, BindingCompleteEventArgs e)
        {
            this.Text = "Dojo Sidekick - Edit Students";
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmStudentDetails studentDetailsForm = new frmStudentDetails();
            frmStudents studentForm = new frmStudents();
            string strStudentUID = txtStudentUID.Text;
            studentDetailsForm.frmStudentDetails_ShowSingle(strStudentUID);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void _2ndKyu_TextChanged(object sender, EventArgs e)
        {
            if (_2ndKyu.Text == "")
                _2ndKyu.Text = null;
        }

        private void _1stKyu_TextChanged(object sender, EventArgs e)
        {
            if (_1stKyu.Text == "")
                _1stKyu.Text = null;
        }

        private void _6thDan_TextChanged(object sender, EventArgs e)
        {
            if (_6thDan.Text == "")
                _6thDan.Text = null;
        }

       
        private void _6thDan_Validating(object sender, CancelEventArgs e)
        {
            if (_6thDan.Text == "")
                _6thDan.Text = null;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            _6thDan.Text = null;
        }

        private void _5thDan_TextChanged(object sender, EventArgs e)
        {
            if(_5thDan.Text == "")
                _5thDan.Text = null;
        }

        private void _1stDan_Enter(object sender, EventArgs e)
        {

        }

        private void rankEnter(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            

            if (tb.Text != "")
            {
                btnClearRankBox.Text = "Clear " + tb.Name.Substring(1,tb.Name.Length-1);
                btnClearRankBox.Visible = true;
                txtSelectedRank.Text = tb.Name;
            }
            else
                btnClearRankBox.Visible = false;


        }

        private void btnClearRankBox_Click(object sender, EventArgs e)
        {
            string studentUID = txtStudentUID.Text;
            string selectedRank = txtSelectedRank.Text;
            Control[] txtRankBoxArray = this.Controls.Find(selectedRank,true);
            Control txtRankBox = txtRankBoxArray[0];

            string boundField = txtRankBox.DataBindings[0].Control.DataBindings[0].BindingMemberInfo.BindingField;

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            appGlobals.currentConnection.Open();
            cmd.CommandText = "UPDATE tblStudents SET " + boundField + " = null WHERE StudentUID = @studentUID";
            cmd.Parameters.AddWithValue("@studentUID", studentUID);
            cmd.ExecuteNonQuery();
            appGlobals.currentConnection.Close();
            //this.tblStudentsTableAdapter1.Update(this.dbLebanonDojoDataSet.tblStudents);
            string strFilter = tblstudentsBindingSource.Filter;

            refreshDatasets();

            //if (txtIDTest.Text != "")
            //{
            //    tblStudentsTableAdapter1.FillBy(this.dbLebanonDojoDataSet.tblStudents, studentUID);
            //}
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtLastPromotion.Text = DateTime.Now.ToString("MM-dd-yyyy");
        }

        private void dtLastPromotion_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                string kyuRank = ddlCurrentRank.SelectedValue.ToString();
                string lastPromotion = dtLastPromotion.Value.ToString("yyyy-MM-dd");
                string textBoxName = "";
                if (lastPromotion.Length > 0)
                    textBoxName = "_" + kyuRank.Substring(0, 3) + kyuRank.Substring(4, kyuRank.Length - 4);
                Control[] rankData = this.Controls.Find(textBoxName, true);
                rankData[0].Text = lastPromotion;
            }
            catch
            {

            }
        }

        private void gbxActiveFilter_Enter(object sender, EventArgs e)
        {

        }
    }
}