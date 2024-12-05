using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;





namespace DojoSidekick
{
    public partial class frmStudentReview : Form
    {
        public frmStudentReview()
        {
            InitializeComponent();
            
            
        }

        public void ShowDialog(string strStudentUID)
        {
            txtStudentUID.Text = strStudentUID;
            //ddlSelectStudent.SelectedValue = strStudentUID;

            this.ShowDialog();
        }

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void frmStudentReview_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dojoSideKickData.tblstudents' table. You can move, or remove it, as needed.
            //this.tblstudentsTableAdapter.Fill(this.dojoSideKickData.tblstudents);
            // TODO: This line of code loads data into the 'dbLebanonDojoDataSet.dtStudentsOnly' table. You can move, or remove it, as needed.
            //this.dtStudentsOnlyTableAdapter.Fill(this.dbLebanonDojoDataSet.dtStudentsOnly);

            appGlobals.currentConnection.Open();

            SqlCommand sqlCmd = new SqlCommand("SELECT concat(lastname,', ',firstname) as FullName, studentUID FROM tblStudents WHERE status = 'Active' ORDER BY lastname, firstname", appGlobals.currentConnection);
            SqlDataReader sqlReader = sqlCmd.ExecuteReader();
            while (sqlReader.Read())
            {
                ComboboxItem item = new ComboboxItem();
                item.Text = sqlReader["FullName"].ToString();
                item.Value = sqlReader["StudentUID"].ToString();

                ddlSelectStudent.Items.Add(item);
            }

            sqlReader.Close();

            appGlobals.currentConnection.Close();

            dtStudentsOnlyBindingSource.Filter = "Status = 'Active'";

            
            Color[] graphColors = new Color[] { Color.Green, Color.Orange, Color.Gold, Color.Red, Color.Gray, Color.DarkRed, Color.LightBlue, Color.LightGray };
            
            uchtKidsAttendance.ColorModel.CustomPalette = graphColors;
            uchtAdultAttendance.ColorModel.CustomPalette = graphColors;
            
            // Set student dropdown if parmaeter passed to window
            string studentUID = txtStudentUID.Text;
            int i = 0;
            if (txtStudentUID.Text != "")
            {
               foreach(object item in ddlSelectStudent.Items)
                    {
                        DataRowView row = item as DataRowView;
                        Debug.Print ( row["FullName"].ToString());
                        Debug.Print ( row["stUID"].ToString());
                        if (row["stUID"].ToString() == studentUID)
                        {
                            ddlSelectStudent.SelectedIndex = i;
                            break;
                        }
                        else
                            i++;
                    }
                
            }

            this.dtStudentsOnlyBindingSource.Filter = "StUID = 'f2816b28-fb1c-11e5-90e8-00ffb04b0039'";
            updateAttendance();
            

        }

