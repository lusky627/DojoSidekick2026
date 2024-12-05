using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DojoSidekick
{
    public partial class frmNewDojo : Form
    {
        public frmNewDojo()
        {
            InitializeComponent();
        }

        private void btnAddDojo_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            
            appGlobals.currentConnection.Open();

                cmd.Parameters.AddWithValue("@newDojo", txtNewDojo.Text);
                cmd.Parameters.AddWithValue("@newCity", txtCity.Text);
        
                cmd.CommandText = "INSERT INTO tblDojos (dojoName,dojoCity) VALUES (@newDojo,@newCity)";
                cmd.ExecuteNonQuery();               

            appGlobals.currentConnection.Close();
            Forms.frmStudents3_small studentForm = new Forms.frmStudents3_small();
            studentForm.refreshDojoDropdown();
            this.Close();           

         }

        public string createNewDojo()
        {
            this.ShowDialog();
            string newDojo = txtNewDojo.Text;
            return newDojo;   
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
    }
}
