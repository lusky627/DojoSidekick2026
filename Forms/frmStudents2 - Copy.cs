using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DojoSidekick.Forms
{
    public partial class frmStudents2 : Form
    {
        public frmStudents2()
        {
            InitializeComponent();
        }

        private void frmStudents2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dojoSideKickData.tblstudents' table. You can move, or remove it, as needed.
            this.tblstudentsTableAdapter.Fill(this.dojoSideKickData.tblstudents);

            string sqlText = @"SELECT studentID, lastname + ',' + firstname as FullName 
                                FROM  tblStudents
                                ORDER BY lastname, firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;

            rbFilterActive.Checked = true;


        }

        private void studentSelectorFillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.tblstudentsTableAdapter.StudentSelectorFillBy(this.dojoSideKickData.tblstudents);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void dgStudentSelector_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgStudentSelector.CurrentRow != null)
                {
                    string studentID = dgStudentSelector.Rows[e.RowIndex].Cells["studentID"].Value.ToString();
                    
                    tblStudentsBindingSource.Filter = "studentID = " + studentID;
                }
            
            
            
        }

        private void rbFilterInactive_CheckedChanged(object sender, EventArgs e)
        {
            string sqlText = @"SELECT studentID, lastname + ', ' + firstname as FullName 
                                FROM  tblStudents
                                WHERE Status = 'Inactive'
                                ORDER BY lastname, firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;
        }

        private void rbFilterActive_CheckedChanged(object sender, EventArgs e)
        {
            string sqlText = @"SELECT studentID, lastname + ', ' + firstname as FullName 
                                FROM  tblStudents
                                WHERE Status = 'Active' 
                                ORDER BY lastname, firstname";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgStudentSelector.DataSource = tbl;
        }
    }
}
