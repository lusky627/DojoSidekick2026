using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DojoSidekick
{
    public partial class frmManageVisitors : Form
    {
        public frmManageVisitors()
        {
            InitializeComponent();
        }

        private void frmActivateVisitor_Load(object sender, EventArgs e)
        {
            string sqlText;

            sqlText = "SELECT fullName, KidsClassPresent, AdultClassPresent, StudentID, StudentUID FROM vwstudentskidsadultclass WHERE MemberType = 6 and Status = 'Active' ORDER BY FullName";
            SqlDataAdapter da3 = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl3 = new DataTable();
            da3.Fill(tbl3);
            dgVisitors.DataSource = tbl3;


        }
    }
}
