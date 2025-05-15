using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Syncfusion.WinForms.DataGrid;
using Syncfusion.WinForms.DataGrid.Events;
using System.Windows.Forms.DataVisualization.Charting;


namespace DojoSidekick
{
    public partial class frmSetup : Form
    {
        public Dictionary<string, string> setupDataDict = new Dictionary<string, string>();
       

        public frmSetup()
        {
            InitializeComponent();
        }


        private void frmSetup_Load(object sender, EventArgs e)
        {
            lblBaseDirectory.Text = System.AppDomain.CurrentDomain.BaseDirectory;
            lblExecutablePath.Text = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            btnListLocalBackups_Click(sender, e);
            //lblConnectionString.Text = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.dbLebanonDojoConnectionStringLocal"].ConnectionString;
            loadAllSetup();
            getScreenInfo();
            loadSetupGrid();
            populateControls();

        }

        private void populateControls()
        {
            txtSlideshowWidth.Text       = appGlobals.slideshowWidth.ToString();
            txtSlideshowHeight.Text      = appGlobals.slideshowHeight.ToString();
            cbxSlideshowMaximize.Checked = appGlobals.slideshowMaximized;
            if (cbxSlideshowMaximize.Checked )
            {
                txtSlideshowWidth.Enabled = false;
                txtSlideshowHeight.Enabled = false;
            }
            else
            {
                txtSlideshowWidth.Enabled = true;
                txtSlideshowHeight.Enabled = true;
            }
            txtSlideshowX.Text           = appGlobals.slideshowXLocation.ToString();
            txtSlideshowY.Text           = appGlobals.slideshowYLocation.ToString();
            txtSlideshowURL.Text         = appGlobals.slideshowURL.ToString();
            cbxTimerMaximized.Checked = appGlobals.timerMaximized;
            if (cbxTimerMaximized.Checked)
            {
                txtTimerHeight.Enabled = false;
                txtTimerWidth.Enabled = false;
            }
            else
            {
                txtTimerWidth.Enabled = true;
                txtTimerHeight.Enabled = true;
            }
            txtTimerX.Text               = appGlobals.timerXLocation.ToString();
            txtTimerY.Text               = appGlobals.timerYLocation.ToString();
            txtTimerWidth.Text           = appGlobals.timerWidth.ToString();
            txtTimerHeight.Text          = appGlobals.timerHeight.ToString();
            txtAudioPlayer.Text          = appGlobals.audioPlayer.ToString();

        }


        private void loadSetupGrid()
        {
            

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            cmd.CommandText = "SELECT setupParameter, setupValueString FROM tblSetup";
            DataTable dt = new DataTable();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            sfDataGrid1.DataSource = dt;
            sfDataGrid1.Columns[0].Width = 200;
            sfDataGrid1.Columns[1].Width = 600;
            sfDataGrid1.Columns[0].HeaderText = "Col 1";
            sfDataGrid1.Columns[1].HeaderText = "col2";
            
            appGlobals.currentConnection.Close();
            da.Dispose();
        }

        private void loadAllSetup()
        {

            //SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            //if (appGlobals.currentConnection.State == ConnectionState.Closed)
            //    appGlobals.currentConnection.Open();

            //cmd.CommandText = "SELECT setupParameter,setupValueString FROM tblSetup";
            //SqlDataReader rdr = cmd.ExecuteReader();
            //setupDataDict.Clear();

            //while (rdr.Read())
            //{
            //    setupDataDict.Add(rdr["setupParameter"].ToString(),rdr["setupValueString"].ToString());                
            //}
            //rdr.Close();
            //appGlobals.currentConnection.Close();
        }


        private void getScreenInfo()
        {
            Screen[] screens = Screen.AllScreens;
            string screenList = "";
            int screenCount = 1;

            foreach (Screen screen in screens)
            {
                screenList += "Screen " + screenCount.ToString() + " - " + screen.Bounds.X + ","  + screen.Bounds.Y + " - " + screen.Bounds.Width + " x " + screen.Bounds.Height + "\n";
                screenCount ++;
            }
            rtbScreensResult.Text = screenList;            
        }


