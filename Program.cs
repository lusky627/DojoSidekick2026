using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Data;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading;
using System.Windows.Forms.DataVisualization.Charting;
using Syncfusion.Styles;
using System.Media;
using System.Windows.Forms.VisualStyles;
using System.Runtime.InteropServices;
using HWND = System.IntPtr;
using System.Diagnostics.Eventing.Reader;

namespace DojoSidekick
{
 


    public static class appGlobals
    {
        public static SqlConnection currentConnection = new SqlConnection();
        public static SqlConnection remoteConnection  = new SqlConnection();
        public static SqlConnection localConnection   = new SqlConnection();

        public static Boolean boolPasswordActive = false;
        //public static MailAddress[] emailRecipients = [];
        public static int    countdown      = 90;
        public static int    roundMode      = 0; // 0= stopped, 1=running, 2 = resting, -1=starting, -2=Ready
        public static string roundStatus    = "";
        public static int    roundCount     = 0;
        public static int    roundMaxCount  = 10;
        public static int    countdownReset = 30;
        public static int    restSecs       = 30;
        public static bool   stopwatchMode  = false;  
        public static int    lastRoundMode  = 0;


        // Setup Parameters
        public static int    slideshowXLocation = -3840;
        public static int    slideshowYLocation = 0;
        public static bool   slideshowMaximized = true;
        public static int    slideshowWidth     = 800;
        public static int    slideshowHeight    = 800;
        public static int    timerXLocation     = -3840;
        public static int    timerYLocation     = 0;
        public static int    timerWidth         = 800;
        public static int    timerHeight        = 800;
        public static bool   timerMaximized     = true;
        public static string dojoName           = "The Lebanon Dojo";
        public static string slideshowURL       = "";
        public static string audioPlayer        = "";
        public static double displayZoomFactor = 1.0;

    }


    public static class DpiHelper
    {
        [DllImport("Shcore.dll")]
        private static extern int GetDpiForMonitor(
            IntPtr hmonitor,
            MonitorDpiType dpiType,
            out uint dpiX,
            out uint dpiY);

        private enum MonitorDpiType
        {
            MDT_EFFECTIVE_DPI = 0,
            MDT_ANGULAR_DPI = 1,
            MDT_RAW_DPI = 2
        }

        public static double GetMonitorScaling(Screen screen)
        {
            GetDpiForMonitor(
                screen.GetHmonitor(),
                MonitorDpiType.MDT_EFFECTIVE_DPI,
                out uint dpiX,
                out uint dpiY);

            return dpiX / 96.0 * 100.0;
        }
    }

    public static class ScreenExtensions
    {
        [DllImport("User32.dll")]
        private static extern IntPtr MonitorFromPoint(
            POINT pt,
            uint dwFlags);

        private const uint MONITOR_DEFAULTTONEAREST = 2;

        public static IntPtr GetHmonitor(this Screen screen)
        {
            return MonitorFromPoint(
                new POINT
                {
                    X = screen.Bounds.Left + 1,
                    Y = screen.Bounds.Top + 1
                },
                MONITOR_DEFAULTTONEAREST);
        }

        private struct POINT
        {
            public int X;
            public int Y;
        }
    }


    static class Program
    {


        public static SoundPlayer roundChimePlayer = new SoundPlayer();
        public static SoundPlayer restChimePlayer = new SoundPlayer();
        public static string roundChimeLocation = "";
        public static string restChimeLocation = "";
        public static string appPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        public static TimeSpan ts;

        
        public const UInt32 WM_CLOSE = 0x0010;
        public const uint SWP_NOSIZE = 0x0001;
        public static readonly IntPtr HWND_TOP = IntPtr.Zero;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_CLOSE = 0xF060;
        
 


        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);

            //Application.Run(new Main());

         
            
