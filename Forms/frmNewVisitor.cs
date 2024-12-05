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
using System.Security.Permissions;
using Org.BouncyCastle.Cms;

namespace DojoSidekick
{
    public partial class frmNewVisitor : Form
    {
        public frmNewVisitor()
        {
            InitializeComponent();
        }
        
       
        private void frmNewVisitor_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DojoSidekickData.tblDojos' table. You can move, or remove it, as needed.
            this.tblDojosTableAdapter.Fill(this.DojoSidekickData.tblDojos);
            // TODO: This line of code loads data into the 'DojoSidekickData.tblDojos' table. You can move, or remove it, as needed.
            this.tblDojosTableAdapter.Fill(this.DojoSidekickData.tblDojos);
            

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void refreshDojoDropdown()
        {
            this.tblDojosTableAdapter.Fill(this.DojoSidekickData.tblDojos);
            cbxDojo.Refresh();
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

        private void btnAddVisitor_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            int nextStudentID;

            nextStudentID = Functions.getMaxStudentID() + 1;

            appGlobals.currentConnection.Open();
            Guid rowguid = Guid.NewGuid();

            cmd.Parameters.AddWithValue("@studentUID",  rowguid);
            cmd.Parameters.AddWithValue("@firstname",   firstnameTextBox.Text);
            cmd.Parameters.AddWithValue("@lastname",    lastnameTextBox.Text);
            cmd.Parameters.AddWithValue("@newDojo",     cbxDojo.SelectedValue);
            cmd.Parameters.AddWithValue("@phone",       homePhoneTextBox.Text);
            cmd.Parameters.AddWithValue("@email",       emailTextBox.Text);
            cmd.Parameters.AddWithValue("@newID",       nextStudentID);

            cmd.CommandText = @"INSERT INTO tblStudents ( studentUID, studentID, firstname, lastname, dojoAffiliate, homePhone,  email, Type,   status) 
                                                 VALUES (@studentUID,    @newID,@firstname, @lastname,     @newDojo,    @phone, @email,    6, 'Active')";
            cmd.ExecuteNonQuery();

            appGlobals.currentConnection.Close();
            //frmSignIn signinForm = new frmSignIn();
            //signinForm.LoadLists(0,0);
            
            this.Close();

        }

        private void tblDojosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tblDojosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.DojoSidekickData);

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNewDojo_Click(object sender, EventArgs e)
        {
            frmNewDojo newDojoForm = new frmNewDojo();
            string newDojo = newDojoForm.createNewDojo();
            refreshDojoDropdown();
            setDojo(newDojo);
        }

      
    }
}
