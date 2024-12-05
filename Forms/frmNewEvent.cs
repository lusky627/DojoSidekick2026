using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using DojoSidekick.Forms;

namespace DojoSidekick
{
    public partial class frmNewEvent : Form
    {
        public frmNewEvent()
        {
            InitializeComponent();
        }

        public void ShowNewPayment(string strStudentUID, string strStudentName, string strStudentID,int paymentType, decimal paymentAmount)
        {
            txtStudentUID.Text = strStudentUID;
            txtStudentID.Text = strStudentID;
            lblStudentName.Text = "Create New Event for " + strStudentName;
            this.tblEventCodesTableAdapter.Fill(this.DojoSidekickData.tblEventCodes);
            ddlEventType.Refresh();
            ddlEventType.SelectedIndex = paymentType;
            txtEventCodeStart.Text = paymentType.ToString();
            txtEventValue.Text = paymentAmount.ToString();
            this.ShowDialog();



        }
        public void ShowDialog(string strStudentUID, string strStudentName,string strStudentID)
        {
            txtStudentUID.Text = strStudentUID;
            txtStudentID.Text = strStudentID;
            lblStudentName.Text = "Create New Event for " + strStudentName;
            this.ShowDialog();
        }
        private void frmNewEvent_Load(object sender, EventArgs e)
        {
            this.tblEventCodesTableAdapter.Fill(this.DojoSidekickData.tblEventCodes);
           

            lblEventData.Visible = true;
            dtNextDueDate.Visible = false;
            lblNextDueDate.Visible = false;
            lblHours.Visible = true;
            txtHours.Visible = true;
            dtEventDate.Value = DateTime.Now;
            lblEventValue.Text = "Amount Paid:";

            tblEventCodesBindingSource.Filter = "eventType > 1";
            if (txtEventCodeStart.Text != "")
            {
                ddlEventType.SelectedIndex = Convert.ToInt16(txtEventCodeStart.Text);
                //txtEventCodeStart.Text = "";
            }
            
        }



        private void fillBy_SortByDescriptionToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                //this.tblEventCodesTableAdapter.FillBy_SortByDescription(this.dbLebanonDojoDataSet.tblEventCodes);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            DataRowView drv = (DataRowView)ddlEventType.SelectedItem;
            int selectedValue = (int)drv.Row.ItemArray[0];

            appGlobals.currentConnection.Open();
            cmd.Parameters.AddWithValue("@studentID", txtStudentID.Text);
            cmd.Parameters.AddWithValue("@studentUID", txtStudentUID.Text);
            cmd.Parameters.AddWithValue("@eventDate", dtEventDate.Text);

            cmd.Parameters.AddWithValue("@eventValue",txtEventValue.Text);
            cmd.Parameters.AddWithValue("@eventData", txtEventData.Text);
            cmd.Parameters.AddWithValue("@eventComment", txtComment.Text);
            cmd.Parameters.AddWithValue("@eventCode", selectedValue);
            cmd.Parameters.AddWithValue("@nextPmtDue",  dtNextDueDate.Value.ToString("yyyy/MM/dd"));

            string hrsText = txtHours.Text;
            if (hrsText == "")
                hrsText = "0.0";
            cmd.Parameters.AddWithValue("@hrs", hrsText);
            //cmd.Parameters.Add("@hrs", MySql.Data.MySqlClient.MySqlDbType.VarChar).Value = hrsText;

            if (selectedValue == 23 || selectedValue == 24 || selectedValue == 25)
            {
                cmd.CommandText = "INSERT INTO tblevents  ( StudentID,  StudentUID,  EventDate,  eventData, EventComments,  EventCode, InstructionHours, paymentAmount) ";
                cmd.CommandText += "VALUES                (@StudentID, @StudentUID, @eventDate, @eventData, @eventComment, @eventCode,             @hrs,   @eventValue) ";
                cmd.ExecuteNonQuery();
            }
            else
            {
                cmd.CommandText = "INSERT INTO tblevents  ( StudentID,  StudentUID,  EventDate,  eventData, EventComments,  EventCode, InstructionHours,  eventValue) ";
                cmd.CommandText += "VALUES                (@StudentID, @StudentUID, @eventDate, @eventData, @eventComment, @eventCode,             @hrs, @eventValue) ";
                cmd.ExecuteNonQuery();

            }