            bool instanceCountOne = false;
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JBaF5cXmRCd1p/TH5YfUNzdUVEY1ZUTXxaS1ZhSXxVd0RhUX5ZcXVXQWhbVUN9XEc=");
            using (Mutex mtex = new Mutex(true, "DojoSidekick", out instanceCountOne))
            {
                if (instanceCountOne)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Main());
                    mtex.ReleaseMutex();
                }
                else
                {
                    MessageBox.Show("An application instance is already running");
                }
            }

            
        }

       

    }

    public class Functions

    {

        private delegate bool EnumWindowsProc(HWND hWnd, int lParam);

        [DllImport("USER32.DLL")]
        private static extern bool EnumWindows(EnumWindowsProc enumFunc, int lParam);

        [DllImport("USER32.DLL")]
        private static extern int GetWindowText(HWND hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("USER32.DLL")]
        private static extern int GetWindowTextLength(HWND hWnd);

        [DllImport("USER32.DLL")]
        private static extern bool IsWindowVisible(HWND hWnd);

        [DllImport("USER32.DLL")]
        private static extern IntPtr GetShellWindow();

        public static void procUpdateAttendance()
        {

        }

        public static void loadProgramGlobals()
        {
            Program.roundChimePlayer.Stream = Properties.Resources._3BellDing;
            Program.restChimePlayer.Stream  = Properties.Resources._2BellDing;

        }
        public static void loadSetupGlobals()
        {

            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            string setupParameter = "";

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            else
            {
                appGlobals.currentConnection.Close();
                appGlobals.currentConnection.Open();
            }
            cmd.CommandText = @"SELECT setupParameter, setupValueInt,setupValueDouble, setupValueString FROM  tblSetup ";


            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                setupParameter = rdr["setupParameter"].ToString();
                switch (setupParameter)
                {
                    case "dojoName":
                        appGlobals.dojoName = rdr["setupValueString"].ToString();
                        break;
                    case "slideshowURL":
                        appGlobals.slideshowURL = rdr["setupValueString"].ToString();
                        break;
                    case "slideshowXLocation":
                        appGlobals.slideshowXLocation = Convert.ToInt32(rdr["setupValueInt"]);
                        break;
                    case "slideshowYLocation":
                        appGlobals.slideshowYLocation = Convert.ToInt32(rdr["setupValueInt"]);
                        break;
                    case "slideshowMaximized":
                        appGlobals.slideshowMaximized = Convert.ToBoolean(rdr["setupValueInt"]);
                        break;
                    case "timerXLocation":
                        appGlobals.timerXLocation = Convert.ToInt32(rdr["setupValueInt"]);
                        break;
                    case "timerYLocation":
                        appGlobals.timerYLocation = Convert.ToInt32(rdr["setupValueInt"]);
                        break;
                    case "timerMaximized":
                        appGlobals.timerMaximized = Convert.ToBoolean(rdr["setupValueInt"]);
                        break;
                    case "audioPlayer":
                        appGlobals.audioPlayer = rdr["setupValueString"].ToString();
                        break;
                    default:
                        break;
                }

            }
            rdr.Close();
            cmd.Dispose();
            appGlobals.currentConnection.Close();
        }

        public static void navigateForm(string formName)
        {
            bool formOpened = false;
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Text == formName)
                {
                    frm.Activate();
                    formOpened = true;
                    break;
                }
            }

            if (formOpened == false)
            {
                switch (formName)
                {
                    case "DojoSidekick Main":
                        Form frmMain = new Main();
                        frmMain.Show();
                        break;
                    case "Setup":
                        Form frmSetup = new frmSetup();
                        frmSetup.ShowDialog();
                        break;

                }
            }

        }
        public static bool isFormOpened(string formName)
        {
            FormCollection fc = Application.OpenForms;
            foreach (Form frm in fc)
            {
                if (frm.Text == formName)
                {
                    return true;
                }
            }
            return false;
            
        }
            
        public static bool CheckOpened(string name)
        {
            FormCollection fc = Application.OpenForms;

            foreach (Form frm in fc)
            {
                if (frm.Text == name)
                {
                    return true;
                }
            }
            return false;
        }
        
        public static IDictionary<HWND, string> GetOpenWindows()
        {
            /// <summary>Returns a dictionary that contains the handle and title of all the open windows.</summary>
            /// <returns>A dictionary that contains the handle and title of all the open windows.</returns>
            HWND shellWindow = GetShellWindow();
            Dictionary<HWND, string> windows = new Dictionary<HWND, string>();

            EnumWindows(delegate (HWND hWnd, int lParam)
            {
                if (hWnd == shellWindow) return true;
                if (!IsWindowVisible(hWnd)) return true;

                int length = GetWindowTextLength(hWnd);
                if (length == 0) return true;

                StringBuilder builder = new StringBuilder(length);
                GetWindowText(hWnd, builder, length + 1);

                windows[hWnd] = builder.ToString();
                return true;

            }, 0);

            return windows;
        }

        public static DialogResult InputBox(string title, string promptText, ref string value)
        {
            Form form           = new Form();
            Label label         = new Label();
            TextBox textBox     = new TextBox();
            Button buttonOk     = new Button();
            Button buttonCancel = new Button();

            form.Text = title;
            label.Text = promptText;
            textBox.Text = value;

            buttonOk.Text = "OK";
            buttonCancel.Text = "Cancel";
            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize = true;
            textBox.Anchor = textBox.Anchor | AnchorStyles.Right;
            buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            form.ClientSize = new Size(396, 107);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.AcceptButton = buttonOk;
            form.CancelButton = buttonCancel;

            DialogResult dialogResult = form.ShowDialog();
            value = textBox.Text;
            return dialogResult;
        }

        public static void setSetupParameter(string setupParameter, string setupValueString, int setupValueInt, double setupValueDouble)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            else
            {
                appGlobals.currentConnection.Close();
                appGlobals.currentConnection.Open();
            }
            cmd.CommandText = @"UPDATE tblSetup 
                                SET setupValueString     = @setupValueString, 
                                    setupValueInt        = @setupValueInt,
                                    setupValueDouble     = @setupValueDouble
                                    WHERE setupParameter = @setupParameter";

            cmd.Parameters.AddWithValue("@setupParameter",   setupParameter);
            cmd.Parameters.AddWithValue("@setupValueString", setupValueString);
            cmd.Parameters.AddWithValue("@setupValueInt",    setupValueInt);
            cmd.Parameters.AddWithValue("@setupValueDouble", setupValueDouble);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            appGlobals.currentConnection.Close();

        }
        
        public static string getSetupParameter(string setupParameter, string parameterType)
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            string setupValueString = "";

            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();
            else
            {
                appGlobals.currentConnection.Close();
                appGlobals.currentConnection.Open();
            }
            cmd.CommandText = @"SELECT setupValueString 
                            FROM  tblSetup
                            WHERE setupParameter = @setupParameter";

            cmd.Parameters.AddWithValue("@setupParameter",setupParameter);
            cmd.Parameters.AddWithValue("@parameterType",parameterType);

            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            if (rdr.HasRows)
            {
                setupValueString = rdr["setupValueString"].ToString();
            }
            rdr.Close();
            cmd.Dispose();

            return setupValueString;

        }

        public static bool backupDatabase()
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


            try
            {
                String tmestr = backupTime.ToString();
                string folderLocation = "C:\\Isshinryu\\SQLBackups";
                string fileName = System.Environment.MachineName + "-" + year + "-" + strMonth + "-" + strDay + "_" + hour + "-" + minute + "-" + second + "-" + ms + ".bak";
                string fullFileName = folderLocation + fileName;

                Directory.CreateDirectory(folderLocation); // If the directory already exists, this method does nothing.


                //string cmd = string.Format(@"-u{0} --routines --triggers -p{1} -h{2} {3} > {4}", "dbLebanonDojo", "Isshinryu1956!", "localhost", "dbLebanonDojo", tmestr);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();

                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                cmd.CommandText = String.Format("BACKUP DATABASE dbLebanonDojo TO DISK = '{0}'", fullFileName);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return false;
            }

            finally
            {

            }


        }

        public static DialogResult InputBox(string title, string promptText, ref string value, bool passwordMode)
        {
            Form form           = new Form();
            Label label         = new Label();
            TextBox textBox     = new TextBox();
            Button buttonOk     = new Button();
            Button buttonCancel = new Button();

            form.Text    = title;
            label.Text   = promptText;
            textBox.Text = value;

            textBox.UseSystemPasswordChar = passwordMode;

            buttonOk.Text             = "OK";
            buttonCancel.Text         = "Cancel";
            buttonOk.DialogResult     = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize      = true;
            textBox.Anchor      = textBox.Anchor | AnchorStyles.Right;
            buttonOk.Anchor     = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            form.ClientSize      = new Size(396, 107);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize      = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition   = FormStartPosition.CenterScreen;
            form.MinimizeBox     = false;
            form.MaximizeBox     = false;
            form.AcceptButton    = buttonOk;
            form.CancelButton    = buttonCancel;

            DialogResult dialogResult = form.ShowDialog();
            value = textBox.Text;
            return dialogResult;
        }

        public static int NumberOfParticularDaysInMonth(int year, int month, DayOfWeek dayOfWeek)
        {
            DateTime startDate = new DateTime(year, month, 1);
            int totalDays      = startDate.AddMonths(1).Subtract(startDate).Days;

            int answer = Enumerable.Range(1, totalDays)
                .Select(item => new DateTime(year, month, item))
                .Where(date => date.DayOfWeek == dayOfWeek)
                .Count();

            return answer;
        }

        public static int exportCSVFile(DataTable tbl, string fileLocation, SqlConnection conn)
        {

            //string sqlText = "SELECT * FROM tblEvents ";
            //MySqlDataAdapter da = new MySqlDataAdapter(sqlText, conn);
            //DataTable tbl = new DataTable();
            //da.Fill(tbl);

            StringBuilder sb = new StringBuilder();

            //Build column header
            IEnumerable<string> columnNames = tbl.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join("~", columnNames));

            int rowCnt = tbl.Rows.Count;
            double increment = 20 / rowCnt;

            foreach (DataRow row in tbl.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join("~", fields));
            }


            appGlobals.currentConnection.Close();
            //string fileLocation = "C:\\temp\\tblEvents.csv";
            File.WriteAllText(fileLocation, sb.ToString());

            return 1;
        }

        public static int getMaxStudentID()
        {
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            int maxStudentID;
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();

            cmd.CommandText = "SELECT MAX(studentID) as MaxID FROM tblStudents";
            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();

            maxStudentID = Convert.ToInt16(rdr[0]);
            rdr.Close();

            appGlobals.currentConnection.Close();

            return maxStudentID + 1;
        }

        public static string getCalendarDurationString(double months)
        {
            int intYears = Convert.ToInt16(months) / 12;
            string returnVal = "";
            double fltMonths = ((months / 12.0) - intYears) * 12;
            if (months < 12)
            {
                fltMonths = months;
                returnVal = fltMonths.ToString("#.0") + "m";
            }
            else
                returnVal = intYears.ToString() + "y " + fltMonths.ToString("#.0") + "m";

            return returnVal;

        }
        public static string getTotalHours(string studentUID, DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                cmd.Parameters.AddWithValue("@studentUID", studentUID);
                cmd.Parameters.AddWithValue("@dateFrom", dateFrom.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@dateTo", dateTo.ToString("yyyy-MM-dd"));

                appGlobals.currentConnection.Open();

                cmd.CommandText = "SELECT sum(InstructionHours) as TotalHours FROM tblEvents WHERE studentUID = @studentUID and eventDate >= @dateFrom and eventDate <= @dateTo";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();

                string totalHours;
                if (rdr[0].ToString() != "")
                    totalHours = rdr[0].ToString();
                else
                    totalHours = "";
                rdr.Close();
                appGlobals.currentConnection.Close();
                return totalHours;
            }
            catch (Exception e)
            {
                return e.ToString();
            }

            finally
            {

            }
        }
        public static void clearRankDate(string studentUID, string rankString)
        {
            //rankString = "Kyu7";
            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            cmd.Parameters.AddWithValue("@studentUID", studentUID);

            appGlobals.currentConnection.Open();

            cmd.CommandText = "UPDATE tblStudents SET [" + rankString + "] = NULL WHERE studentUID = @studentUID";
            cmd.ExecuteNonQuery();

            appGlobals.currentConnection.Close();


        }
        public static void refreshAttendance(string studentUID, string mode)
        {



            Double adultSincePromotionPercent;
            Double kidsSincePromotionPercent;
            Double hoursSinceLastPromotion;
            Double timeSinceLastPromotion;
            Double kidsClassesLastSixMonths;
            Double adultClassesLastSixMonths;
            Double kidsLastSixMonthsPercent;
            Double adultLastSixMonthsPercent;

            int kidsClassesSincePromotion;
            int adultClassesSincePromotion;

            int maxClassesSincePromotion;
            int lastPromotionMonth;
            int lastPromotionYear;

            int maxClassesLastSixMonths;

            DateTime nowDate = DateTime.Now;
            DateTime sixMonthsAgo = nowDate.AddMonths(-6);
            DateTime thisMonthStart = Convert.ToDateTime(nowDate.Year + "-" + nowDate.Month + "-" + 1);
            DateTime lastPromotionDate;


            DateTime lastPromotionMonthStart;


            try
            {

                appGlobals.currentConnection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DojoSidekick.Properties.Settings.DojoSidekickConnectionString"].ToString();

                SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
                if (appGlobals.currentConnection.State == ConnectionState.Closed)
                    appGlobals.currentConnection.Open();


                cmd.Parameters.AddWithValue("@studentUID", studentUID);

                cmd.CommandText = "SELECT lastPromotion FROM tblStudents WHERE studentUID = @studentUID";
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                if (rdr[0].ToString() != "")
                {
                    lastPromotionDate = Convert.ToDateTime(rdr[0]);

                    rdr.Close();
                    lastPromotionMonthStart = Convert.ToDateTime(lastPromotionDate.Year.ToString() + "-" + lastPromotionDate.Month.ToString() + "-1");
                    lastPromotionMonth = lastPromotionDate.Month;
                    lastPromotionYear = lastPromotionDate.Year;
                    TimeSpan timeSpanSinceLastPromotion = (TimeSpan)nowDate.Subtract(lastPromotionDate); // SELECT DATEDIFF(month, @lastpromotionDate, getdate())
                    timeSinceLastPromotion = timeSpanSinceLastPromotion.Days / 30.0;


                    cmd.Parameters.AddWithValue("@lastPromotionMonthStart", lastPromotionMonthStart);
                    cmd.Parameters.AddWithValue("@thisMonthStart", thisMonthStart);
                    cmd.Parameters.AddWithValue("@sixMonthsAgo", sixMonthsAgo);

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 26 and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    kidsClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 26 and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    kidsClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 27 and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    adultClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT sum(InstructionHours)from tblEvents where (eventcode = 27 or eventcode = 26) and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    hoursSinceLastPromotion = (Double)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT sum(classesmax) from tblattendancemaxvalues WHERE MonthStart >= @lastPromotionMonthStart and monthstart < @thisMonthStart";
                    maxClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 26 and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    kidsClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 27 and studentuid = @studentUID and eventDate >= @lastPromotionMonthStart";
                    adultClassesSincePromotion = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 26 and studentuid = @studentUID and eventDate >= @sixMonthsAgo";
                    kidsClassesLastSixMonths = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT count(EventCode) from tblEvents where eventcode = 27 and studentuid = @studentUID and eventDate >= @sixMonthsAgo";
                    adultClassesLastSixMonths = (Int32)cmd.ExecuteScalar();

                    cmd.CommandText = "SELECT sum(classesmax) from tblattendancemaxvalues WHERE MonthStart >= @sixMonthsAgo and monthstart < @thisMonthStart";
                    maxClassesLastSixMonths = (Int32)cmd.ExecuteScalar();


                    adultSincePromotionPercent = Convert.ToDouble(adultClassesSincePromotion) / maxClassesSincePromotion * 100.0;
                    kidsSincePromotionPercent = Convert.ToDouble(kidsClassesSincePromotion) / maxClassesSincePromotion * 100.0;

                    kidsLastSixMonthsPercent = kidsClassesLastSixMonths / maxClassesLastSixMonths * 100.0;
                    adultLastSixMonthsPercent = adultClassesLastSixMonths / maxClassesLastSixMonths * 100.0;

                    //adultAttendanceSincePromotionPercent = adultClassesSincePromotion / maxClassesSincePromotion * 100.0;
                    //kidsAttendanceSincePromotionPercent = kidsClassesSincePromotion / maxClassesSincePromotion * 100.0;


                    cmd.Parameters.AddWithValue("@adultClassesSincePromotion", adultClassesSincePromotion);
                    cmd.Parameters.AddWithValue("@kidsClassesSincePromotion", kidsClassesSincePromotion);

                    cmd.Parameters.AddWithValue("@kidsClassesLastSixMonths", kidsClassesLastSixMonths);
                    cmd.Parameters.AddWithValue("@adultClassesLastSixMonths", adultClassesLastSixMonths);

                    cmd.Parameters.AddWithValue("@hoursSinceLastPromotion", hoursSinceLastPromotion);
                    cmd.Parameters.AddWithValue("@timeSinceLastPromotion", timeSinceLastPromotion);

                    cmd.Parameters.AddWithValue("@maxClassesSincePromotion", maxClassesSincePromotion);

                    cmd.Parameters.AddWithValue("@adultSincePromotionPercent", adultSincePromotionPercent);
                    cmd.Parameters.AddWithValue("@kidsSincePromotionPercent", kidsSincePromotionPercent);

                    cmd.Parameters.AddWithValue("@kidsLastSixMonthsPercent", kidsLastSixMonthsPercent);
                    cmd.Parameters.AddWithValue("@adultLastSixMonthsPercent", adultLastSixMonthsPercent);

                    //cmd.Parameters.AddWithValue("@adultAttendanceSincePromotionPercent", adultAttendanceSincePromotionPercent);
                    //cmd.Parameters.AddWithValue("@kidsAttendanceSincePromotionPercent", kidsAttendanceSincePromotionPercent);

                    cmd.CommandText = @"UPDATE 
                                    tblStudents SET                
                                    adultAttendanceSincePromotion   = cast(@adultClassesSincePromotion as nvarchar(3)) + '/' + cast(@maxClassesSincePromotion as nvarchar(3)) + '-' + cast(FORMAT(@adultSincePromotionPercent, 'N0') as nvarchar(10)) + '%',                
                                    kidsattendanceSincePromotion    = cast(@kidsClassesSincePromotion as nvarchar(3)) + '/' + cast(@maxClassesSincePromotion as nvarchar(3)) + '-' + cast(FORMAT(@kidsSincePromotionPercent, 'N0') as nvarchar(10)) + '%',
                                    kidsAttendanceLast6mo           = cast(@kidsClassesLastSixMonths as nvarchar(3)) + '-' + cast(FORMAT(@kidsLastSixMonthsPercent, 'N0') as nvarchar(10)) + '%',
                                    adultAttendanceLast6mo          = cast(@adultClassesLastSixMonths as nvarchar(3)) + '-' + cast(FORMAT(@adultLastSixMonthsPercent, 'N0') as nvarchar(10)) + '%',

                                    hoursSinceLastPromotion = FORMAT(@hoursSinceLastPromotion, 'N0'),
                                    timeSinceLastPromotion = @timeSinceLastPromotion

                                    where studentUID = @studentUID";

                    cmd.ExecuteNonQuery();
                    rdr.Close();

                    appGlobals.currentConnection.Close();
                }
                else
                    appGlobals.currentConnection.Close();
            }
            catch (Exception e)
            {
                Debug.Print("Error in RefreshAttendance: " + e.ToString());
            }
        }
        public static void refreshRank(string studentUID)
        {
            if (studentUID == "")
                return;
            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();


            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            SqlCommand cmd2 = new SqlCommand("", appGlobals.currentConnection);
            SqlDataReader rdr2;

            cmd.Parameters.AddWithValue("@studentUID", studentUID);
            cmd2.Parameters.AddWithValue("@studentUID", studentUID);
            cmd2.Parameters.AddWithValue("@dateFrom", DateTime.Now);
            cmd2.Parameters.AddWithValue("@dateTo", DateTime.Now);

            cmd.CommandText = "SELECT * FROM tblStudents WHERE studentUID = @studentUID";

            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();

            DateTime date1;
            DateTime date2;
            DateTime blankDate = Convert.ToDateTime("0001-01-01 12:00:00 AM");
            TimeSpan timeSpan;
            Double months;
            DateTime[] kyuDates = new DateTime[9];
            DateTime[] danDates = new DateTime[9];
            string[] kyuCalendarDurationMonthStrings = new string[10];
            string[] danCalendarDurationMonthStrings = new string[10];
            string[] kyuCalendarMonthStrings = new string[10];
            string[] danCalendarMonthStrings = new string[10];
            string[] kyuHoursDuration = new string[10];
            string[] danHoursDuration = new string[10];

            string lastDate;
            string thisDate;
            string sqlHoursText = "";


            if (rdr.HasRows)
            {
                if (rdr["kyu1"].ToString() != "")
                    kyuDates[1] = Convert.ToDateTime(rdr["kyu1"].ToString());

                for (int i = 8; i > 0; i--)
                {
                    if (i > 1)
                    {
                        if (rdr["kyu" + i.ToString()].ToString() != "")
                        {
                            date1 = Convert.ToDateTime(rdr["kyu" + i.ToString()].ToString());
                            kyuDates[i] = date1;
                            if (rdr["kyu" + (i - 1).ToString()].ToString() != "")
                            {
                                date2 = Convert.ToDateTime(rdr["kyu" + (i - 1).ToString()].ToString());
                                timeSpan = date2.Subtract(date1);
                                months = timeSpan.Days / 30.0;
                                kyuCalendarDurationMonthStrings[i - 1] = months.ToString("#.0");
                                kyuCalendarMonthStrings[i - 1] = Functions.getCalendarDurationString(months);
                            }
                        }

                    }
                    else
                    {
                        if (rdr["kyu1"].ToString() != "")
                        {
                            date1 = Convert.ToDateTime(rdr["kyu1"].ToString());
                            kyuDates[i] = date1;
                        }
                    }
                }

                for (int j = 1; j < 8; j++)
                {
                    if (j == 1)
                        lastDate = rdr["kyu1"].ToString();
                    else
                        lastDate = rdr["dan" + (j - 1)].ToString();

                    thisDate = rdr["dan" + j.ToString()].ToString();



                    if (thisDate != "" && lastDate != "")
                    {
                        date1 = Convert.ToDateTime(lastDate);
                        date2 = Convert.ToDateTime(thisDate);

                        timeSpan = date2.Subtract(date1);
                        months = timeSpan.Days / 30.0;
                        danCalendarDurationMonthStrings[j] = months.ToString("#.0");
                        danCalendarMonthStrings[j] = Functions.getCalendarDurationString(months);
                        danDates[j] = date1;
                    }
                }
                if (rdr["dan1"].ToString() != "")
                    danDates[1] = Convert.ToDateTime(rdr["dan1"].ToString());

                rdr.Close();

                for (int i = 8; i > 1; i--)
                {
                    if (kyuDates[i] > Convert.ToDateTime("1900-01-01") && kyuDates[i - 1] > Convert.ToDateTime("1900-01-01"))
                    {
                        cmd2.Parameters["@dateFrom"].Value = kyuDates[i];      //.ToString("yyyy-MM-dd");
                        cmd2.Parameters["@dateTo"].Value = kyuDates[i - 1];        //.ToString("yyyy-MM-dd");

                        cmd2.CommandText = "SELECT sum(InstructionHours) as TotalHours FROM tblEvents WHERE studentUID = @studentUID and eventDate >= @dateFrom and eventDate <= @dateTo";
                        rdr2 = cmd2.ExecuteReader();
                        rdr2.Read();

                        if (rdr2[0].ToString() != "")
                            kyuHoursDuration[i - 1] = rdr2[0].ToString();
                        rdr2.Close();
                    }
                }

                if (kyuDates[8] != blankDate && danDates[1] != blankDate) // calculate ShoDan
                {
                    cmd2.Parameters["@dateFrom"].Value = kyuDates[8];      //.ToString("yyyy-MM-dd");
                    cmd2.Parameters["@dateTo"].Value = danDates[1];        //.ToString("yyyy-MM-dd");

                    cmd2.CommandText = "SELECT sum(InstructionHours) as TotalHours FROM tblEvents WHERE studentUID = @studentUID and eventDate >= @dateFrom and eventDate <= @dateTo";
                    rdr2 = cmd2.ExecuteReader();
                    rdr2.Read();

                    if (rdr2[0].ToString() != "")
                        danHoursDuration[1] = rdr2[0].ToString();
                    //else
                    //    danHoursDuration[1] = "";
                    rdr2.Close();
                }


                for (int j = 1; j > 8; j++)
                {
                    if ((danDates[j] > Convert.ToDateTime("1900-01-01") && danDates[j - 1] > Convert.ToDateTime("1900-01-01")) || danDates[j] > Convert.ToDateTime("1900-01-01") && kyuDates[j - 1] > Convert.ToDateTime("1900-01-01"))
                    {
                        cmd2.Parameters["@dateFrom"].Value = danDates[j];           //.ToString("yyyy-MM-dd");
                        if (j == 1)
                            cmd2.Parameters["@dateTo"].Value = kyuDates[1];         //.ToString("yyyy-MM-dd");
                        else
                            cmd2.Parameters["@dateTo"].Value = danDates[j - 1];         //.ToString("yyyy-MM-dd");

                        cmd2.CommandText = "SELECT sum(InstructionHours) as TotalHours FROM tblEvents WHERE studentUID = @studentUID and eventDate >= @dateFrom and eventDate <= @dateTo";
                        rdr2 = cmd2.ExecuteReader();
                        rdr2.Read();

                        if (rdr2[0].ToString() != "")
                            danHoursDuration[j] = rdr2[0].ToString();
                        //else
                        //   danHoursDuration[j] = "";
                        rdr2.Close();
                    }
                }


                //Debug.Print(kyuHoursDuration.ToString());
                //Debug.Print(danHoursDuration.ToString());
                for (int i = 1; i < 9; i++)
                {
                    cmd2.Parameters.AddWithValue("@kyuCalendarDurationText" + i.ToString(), verifyNull(kyuCalendarMonthStrings[i]));

                    if (kyuHoursDuration[i] != null)
                    {
                        sqlHoursText += "kyu" + i.ToString() + "HoursDuration = @kyuHoursDuration" + i.ToString() + ", ";
                        cmd2.Parameters.AddWithValue("@kyuHoursDuration" + i.ToString(), verifyNull(kyuHoursDuration[i]));
                    }
                    else
                        sqlHoursText += "kyu" + i.ToString() + "HoursDuration = NULL, ";

                    cmd2.Parameters.AddWithValue("@kyuCalendarDurationMonths" + i.ToString(), verifyNull(kyuCalendarDurationMonthStrings[i]));

                    cmd2.Parameters.AddWithValue("@danCalendarDurationText" + i.ToString(), verifyNull(danCalendarMonthStrings[i]));


                    if (danHoursDuration[i] != null)
                    {
                        sqlHoursText += "dan" + i.ToString() + "HoursDuration = @danHoursDuration" + i.ToString() + ", ";
                        cmd2.Parameters.AddWithValue("@danHoursDuration" + i.ToString(), verifyNull(danHoursDuration[i]));
                    }
                    else
                        sqlHoursText += "dan" + i.ToString() + "HoursDuration = NULL, ";

                    //}
                    cmd2.Parameters.AddWithValue("@danCalendarDurationMonths" + i.ToString(), verifyNull(danCalendarDurationMonthStrings[i]));
                }

                //Debug.Print(sqlHoursText);

                cmd2.CommandText = @"UPDATE tblStudents 
                SET " + sqlHoursText +
                @"kyu7CalendarDurationMonths = @kyuCalendarDurationMonths7, 
                 kyu6CalendarDurationMonths = @kyuCalendarDurationMonths6, 
                 kyu5CalendarDurationMonths = @kyuCalendarDurationMonths5, 
                 kyu4CalendarDurationMonths = @kyuCalendarDurationMonths4, 
                 kyu3CalendarDurationMonths = @kyuCalendarDurationMonths3, 
                 kyu2CalendarDurationMonths = @kyuCalendarDurationMonths2, 
                 kyu1CalendarDurationMonths = @kyuCalendarDurationMonths1, 
                 dan1CalendarDurationMonths = @danCalendarDurationMonths1, 
                 dan2CalendarDurationMonths = @danCalendarDurationMonths2, 
                 dan3CalendarDurationMonths = @danCalendarDurationMonths3, 
                 dan4CalendarDurationMonths = @danCalendarDurationMonths4, 
                 dan5CalendarDurationMonths = @danCalendarDurationMonths5, 
                 dan6CalendarDurationMonths = @danCalendarDurationMonths6, 
                 dan7CalendarDurationMonths = @danCalendarDurationMonths7, 
                 dan8CalendarDurationMonths = @danCalendarDurationMonths8,                

                 kyu7CalendarDurationText = @kyuCalendarDurationText7, 
                 kyu6CalendarDurationText = @kyuCalendarDurationText6, 
                 kyu5CalendarDurationText = @kyuCalendarDurationText5, 
                 kyu4CalendarDurationText = @kyuCalendarDurationText4, 
                 kyu3CalendarDurationText = @kyuCalendarDurationText3, 
                 kyu2CalendarDurationText = @kyuCalendarDurationText2, 
                 kyu1CalendarDurationText = @kyuCalendarDurationText1, 
                 dan1CalendarDurationText = @danCalendarDurationText1, 
                 dan2CalendarDurationText = @danCalendarDurationText2, 
                 dan3CalendarDurationText = @danCalendarDurationText3, 
                 dan4CalendarDurationText = @danCalendarDurationText4, 
                 dan5CalendarDurationText = @danCalendarDurationText5, 
                 dan6CalendarDurationText = @danCalendarDurationText6, 
                 dan7CalendarDurationText = @danCalendarDurationText7, 
                 dan8CalendarDurationText = @danCalendarDurationText8  
                 WHERE studentUID = @studentUID";

                //for (int i = 0; i<cmd2.Parameters.Count-1; i++)
                //{
                //    Debug.Print(cmd2.Parameters[i].ParameterName + " - " + cmd2.Parameters[i].Value.ToString());
                //}

                Debug.Print("Updating Rank for: " + studentUID.ToString());
                cmd2.ExecuteNonQuery();

            }


        }

        public static void refreshALLRank()
        {
            int i = 0;


            if (appGlobals.currentConnection.State == ConnectionState.Closed)
                appGlobals.currentConnection.Open();


            SqlCommand cmd = new SqlCommand("", appGlobals.currentConnection);
            cmd.CommandText = "SELECT count(studentUID) FROM tblStudents";

            SqlDataReader rdr = cmd.ExecuteReader();
            rdr.Read();
            int studentCount = Convert.ToInt32(rdr[0].ToString());
            rdr.Close();

            string[] studentUIDs = new string[studentCount];
            string[] studentIDs = new string[studentCount];
            string[] firstnames = new string[studentCount];

            cmd.CommandText = "SELECT studentUID, studentID, firstname, lastname FROM tblStudents order by studentID";
            rdr = cmd.ExecuteReader();
            //rdr.Read();

            //studentUIDs[0] = rdr["studentUID"].ToString();
            //studentIDs[0] = rdr["studentID"].ToString();
            //firstnames[0] = rdr["firstname"].ToString();
            //i++;


            while (rdr.Read())
            {
                studentUIDs[i] = rdr["studentUID"].ToString();
                studentIDs[i] = rdr["studentID"].ToString();
                firstnames[i] = rdr["firstname"].ToString();

                //Debug.Print(i.ToString() + ": " + rdr["studentUID"].ToString() + " - " + rdr["firstname"].ToString() + " " + rdr["lastname"].ToString());
                i++;
            }
            rdr.Close();

            i = 0;
            foreach (string studentUID in studentUIDs)
            {
                Debug.Print(i.ToString() + " - Updating Rank for: " + studentIDs[i].ToString() + " - " + firstnames[i].ToString());
                if (studentUID != null)
                    refreshRank(studentUID);
                i++;
            }

            if (appGlobals.currentConnection.State == ConnectionState.Open)
                appGlobals.currentConnection.Close();
        }


        public static string verifyNull(string strValue)
        {
            if (strValue == null)
                return "";
            else
                return strValue;
        }

        public static void sendGmail()
        {

            var fromAddress = new MailAddress("thelebanondojotn@gmail.com", "TLD Status Email");
            var toAddress = new MailAddress("lusky627@gmail.com", "Jeff Lusk");

            const string fromPassword = "ntgfpejaqnmeeyxk";
            const string subject = "emailTest";
            const string body = "Email Body Test";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            var message = new MailMessage();

            message.From = fromAddress;
            message.To.Add(toAddress);

            message.Subject = subject;
            message.Body = body;
            smtp.Send(message);
            
        }

        public static void sendGmail_WithAttachment(string attachment, string distribution)
        {
            // Note: distribution must be email address, then name, all separated by commas

            var fromAddress = new MailAddress("thelebanondojotn@gmail.com", "Dojo Sidekick");
           
            const string fromPassword = "ntgfpejaqnmeeyxk";
            const string subject = "Dojo Sidekick Status Update";
            const string body = "Attached is the latest Student report";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            var message = new MailMessage();

            message.From = fromAddress;
            string[] distributionArray = distribution.Split(',');

            for (int i = 0; i < distributionArray.Length; i+=2)
            {
                message.To.Add(new MailAddress(distributionArray[i], distributionArray[i+1]));
            }
//           message.To.Add(new MailAddress("lusky627@gmail.com", "Jeff Lusk"));
//           message.To.Add(new MailAddress("tony939500@charter.net", "Tony Williams"));

            message.Subject = subject;
            message.Body = body;
            message.Attachments.Add(new Attachment(attachment));
            smtp.Send(message);
            
        }

        public static System.Drawing.Color getRankColorCode(string rankColor)
        {
            switch (rankColor)
            {
                case "White":
                    return System.Drawing.Color.White;
                case "Yellow":
                    return System.Drawing.Color.Yellow;
                case "Orange":
                    return System.Drawing.Color.Orange;
                case "Green":
                    return System.Drawing.Color.DarkGreen;
                case "Blue":
                    return System.Drawing.Color.Blue;
                default:
                    return System.Drawing.Color.White;

            }

        }

    }

    
}