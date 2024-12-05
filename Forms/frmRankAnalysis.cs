using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DojoSidekick.Forms
{
    public partial class frmRankAnalysis : Form
    {
        public frmRankAnalysis()
        {
            InitializeComponent();
        }

        private void frmRankAnalysis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dojoSidekickData.tblStudentsByRank' table. You can move, or remove it, as needed.
            this.tblStudentsByRankTableAdapter.Fill(this.dojoSidekickData.tblStudentsByRank);

        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.Validate();
            this.tblStudentsByRankBindingSource.EndEdit();
            this.tblStudentsByRankTableAdapter.Update(this.dojoSidekickData.tblStudentsByRank);
            dataGridView1.Update();

        }
    }
}
