using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DojoSidekick
{
    public partial class frmAdvancePaymentStudents : Form
    {
        public frmAdvancePaymentStudents()
        {
            InitializeComponent();
        }

        private void frmAdvancePaymentStudents_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dojoSidekickData.tblstudents' table. You can move, or remove it, as needed.

            this.tblAdvancePaymentTableAdapter.Fill(this.dojoSidekickData.tblAdvancePayment);
            this.tblstudentsTableAdapter.FillByPaymentType(this.dojoSidekickData.tblstudents);
         
            
        }

        private void tblAdvancePaymentDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.tblAdvancePaymentBindingSource.EndEdit();
            //this.tblAdvancePaymentTableAdapter.Update(this.dojoSidekickData.tblAdvancePayment);
            this.tblAdvancePaymentDataGridView.Refresh();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
