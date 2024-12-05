using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace DojoSidekick
{
    public partial class frmAttendanceRankings : Form
    {
        public frmAttendanceRankings()
        {
            InitializeComponent();
        }

        private void frmAttendanceRankings_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Parse("1/1/" + DateTime.Now.Year.ToString());

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();


            string sqlText = @"select firstname, lastname, sum(hours) as hrsTotal
                                from vwAttendanceAnalysis  
                                where year = @year and month >=1 and eventcomments = 'Kids Class'
                                group by firstname, lastname, eventCode order by hrstotal desc";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;
            string selectedDate = dateTimePicker1.Value.ToString("yyyy");
            int selectedYear = int.Parse(selectedDate);

            da.SelectCommand.Parameters.AddWithValue("@year", selectedYear);
            DataTable tbl = new DataTable();
            da.Fill(tbl);
            dgKidsClass.DataSource = tbl;

            sqlText = @"select firstname, lastname, sum(hours) as hrsTotal
                        from vwAttendanceAnalysis  
                        where year = @year and month >= 1 and eventcomments = 'Adult Class'
                        group by firstname, lastname, eventCode order by hrstotal desc";

            da.SelectCommand.CommandText = sqlText;
            DataTable tbl2 = new DataTable();
            da.Fill(tbl2);
            dgAdultClass.DataSource = tbl2;

            appGlobals.currentConnection.Close();
        }
    }
}