            if ( (int) ddlEventType.SelectedValue == 24 || (int) ddlEventType.SelectedValue == 25 || (int) ddlEventType.SelectedValue == 23)
            {
                cmd.CommandText = "UPDATE tblStudents SET NextPaymentDue = @nextPmtDue WHERE studentID = @studentID";
                cmd.ExecuteNonQuery();
            }
            
            appGlobals.currentConnection.Close();
            this.Close();

            //var result = MessageBox.Show("Event Successfully Created...");


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ddlEventType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            if (comboBox.SelectedIndex > -1)
            {
                int selectedEventCode = (int)ddlEventType.SelectedValue;
                //DateTime dtNow = DateTime.Now;
                DateTime dtNow = dtEventDate.Value;

                if (selectedEventCode == 23 || selectedEventCode == 24 || selectedEventCode == 25)
                {
                    lblEventData.Visible = false;
                    dtNextDueDate.Visible = true;
                    lblNextDueDate.Visible = true;
                    lblHours.Visible = false;
                    txtHours.Visible = false;
                    txtMonths.Visible = true;
                    txtMonthly.Visible = true;
                    lblMonths.Visible = true;
                    lblMontly.Visible = true;


                    lblEventValue.Text = "Amount Paid:";

                    if (ddlEventType.Text == "06-month Payment")
                    {
                        dtNextDueDate.Value = dtNow.AddMonths(6);
                        txtMonths.Text = "6";
                    }
                    else
                    {
                        dtNextDueDate.Value = dtNow.AddMonths(12);
                        txtMonths.Text = "12";
                    }
                    

                    

                    txtComment.Text = dtNow.ToString("MMM") + "-" + dtNow.ToString("yy") + " to " + dtNextDueDate.Value.ToString("MMM") + "-" + dtNextDueDate.Value.ToString("yy");

                }
                else if (selectedEventCode == 26 || selectedEventCode == 27)
                {
                    txtHours.Text = "1.5";
                    lblEventData.Visible = false;
                    lblNextDueDate.Visible = false;
                    dtNextDueDate.Visible = false;
                    lblHours.Visible = true;
                    txtHours.Visible = true;
                    txtMonths.Visible = false;
                    txtMonthly.Visible = false;
                    lblMonths.Visible = false;
                    lblMontly.Visible = false;

                    lblEventValue.Text = "Event Value:";
                    if (selectedEventCode == 26)
                        txtComment.Text = "Kids Class";
                    else
                        txtComment.Text = "Adult Class";
                    
                }
                else
                {
                    lblEventData.Visible = true;
                    lblNextDueDate.Visible = false;
                    dtNextDueDate.Visible = false;
                    lblHours.Visible = true;
                    txtHours.Visible = true;
                    txtMonths.Visible = false;
                    txtMonthly.Visible = false;
                    lblMonths.Visible = false;
                    lblMontly.Visible = false;

                    lblEventValue.Text = "Event Value:";
                }


                

            }

        }

        private void frmNewEvent_Shown(object sender, EventArgs e)
        {
           // ddlEventType.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ddlEventType.SelectedIndex = 4;
        }

        private void dtEventDate_ValueChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)ddlEventType;
            ddlEventType_SelectedIndexChanged(comboBox, e);
        }

        private void txtMonthly_TextChanged(object sender, EventArgs e)
        {
            if (txtMonths.Text != "" && txtMonthly.Text != "")
                txtEventValue.Text = Convert.ToString(Convert.ToDecimal(txtMonths.Text) * Convert.ToDecimal(txtMonthly.Text));
        }

        private void txtMonths_TextChanged(object sender, EventArgs e)
        {
            if (txtMonthly.Text != "" && txtMonths.Text != "")
                txtEventValue.Text = Convert.ToString(Convert.ToDecimal(txtMonths.Text) * Convert.ToDecimal(txtMonthly.Text));
        }
    }
}