        private void btnExportAttendance_Click(object sender, EventArgs e)
        {
            progBar.Visible = true;
            progBar.Value = 10;

            appGlobals.currentConnection.Open();

            string sqlText = "SELECT * FROM tblEvents";
            SqlDataAdapter da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            
            DataTable tbl = new DataTable();
            da.Fill(tbl);
            progBar.Value = 20;

            StringBuilder sb = new StringBuilder();

            IEnumerable<string> columnNames = tbl.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join("~", columnNames));
            int rowCnt = tbl.Rows.Count;

            double increment = 20 / rowCnt;

            foreach (System.Data.DataRow row in tbl.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join("~", fields));

            }

            appGlobals.currentConnection.Close();
            string fileLocation = ddlExportLocation.Text + txtExportFilename.Text;
            File.WriteAllText(fileLocation, sb.ToString());


            // *** Upload Students table
            sqlText = "SELECT * FROM tblStudents ";
            da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);

            tbl = new DataTable();
            da.Fill(tbl);
            rowCnt = tbl.Rows.Count;
            increment = 20 / rowCnt;
            sb.Clear();

            columnNames = tbl.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join("~", columnNames));

            foreach (System.Data.DataRow row in tbl.Rows)
            {
                progBar.Value = Convert.ToInt32(progBar.Value + increment);
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join("~", fields));
            }

            progBar.Value = 80;
            fileLocation = fileLocation = ddlExportLocation.Text + txtExportStudentFilename.Text;
            File.WriteAllText(fileLocation, sb.ToString());

            MessageBox.Show("Export Complete");
            progBar.Visible = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Functions.navigateForm("DojoSidekick Main");
            this.Close();
        }

        private void btnExportToWeb_Click(object sender, EventArgs e)
        {
            progBar.Visible = true;
            progBar.Value = 10;

            appGlobals.currentConnection.Open();

            // *** Upload Events table
            string sqlText = "SELECT * FROM tblEvents ";
            SqlDataAdapter da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);
            DataTable tbl = new DataTable();
            da.Fill(tbl);
            progBar.Value = 20;


            StringBuilder sb = new StringBuilder();

            IEnumerable<string> columnNames = tbl.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join("~", columnNames));
            progBar.Value = 30;
            int rowCnt = tbl.Rows.Count;
            double increment = 20 / rowCnt;

            foreach (System.Data.DataRow row in tbl.Rows)
            {
                progBar.Value = Convert.ToInt32(progBar.Value + increment);

                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join("~", fields));
            }


            appGlobals.currentConnection.Close();
            string fileLocation = "C:\\temp\\tblEvents.csv";
            File.WriteAllText(fileLocation, sb.ToString());

            WebClient client = new WebClient();
            client.Credentials = new NetworkCredential("dojosidekick@thelebanondojo.com", "Isshinryu!1");

            client.UploadFile("ftp://thelebanondojo.com/" + txtExportFilename.Text, "STOR", "C:\\temp\\tblEvents.csv");


            // *** Upload Students table
            sqlText = "SELECT * FROM tblStudents ";
            da = new SqlDataAdapter(sqlText, appGlobals.currentConnection);

            tbl = new DataTable();
            da.Fill(tbl);

            sb.Clear();

            columnNames = tbl.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join("~", columnNames));
            rowCnt = tbl.Rows.Count;
            increment = 20 / rowCnt;

            foreach (System.Data.DataRow row in tbl.Rows)
            {
                progBar.Value = Convert.ToInt32(progBar.Value + increment);
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join("~", fields));
            }

            fileLocation = "C:\\temp\\students.csv";
            File.WriteAllText(fileLocation, sb.ToString());

            progBar.Value = 80;
            client.UploadFile("ftp://thelebanondojo.com/" + txtExportStudentFilename.Text, "STOR", "C:\\temp\\students.csv");
            MessageBox.Show("Upload Complete");
            progBar.Visible = false;

        }

   

        private void btnSyncDB_Click(object sender, EventArgs e)
        {
            /**
             * Abstract:
             * Sync Events:
             * 1) Find max event date from web
             * 2) Find max local event data
             * 3) If web has max:
             *      Select records from web
             *      Loop through, inserting each to local db
             * 4) If Local has max:
             *      Select records from local
             *      Loop through, inserting each to remote db
             * 5) If equal, do nothing
             * **/

            string sqlText = "SELECT max(EventDate) FROM tblevents ";
            string insertSQL = "INSERT INTO tblEvents (ID, EventCode, EventDate, StudentID, InstructionHours, EventUID, StudentUID) ";
            insertSQL += "                   VALUES  (?ID,?EventCode,?EventDate,?StudentID,?InstructionHours,?EventUID,?StudentUID)";
            string strRemoteDate;

            DateTime dtLastEventLocal;
            DateTime dtLastEventRemote;
            DateTime dtNow = DateTime.Now;

            DataTable tblLocalDate = new DataTable();
            DataTable tblRemoteDate = new DataTable();
            DataTable tblLocalEvents = new DataTable();
            DataTable tblRemoteEvents = new DataTable();

            SqlDataAdapter localDataAdapter = new SqlDataAdapter(sqlText, appGlobals.localConnection);
            SqlDataAdapter remoteDataAdapter = new SqlDataAdapter(sqlText, appGlobals.remoteConnection);

            SqlCommand cmd = new SqlCommand(insertSQL, appGlobals.remoteConnection);

            // Open connections
            appGlobals.localConnection.Open();
            appGlobals.remoteConnection.Open();


            // Get Local and remote max dates
            localDataAdapter.Fill(tblLocalDate);
            remoteDataAdapter.Fill(tblRemoteDate);

            dtLastEventLocal = (DateTime)tblLocalDate.Rows[0][0];
            txtLocalMaxDate.Text = dtLastEventLocal.ToString();

            strRemoteDate = tblRemoteDate.Rows[0][0].ToString();
            if (strRemoteDate == "")
            {
                strRemoteDate = "1900/01/01";
            }

            dtLastEventRemote = Convert.ToDateTime(strRemoteDate);
            txtRemoteMaxDate.Text = dtLastEventRemote.ToString();

            // Cleanup
            tblRemoteDate.Dispose();
            tblLocalDate.Dispose();
            remoteDataAdapter.Dispose();
            localDataAdapter.Dispose();




            if (dtLastEventLocal < dtLastEventRemote)
            {
                Console.WriteLine("New Records present at remote db");


                remoteDataAdapter.SelectCommand.CommandText = "SELECT * FROM tblEvents WHERE EventDate > ?eventDate";
                remoteDataAdapter.SelectCommand.Parameters.Add("?eventDate", SqlDbType.Date).Value = dtLastEventLocal;

                remoteDataAdapter.Update(tblRemoteEvents);
                remoteDataAdapter.Fill(tblRemoteEvents);
            }

            else if (dtLastEventLocal > dtLastEventRemote)
            {   // New events present at LOCAL DB - Export local, update remote

                SqlDataAdapter localDataAdapter2 = new SqlDataAdapter(sqlText, appGlobals.localConnection);
                localDataAdapter2.SelectCommand.CommandText = "SELECT * FROM tblEvents WHERE EventDate > ?eventDate";
                localDataAdapter2.SelectCommand.Parameters.Add("?eventDate",SqlDbType.Date).Value = dtLastEventRemote;

                localDataAdapter2.Fill(tblLocalEvents);
                Console.WriteLine("New Records present at local db");

                cmd.Parameters.Add("?ID", SqlDbType.Int);
                cmd.Parameters.Add("?EventCode", SqlDbType.Int);
                cmd.Parameters.Add("?EventDate", SqlDbType.Date);
                cmd.Parameters.Add("?StudentID", SqlDbType.Int);
                cmd.Parameters.Add("?InstructionHours", SqlDbType.Decimal);
                cmd.Parameters.Add("?EventUID", SqlDbType.UniqueIdentifier);
                cmd.Parameters.Add("?StudentUID", SqlDbType.UniqueIdentifier);


                Console.WriteLine("Rows to Sync: " + tblLocalEvents.Rows.Count.ToString());
                progBar.Maximum = tblLocalEvents.Rows.Count;
                //int rowID = 0;
                int cnt = 0;
                foreach (System.Data.DataRow row in tblLocalEvents.Rows)
                {
                    Console.WriteLine(row["EventDate"].ToString() + "-" + row["EventComments"].ToString());


                    cmd.Parameters["?ID"].Value = row["ID"].ToString();
                    cmd.Parameters["?EventCode"].Value = Convert.ToInt16(row["EventCode"]);
                    cmd.Parameters["?EventDate"].Value = Convert.ToDateTime(row["EventDate"].ToString());
                    cmd.Parameters["?StudentID"].Value = Convert.ToInt16(row["StudentID"]);
                    cmd.Parameters["?InstructionHours"].Value = Convert.ToDecimal(row["InstructionHours"]);
                    cmd.Parameters["?EventUID"].Value = row["EventUID"].ToString();
                    cmd.Parameters["?StudentUID"].Value = row["StudentUID"].ToString();
                    cmd.ExecuteNonQuery();
                    cnt += 1;
                    Console.WriteLine("Current Row: " + cnt.ToString());
                    progBar.Value = cnt;
                }


            }
            else
            {
                Console.WriteLine("Event Records Match");
            }

            // Update last sync date
            cmd.Connection = appGlobals.remoteConnection;
            cmd.CommandText = "UPDATE tblSetup SET lastSyncDate = ?now WHERE setupID = 1";
            cmd.Parameters.AddWithValue("?now", dtNow);
            cmd.ExecuteNonQuery();


            cmd.Connection = appGlobals.localConnection;
            cmd.ExecuteNonQuery();

            cmd.Dispose();

            appGlobals.localConnection.Close();
            appGlobals.remoteConnection.Close();

        }      

        private void btnListFTPFiles_Click(object sender, EventArgs e)
        {
            List<string> sourceFileList = new List<string>();
            string line = "";
            int lineLength = 0;
            string directoryRaw = "";
            FtpWebRequest sourceRequest;
            //string regex =
            //  @"^" +                          //# Start of line
            //  @"(?<dir>[\-ld])" +             //# File size          
            //  @"(?<permission>[\-rwx]{9})" +  //# Whitespace          \n
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<filecode>\d+)" +
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<owner>\w+)" +
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<group>\w+)" +
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<size>\d+)" +
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<month>\w{3})" +            //# Month (3 letters)   \n
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<day>\d{1,2})" +            //# Day (1 or 2 digits) \n
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<timeyear>[\d:]{4,5})" +    //# Time or year        \n
            //  @"\s+" +                        //# Whitespace          \n
            //  @"(?<filename>(.*))" +          //# Filename            \n
            //  @"$";                           //# End of line

            sourceRequest = (FtpWebRequest)WebRequest.Create("ftp://thelebanondojo.com/SQLBackups");
            sourceRequest.Credentials = new NetworkCredential("dojosidekick@thelebanondojo.com", "Isshinryu!1");
            sourceRequest.Method = WebRequestMethods.Ftp.ListDirectory;
            sourceRequest.UseBinary = true;
            sourceRequest.KeepAlive = false;
            sourceRequest.Timeout = -1;
            sourceRequest.UsePassive = true;
            FtpWebResponse sourceRespone = (FtpWebResponse)sourceRequest.GetResponse();
            //Creates a list(fileList) of the file names
            using (Stream responseStream = sourceRespone.GetResponseStream())
            {
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    line = reader.ReadLine();
                    while (line != null)
                    {
                        lineLength = line.Length;
                        if (lineLength > 5)
                        {
                            if (line.Substring(line.Length - 4, 4) == ".bak")
                            //    sourceFileList.Add(line);
                                directoryRaw += line + "|";
                            //var split = new Regex(regex).Match(line);
                            //string dir = split.Groups["dir"].ToString();
                            //string filename = split.Groups["filename"].ToString();
                            //string fileDate = split.Groups["timeyear"].ToString() + split.Groups["month"].ToString() + split.Groups["day"].ToString();

                            //bool isDirectory = !string.IsNullOrWhiteSpace(dir) && dir.Equals("d", StringComparison.OrdinalIgnoreCase);
                        }
                        line = reader.ReadLine();


                    }
                }

                string[] directoryList = directoryRaw.Split("|".ToCharArray());
                Array.Sort(directoryList);
                Array.Reverse(directoryList);
                lstFTPFiles.DataSource = directoryList;

            }


          


            
        }

        private void btnListLocalBackups_Click(object sender, EventArgs e)
        {
            string targetDirectory = ddlExportLocation.Text;
            if(Directory.Exists(targetDirectory))
            {
                string[] fileEntries = Directory.GetFiles(targetDirectory);
                string[] fileNames = new string[1000];
                int i = 0;
                string replacedFileName = "";
                foreach (string fileName in fileEntries)
                {
                    replacedFileName = fileName.Replace("\\", "/");
                    string[] fnArray = replacedFileName.Split('/');
                    fileNames[i] = fnArray[fnArray.Length - 1];
                    i++;
                }
                Array.Sort(fileNames);
                Array.Reverse(fileNames);
                lstLocalBackups.DataSource = fileNames;
            }
            

        }

        private void btnFullRestore_Click(object sender, EventArgs e)
        {
            string fileName = lstFTPFiles.SelectedItem.ToString();
            string folderLocation = ddlExportLocation.Text;
            WebClient client = new WebClient();
            client.Credentials = new NetworkCredential("dojosidekick@thelebanondojo.com", "Isshinryu!1");
            client.DownloadFile("ftp://thelebanondojo.com/SQLBackups/" + fileName, folderLocation + "_dl_" + fileName);
            btnListLocalBackups_Click(sender, e);
        }

        private void btnRestoreDB_Click(object sender, EventArgs e)
        {
            string folderLocation = ddlExportLocation.Text;
            if (lstLocalBackups.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a filename from the list on the left...", "No File Selected");
                return;
            }
            string fullFileName = folderLocation + lstLocalBackups.SelectedItem.ToString();
        
            DialogResult queryUser = MessageBox.Show("This will OVERWRITE the local DB COMPLETELY!!! \nAre you SURE you want to continue?", "Confirm Overwrite", MessageBoxButtons.YesNo);
            if (queryUser == DialogResult.Yes)
            {
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                    cmd.CommandText = String.Format("USE [MASTER];RESTORE DATABASE dbLebanonDojo FROM DISK = '{0}'", fullFileName);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception e2)
                {
                    MessageBox.Show("Error: " + e2.ToString());
                }
                finally
                {
                    if (appGlobals.currentConnection.State == ConnectionState.Open)
                        appGlobals.currentConnection.Close();
                }
                

                MessageBox.Show("Done", "Process Complete");
            }
        }


        private void txtExportFilename_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEditStudents_Click(object sender, EventArgs e)
        {

           

        }

        private void btnRefreshAttendance_Click(object sender, EventArgs e)
        {

            //refreshAttendance(string studentUID, string mode);
        }

        private void btnRefreshAllRank_Click(object sender, EventArgs e)
        {
            Functions.refreshALLRank();
        }

        private void btnFullBackupMSSQL_Click(object sender, EventArgs e)
        {
            DateTime backupTime = DateTime.Now;
            int year = backupTime.Year;
            int month = backupTime.Month;
            int day = backupTime.Day;
            int hour = backupTime.Hour;
            int minute = backupTime.Minute;
            int second = backupTime.Second;
            int ms = backupTime.Millisecond;

            string strMonth;
            string strDay;


            if (month < 10)
                strMonth = "0" + month.ToString();
            else
                strMonth = month.ToString();

            if (day < 10)
                strDay = "0" + day.ToString();
            else
                strDay = day.ToString();



            String tmestr = backupTime.ToString();
            string folderLocation = ddlExportLocation.SelectedItem.ToString();
            string fileName = System.Environment.MachineName + "-" + year + "-" + strMonth + "-" + strDay + "_" + hour + "-" + minute + "-" + second + "-" + ms + ".bak";
            string fullFileName = folderLocation + fileName;

            Directory.CreateDirectory(folderLocation); // If the directory already exists, this method does nothing.

            progBar.Value = 50;
            //string cmd = string.Format(@"-u{0} --routines --triggers -p{1} -h{2} {3} > {4}", "dbLebanonDojo", "Isshinryu1956!", "localhost", "dbLebanonDojo", tmestr);
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd  = new SqlCommand("", appGlobals.currentConnection);
            cmd.CommandText = String.Format("BACKUP DATABASE dbLebanonDojo TO DISK = '{0}'", fullFileName);
            cmd.ExecuteNonQuery();


            appGlobals.currentConnection.Close();

            //string cmd = "-udbLebanonDojo -pIsshinryu1956! --databases dbLebanonDojo -r " + fullFileName;
            //Process proc = Process.Start(folderLocation + "mysqldump.exe", cmd);
            //proc.WaitForExit();


            try
            {
                if (cbxUploadToFTP.Checked == true)
                {
                    progBar.Value = 75;
                    WebClient client = new WebClient();
                    client.Credentials = new NetworkCredential("dojosidekick@thelebanondojo.com", "Isshinryu!1");
                    client.UploadFile("ftp://thelebanondojo.com/SQLBackups/" + fileName, "STOR", fullFileName);
                    btnListFTPFiles_Click(sender, e);
                    MessageBox.Show("File " + fullFileName + " Upload to FTP Complete");
                }
                progBar.Value = 0;
            }
            catch (Exception ex)
            {
                progBar.Value = 0;
                MessageBox.Show("Could not connect to FTP: \n" + ex.ToString());
            }

        }

        private void btnResetActive_Click(object sender, EventArgs e)
        {
            
            
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            
            cmd.CommandText = @"UPDATE       TOP (100) PERCENT tblstudents
                                SET                Status = N'Inactive'
                                FROM            tblstudents INNER JOIN
                                                             (SELECT        StudentUID, MAX(EventDate) AS lastAttendDate
                                                               FROM            tblevents
                                                               WHERE        (EventCode = 26) OR
                                                                                         (EventCode = 27)
                                                               GROUP BY StudentUID) AS lastAttended ON tblstudents.StudentUID = lastAttended.StudentUID
                                WHERE        (lastAttended.lastAttendDate < DATEADD(month, - 6, GETDATE())) ";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"UPDATE       TOP (100) PERCENT tblstudents
                                SET                 Status = 'Active'
                                FROM            tblstudents INNER JOIN
                                                         tblevents ON tblstudents.StudentUID = tblevents.StudentUID
                                WHERE        (tblevents.EventCode = 26 OR
                                tblevents.EventCode = 27) AND (tblevents.EventDate > DATEADD(month, - 6, GETDATE()))";
            cmd.ExecuteNonQuery();


            cmd.CommandText = "SELECT count(studentID) as studentCount FROM tblstudents WHERE status = 'Active'";
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            string studentCount = rdr["studentCount"].ToString();
            
            MessageBox.Show(studentCount + " students updated to active status.","Update Complete");
            appGlobals.currentConnection.Close();

        }

        private void btnEmailTest_Click(object sender, EventArgs e)
        {
            Functions.sendGmail();
        }

        private void btnAdvancePayments_Click(object sender, EventArgs e)
        {
            frmAdvancePaymentStudents advancePaymentForm = new frmAdvancePaymentStudents();
            advancePaymentForm.ShowDialog();
        }

        private void btnRankAnalysis_Click(object sender, EventArgs e)
        {
            Form frmRankAnalysis = new Forms.frmRankAnalysis();
            frmRankAnalysis.ShowDialog();
        }

        private void btnBuildMaxAttendance_Click(object sender, EventArgs e)
        {
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
           
            cmd.CommandText = "DELETE FROM tblAttendanceMaxValues where year >= 2021";
            cmd.ExecuteNonQuery();


            cmd.Parameters.Add("@year", SqlDbType.Int);
            cmd.Parameters.Add("@month", SqlDbType.Int);
            cmd.Parameters.Add("@monthStart", SqlDbType.Date);
            cmd.Parameters.Add("@tuesdays", SqlDbType.Int);
            cmd.Parameters.Add("@thursdays", SqlDbType.Int);
            cmd.Parameters.Add("@classesMax", SqlDbType.Int);
            cmd.Parameters.Add("@hoursMax", SqlDbType.Real);

            cmd.CommandText = @"INSERT INTO tblattendancemaxvalues (Year, month, MonthStart, Tuesdays, Thursdays, ClassesMax, HoursMax)
                                VALUES                             (@year,@month , @monthStart, @tuesdays, @thursdays, @classesMax, @hoursMax)";


            int numTuesdays = 0;
            int numThursdays = 0;

            for (int year = 2021; year < 2050; year++)
            {
                for (int month = 1; month <= 12; month++)
                {
                    numTuesdays  = Functions.NumberOfParticularDaysInMonth(year, month, DayOfWeek.Tuesday);
                    numThursdays = Functions.NumberOfParticularDaysInMonth(year, month, DayOfWeek.Thursday);

                    cmd.Parameters["@year"].Value = year;
                    cmd.Parameters["@month"].Value = month;
                    cmd.Parameters["@tuesdays"].Value = numTuesdays;
                    cmd.Parameters["@thursdays"].Value = numThursdays;
                    cmd.Parameters["@classesMax"].Value = numTuesdays + numThursdays;
                    cmd.Parameters["@hoursMax"].Value = (numTuesdays + numThursdays) * 1.5;
                    cmd.Parameters["@monthStart"].Value = year.ToString() + "/" + month.ToString() + "/1";
                    cmd.ExecuteNonQuery();

                }


            }
            MessageBox.Show("Done...");
            appGlobals.currentConnection.Close();
        }

        private void rtbURL_TextChanged(object sender, EventArgs e)
        { 

        }

        private void txtSlideShowScreen_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSaveSlideshowSetup_Click(object sender, EventArgs e)
        {
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            cmd.CommandText = "UPDATE tblSetup SET slideshowScreen = @slideshowScreen, slideShowURL = @slideShowURL";
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            appGlobals.currentConnection.Close();



        }

        private void sfGridSetupParams_CurrentCellEditingComplete(object sender, EventArgs e)
        {


        }

        private void sfGridSetupParams_CurrentCellChanged(object sender, EventArgs e)
        {
            Console.WriteLine(e);
            }

        private void sfDataGrid1_CurrentCellEndEdit(object sender, CurrentCellEndEditEventArgs e)
        {
            Console.WriteLine(e.DataRow.ToString());
            var grid = sender as SfDataGrid;
            var rowIndex = e.DataRow.RowIndex-1;
            var editedValue = grid.View.GetPropertyAccessProvider().GetValue(grid.View.Records[rowIndex].Data, grid.Columns[1].MappingName);
            var setupParameter = grid.View.GetPropertyAccessProvider().GetValue(grid.View.Records[rowIndex].Data, grid.Columns[0].MappingName);

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            cmd.CommandText = "UPDATE tblSetup SET setupValueString ='" + editedValue.ToString()   + "' WHERE setupParameter = '" + setupParameter.ToString() + "'";
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            appGlobals.currentConnection.Close();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int selRow = sfDataGrid1.SelectedIndex;
            sfDataGrid1.View.GetPropertyAccessProvider().GetValue(sfDataGrid1.View.Records[1].Data, sfDataGrid1.Columns[1].MappingName);


            var setupParameter = sfDataGrid1.View.GetPropertyAccessProvider().GetValue(sfDataGrid1.View.Records[selRow].Data, "setupParameter");
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            cmd.CommandText = "DELETE tblSetup WHERE setupParameter = '" + setupParameter.ToString() + "'";
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            appGlobals.currentConnection.Close();
            loadSetupGrid();

        }

        private void btnNewSetupParam_Click(object sender, EventArgs e)
        {
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            string value = "New Param";

            if (Functions.InputBox("Create New Parameter", "New Parameter Name:", ref value) == DialogResult.OK)
            {
                cmd.CommandText = "INSERT INTO tblSetup (setupParameter) VALUES ('" + value + "')";
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                appGlobals.currentConnection.Close();
                loadSetupGrid();
            }
            appGlobals.currentConnection.Close();

        }

        private void cbxSlideshowMaximize_CheckedChanged(object sender, EventArgs e)
        {
            //CheckBox thisCbx = sender as CheckBox;
            //Functions.setSetupParameter("slideshowMaximized", "", Convert.ToInt32(thisCbx.CheckState), 0);
            //Functions.loadSetupGlobals();
            ////populateControls();
        }

        private void txtSlideshowX_Leave(object sender, EventArgs e)
        {
            //Functions.setSetupParameter("slideshowXLocation", "", Convert.ToInt32(txtSlideshowX.Text), 0);
            //Functions.loadSetupGlobals();
            ////populateControls();
        }

        private void txtSlideshowY_Leave(object sender, EventArgs e)
        {
            //Functions.setSetupParameter("slideshowYLocation", "", Convert.ToInt32(txtSlideshowY.Text), 0);
            //Functions.loadSetupGlobals();
            //populateControls();
        }

        private void txtAudioPlayer_Leave(object sender, EventArgs e)
        {
            //Functions.setSetupParameter("audioPlayer", txtAudioPlayer.Text, 0, 0);
            //Functions.loadSetupGlobals();
            //populateControls();

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbxTimerMaximized_CheckedChanged(object sender, EventArgs e)
        {
            //CheckBox thisCbx = sender as CheckBox;
            //Functions.setSetupParameter("timerMaximized", "", Convert.ToInt32(thisCbx.CheckState), 0);
            //Functions.loadSetupGlobals();
           //populateControls();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnRefreshScreens_Click(object sender, EventArgs e)
        {
            getScreenInfo();
        }

        private void frmSetup_FormClosed(object sender, FormClosedEventArgs e)
        {
            Functions.navigateForm("DojoSidekick Main");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Functions.setSetupParameter("audioPlayer", txtAudioPlayer.Text, 0, 0);
            Functions.setSetupParameter("slideshowURL",txtSlideshowURL.Text, 0, 0);
            Functions.setSetupParameter("slideshowYLocation", "", Convert.ToInt32(txtSlideshowY.Text), 0);
            Functions.setSetupParameter("slideshowXLocation", "", Convert.ToInt32(txtSlideshowX.Text), 0);
            Functions.setSetupParameter("slideshowMaximized", "", Convert.ToInt32(cbxSlideshowMaximize.CheckState), 0);
            Functions.loadSetupGlobals();
            populateControls();
        }
    }
}   