        private void updateAttendance()
        {
            appGlobals.currentConnection.Open();

            // Instructor
            string sqlText = "SELECT  concat(month,'/',Year) as MonthYear,  Classes, ClassesMissed FROM vwattendanceanalysispercent WHERE StudentUID = @stUID AND eventCode = 26";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;
      
            da.SelectCommand.Parameters.AddWithValue("@stUID", ddlSelectStudent.SelectedValue);

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            if (tbl.Rows.Count > 0)
            {
                uchtKidsAttendance.Width = 1031;
                uchtKidsAttendance.Visible = true;
                dgKidsAttendance.Visible = true;
                ulblNoKidsData.Visible = false;
                uchtKidsAttendance.Width = 1031;
                uchtKidsByClass.Visible = false;
                uchtAdultAttendance.Visible = false;

                pnlCover.Visible = false;

                dgKidsAttendance.DataSource = tbl;
                uchtKidsAttendance.DataSource = tbl;
                uchtKidsAttendance.DataBind();
                dgKidsAttendance.Columns[1].Width = 50;
                dgKidsAttendance.Columns[2].Width = 100;
                dgKidsAttendance.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgKidsAttendance.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgKidsAttendance.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else
            {
                uchtKidsAttendance.Visible = false;
                dgKidsAttendance.Visible = false;
                ulblNoKidsData.Visible = true;
            }
           

            sqlText = "SELECT  concat(month,'/',Year) as MonthYear,  Classes, ClassesMissed FROM vwattendanceanalysispercent WHERE StudentUID = @stUID AND eventCode = 27";

            SqlDataAdapter da2 = new SqlDataAdapter("", appGlobals.currentConnection);
            da2.SelectCommand.CommandText = sqlText;
            da2.SelectCommand.Parameters.AddWithValue("@stUID", ddlSelectStudent.SelectedValue);

            DataTable tbl2 = new DataTable();
            da2.Fill(tbl2);
            if (tbl2.Rows.Count > 0)
            {
                uchtAdultAttendance.Width = 1031;
                uchtAdultAttendance.Visible     = true;
                ulblNoAdultData.Visible         = true;
                dgAdultAttendance.Visible       = true;

                uchtAdultByClass.Visible = false;
                uchtKidsByClass.Visible = false;

                dgAdultAttendance.DataSource = tbl2;
                uchtAdultAttendance.DataSource = tbl2;
                uchtAdultAttendance.DataBind();
                dgAdultAttendance.Columns[1].Width = 50;
                dgAdultAttendance.Columns[2].Width = 100;
                dgAdultAttendance.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgAdultAttendance.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgAdultAttendance.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else
            {
                uchtAdultAttendance.Visible = false;
                dgAdultAttendance.Visible = false;
                ulblNoAdultData.Visible = true;
            }


            SqlCommand sqlCmd = new SqlCommand("SELECT * FROM vwattendanceaverages WHERE studentUID = @stUID", appGlobals.currentConnection);
            sqlCmd.Parameters.AddWithValue("@stUID", ddlSelectStudent.SelectedValue);
            SqlDataReader sqlReader = sqlCmd.ExecuteReader();
            while(sqlReader.Read())
            {
                if (sqlReader["eventCode"].ToString() == "26")
                {
                    txtAvgKidsClasses.Text = string.Format(sqlReader["AvgClasses"].ToString(),"0.0");
                    txtAvgKidsHrs.Text = string.Format(sqlReader["AvgHrs"].ToString(),"0.0");
                    txtAvgKidsMissed.Text =string.Format( sqlReader["AvgMissed"].ToString(),"0.0");
                    txtTotalKidsHrs.Text = string.Format(sqlReader["TotHrs"].ToString(), "0.0");
                    
                }
                if (sqlReader["eventCode"].ToString() == "27")
                {
                    txtAvgAdultClasses.Text = string.Format(sqlReader["AvgClasses"].ToString(),"0.0");
                    txtAvgAdultHrs.Text = string.Format(sqlReader["AvgHrs"].ToString(),"0.0");
                    txtAvgAdultMissed.Text = string.Format(sqlReader["AvgMissed"].ToString(), "0.0");
                    txtTotalAdultHrs.Text = string.Format(sqlReader["TotHrs"].ToString(), "0.0");
                }
            }

            //uchtAdultByClass.Visible    = true;
            //uchtAdultAttendance.Visible = true;
            //uchtAdultByMonth.Visible    = true;
            //uchtKidsAttendance.Visible  = true;
            //uchtKidsByClass.Visible     = true;
            //dgAdultAttendance.Visible   = true;
            //dgKidsAttendance.Visible    = true;
            //dgAdultByMonth.Visible      = true;
            //dgKidsByClass.Visible       = true;


            //uchtAdultAttendance.ColumnChart.ChartComponent.Series[0].Label = "InsertNewLabelHere";

            appGlobals.currentConnection.Close();

        }

        private void updateClassAttendance()
        {
            appGlobals.currentConnection.Open();

            // Kids Class Monthly Summary
            string sqlText = @" SELECT       CONCAT(MONTH(tblevents.EventDate), '-', YEAR(tblevents.EventDate)) AS MonthYear, 
                                sum(CASE WHEN tblmembertypes.TypeGroup = 'Student' THEN 1 ELSE 0 END )as StudentAttendance,
                                sum(CASE WHEN tblmembertypes.TypeGroup = 'Black Belt' THEN 1 ELSE 0 END )as BlackBeltAttendance
                                
                                FROM            tblevents INNER JOIN
                                                         tblstudents ON tblevents.StudentUID = tblstudents.StudentUID INNER JOIN
                                                         tblmembertypes ON tblstudents.Type = tblmembertypes.TypeID
                                where tblevents.EventDate > '2016/01/01' AND tblevents.eventCode = 26
                                GROUP BY MONTH(tblevents.eventdate), YEAR(tblevents.eventdate)
                                ORDER BY MonthYear
                                ";

            SqlDataAdapter da = new SqlDataAdapter("", appGlobals.currentConnection);
            da.SelectCommand.CommandText = sqlText;            

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            if (tbl.Rows.Count > 0)
            {
                uchtAdultAttendance.Width = 519;
                uchtKidsAttendance.Visible = true;
                dgKidsAttendance.Visible = true;
                ulblNoKidsData.Visible = false;

                pnlCover.Visible = true;
                uchtKidsByClass.Visible = true;
                uchtAdultAttendance.Visible = true;



                uchtKidsAttendance.TitleTop.Text = "Kids Class by Month";

                uchtKidsAttendance.Width = 519;
                uchtKidsAttendance.Data.ResetRowLabelsColumn();
                uchtKidsAttendance.Data.RowLabelsColumn = -1;
                dgKidsAttendance.DataSource = tbl;
                uchtKidsAttendance.DataSource = tbl;
                uchtKidsAttendance.DataBind();

                dgKidsAttendance.Columns[1].Width = 50;
                //dgKidsAttendance.Columns[2].Width = 100;
                dgKidsAttendance.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgKidsAttendance.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgKidsAttendance.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else
            {
                uchtKidsAttendance.Visible = false;
                dgKidsAttendance.Visible = false;
                ulblNoKidsData.Visible = true;
            }

 
            //Kids Class Attendance by class
            sqlText = @" SELECT       tblevents.EventDate, 
            sum(CASE WHEN tblmembertypes.TypeGroup = 'Student' THEN 1 ELSE 0 END )as StudentAttendance,
            sum(CASE WHEN tblmembertypes.TypeGroup = 'Black Belt' THEN 1 ELSE 0 END )as BlackBeltAttendance
                                
            FROM            tblevents INNER JOIN
                                        tblstudents ON tblevents.StudentUID = tblstudents.StudentUID INNER JOIN
                                        tblmembertypes ON tblstudents.Type = tblmembertypes.TypeID
            where tblevents.EventDate > '2016/01/01' AND tblevents.eventCode = 26
            GROUP BY tblevents.eventdate
            ORDER BY tblevents.eventdate";

            SqlDataAdapter da2 = new SqlDataAdapter("", appGlobals.currentConnection);
            da2.SelectCommand.CommandText = sqlText;            

            DataTable tbl2 = new DataTable();
            da2.Fill(tbl2);
            if (tbl2.Rows.Count > 0)
            {

                uchtKidsByClass.TitleTop.Text = "Kids Attendance by Class";
                uchtKidsByClass.Visible = true;
                uchtKidsByClass.Data.ResetRowLabelsColumn();
                uchtKidsByClass.Data.RowLabelsColumn = -1;
                uchtKidsByClass.DataSource = tbl2;
                dgKidsByClass.DataSource = tbl2;
                uchtKidsByClass.DataBind();
              
            }
            else
            {
                uchtKidsByClass.Visible = false;
                uchtKidsByClass.Visible = false;
                //ulblNoKidsData.Visible = true;
            }


            // Adult Class Monthly Summary
            sqlText = @" SELECT       CONCAT(MONTH(tblevents.EventDate), '-', YEAR(tblevents.EventDate)) AS MonthYear, 
                                sum(CASE WHEN tblmembertypes.TypeGroup = 'Student' THEN 1 ELSE 0 END )as StudentAttendance,
                                sum(CASE WHEN tblmembertypes.TypeGroup = 'Black Belt' THEN 1 ELSE 0 END )as BlackBeltAttendance
                                
                                FROM            tblevents INNER JOIN
                                                         tblstudents ON tblevents.StudentUID = tblstudents.StudentUID INNER JOIN
                                                         tblmembertypes ON tblstudents.Type = tblmembertypes.TypeID
                                where tblevents.EventDate > '2016/01/01' AND tblevents.eventCode = 27
                                GROUP BY MONTH(tblevents.eventdate), YEAR(tblevents.eventdate)
                                ORDER BY MonthYear
                                ";

            SqlDataAdapter da3 = new SqlDataAdapter("", appGlobals.currentConnection);
            da3.SelectCommand.CommandText = sqlText;

            DataTable tbl3 = new DataTable();
            da3.Fill(tbl3);
            if (tbl3.Rows.Count > 0)
            {

                uchtAdultAttendance.TitleTop.Text = "Adult Class by Month";
                uchtAdultAttendance.Visible = true;
                dgAdultByMonth.Visible = true;
                ulblNoAdultData.Visible = false;
                uchtAdultAttendance.Data.ResetRowLabelsColumn();
                uchtAdultAttendance.Data.RowLabelsColumn = -1;
                uchtAdultAttendance.DataSource = tbl3;
                dgAdultByMonth.DataSource = tbl3;
                uchtAdultAttendance.DataBind();

                dgAdultByMonth.Columns[1].Width = 50;
                //dgKidsAttendance.Columns[2].Width = 100;
                dgAdultByMonth.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgKidsAttendance.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgKidsAttendance.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else
            {
                uchtAdultAttendance.Visible = false;
                dgAdultByMonth.Visible = false;
                ulblNoAdultData.Visible = true;
            }


            //Adult Class Attendance by class
            sqlText = @" SELECT       tblevents.EventDate, 
            sum(CASE WHEN tblmembertypes.TypeGroup = 'Student' THEN 1 ELSE 0 END )as StudentAttendance,
            sum(CASE WHEN tblmembertypes.TypeGroup = 'Black Belt' THEN 1 ELSE 0 END )as BlackBeltAttendance
                                
            FROM            tblevents INNER JOIN
                                        tblstudents ON tblevents.StudentUID = tblstudents.StudentUID INNER JOIN
                                        tblmembertypes ON tblstudents.Type = tblmembertypes.TypeID
            where tblevents.EventDate > '2016/01/01' AND tblevents.eventCode = 27
            GROUP BY tblevents.eventdate
            ORDER BY tblevents.eventdate";

            SqlDataAdapter da4 = new SqlDataAdapter("", appGlobals.currentConnection);
            da4.SelectCommand.CommandText = sqlText;

            DataTable tbl4 = new DataTable();
            da4.Fill(tbl4);
            if (tbl4.Rows.Count > 0)
            {
                uchtAdultByClass.TitleTop.Text = "Adult Attendance by Class";
                uchtAdultByClass.Visible = true;
                uchtAdultByClass.Data.ResetRowLabelsColumn();
                uchtAdultByClass.Data.RowLabelsColumn = -1;
                uchtAdultByClass.DataSource = tbl4;
                uchtAdultByClass.DataSource = tbl4;
                uchtAdultByClass.DataBind();

            }
            else
            {
                uchtAdultByClass.Visible = false;
                uchtAdultByClass.Visible = false;
                //ulblNoKidsData.Visible = true;
            }




            appGlobals.currentConnection.Close();

        }
       
        private void ddlSelectStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            updateAttendance();
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClassInfo_Click(object sender, EventArgs e)
        {
            updateClassAttendance();
        }

        private void btnStudentInfo_Click(object sender, EventArgs e)
        {
            updateAttendance();
        }

        

       
    }
}
