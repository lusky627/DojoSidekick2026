using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;
using System.Net;
using System.IO;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Runtime.InteropServices;

namespace DojoSidekick
{
    public partial class frmPrintPDFs : Form
    {
        public frmPrintPDFs()
        {
            InitializeComponent();
        }


    //[DllImport("Shlwapi.dll", CharSet = CharSet.Unicode)]
    //public static extern uint AssocQueryString(AssocF flags, AssocStr str,string pszAssoc, string pszExtra, [Out] StringBuilder pszOut, ref uint pcchOut);
    //static string AssocQueryString(AssocStr association, string extension)
    //{
    //    const int S_OK = 0;
    //    const int S_FALSE = 1;

    //    uint length = 0;
    //    uint ret = AssocQueryString(AssocF.None, association, extension, null, null, ref length);
    //    if (ret != S_FALSE)
    //    {
    //        throw new InvalidOperationException("Could not determine associated string");
    //    }

    //    var sb = new StringBuilder((int)length); // (length-1) will probably work too as the marshaller adds null termination
    //    ret = AssocQueryString(AssocF.None, association, extension, null, sb, ref length);
    //    if (ret != S_OK)
    //    {
    //        throw new InvalidOperationException("Could not determine associated string");
    //    }

    //    return sb.ToString();
    //}

        private void btnPopulateList_Click(object sender, EventArgs e)
        {
            //var root = "ftp://thelebanondojo.com";


            string path = "c:\\isshinryu";            
            var directoryInfo = new DirectoryInfo(path);
            foreach (var file in directoryInfo.GetFiles())
                lbFiles.Items.Add(file.Name);
            //tvFiles.Nodes.Add(CreateDirectoryNode(rootDirectoryInfo));



        }

        private static TreeNode CreateDirectoryNode(DirectoryInfo directoryInfo)
        {
            var directoryNode = new TreeNode(directoryInfo.Name);
            foreach (var directory in directoryInfo.GetDirectories())
                directoryNode.Nodes.Add(CreateDirectoryNode(directory));
            foreach (var file in directoryInfo.GetFiles())
                directoryNode.Nodes.Add(new TreeNode(file.Name));
            return directoryNode;
        }

        public IEnumerable<FTPListDetail> GetDirectoryListing(string rootUri)
        {
            var CurrentRemoteDirectory = rootUri;
            var result = new StringBuilder();
            var request = GetWebRequest(WebRequestMethods.Ftp.ListDirectoryDetails, CurrentRemoteDirectory);
            
            using (var response = request.GetResponse())
            {
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string line = reader.ReadLine();
                    while (line != null)
                    {
                        result.Append(line);
                        result.Append("\n");
                        line = reader.ReadLine();
                    }
                    if (string.IsNullOrEmpty(result.ToString()))
                    {
                        return new List<FTPListDetail>();
                    }
                    result.Remove(result.ToString().LastIndexOf("\n"), 1);
                    var results = result.ToString().Split('\n');
                    string regex =
                        @"^" +               //# Start of line
                        @"(?<dir>[\-ld])" +          //# File size          
                        @"(?<permission>[\-rwx]{9})" +            //# Whitespace          \n
                        @"\s+" +            //# Whitespace          \n
                        @"(?<filecode>\d+)" +
                        @"\s+" +            //# Whitespace          \n
                        @"(?<owner>\w+)" +
                        @"\s+" +            //# Whitespace          \n
                        @"(?<group>\w+)" +
                        @"\s+" +            //# Whitespace          \n
                        @"(?<size>\d+)" +
                        @"\s+" +            //# Whitespace          \n
                        @"(?<month>\w{3})" +          //# Month (3 letters)   \n
                        @"\s+" +            //# Whitespace          \n
                        @"(?<day>\d{1,2})" +        //# Day (1 or 2 digits) \n
                        @"\s+" +            //# Whitespace          \n
                        @"(?<timeyear>[\d:]{4,5})" +     //# Time or year        \n
                        @"\s+" +            //# Whitespace          \n
                        @"(?<filename>(.*))" +            //# Filename            \n
                        @"$";                //# End of line

                    var myresult = new List<FTPListDetail>();
                    foreach (var parsed in results)
                    {
                        var split = new Regex(regex)
                            .Match(parsed);
                        var dir = split.Groups["dir"].ToString();
                        var permission = split.Groups["permission"].ToString();
                        var filecode = split.Groups["filecode"].ToString();
                        var owner = split.Groups["owner"].ToString();
                        var group = split.Groups["group"].ToString();
                        var filename = split.Groups["filename"].ToString();
                        myresult.Add(new FTPListDetail()
                        {
                            Dir = dir,
                            Filecode = filecode,
                            Group = group,
                            FullPath = CurrentRemoteDirectory + "/" + filename,
                            Name = filename,
                            Owner = owner,
                            Permission = permission,
                        });
                    };
                    return myresult;
                }
            }
        }

        public class FTPListDetail
        {
            public bool IsDirectory
            {
                get
                {
                    return !string.IsNullOrWhiteSpace(Dir) && Dir.ToLower().Equals("d");
                }
            }
            internal string Dir { get; set; }
            public string Permission { get; set; }
            public string Filecode { get; set; }
            public string Owner { get; set; }
            public string Group { get; set; }
            public string Name { get; set; }
            public string FullPath { get; set; }
        }

        private FtpWebRequest GetWebRequest(string method, string uri)
        {
            Uri serverUri = new Uri(uri);
            if (serverUri.Scheme != Uri.UriSchemeFtp)
            {
                return null;
            }
            var reqFTP = (FtpWebRequest)FtpWebRequest.Create(serverUri);            
            reqFTP.Method = method;
            reqFTP.UseBinary = true;
            reqFTP.Credentials = new NetworkCredential("dojosidekick", "Isshinryu-1956");
            reqFTP.Proxy = null;
            reqFTP.KeepAlive = false;
            reqFTP.UsePassive = false;
            reqFTP.Timeout = 5000;
            return reqFTP;
        }

        private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }

        private void frmPrintPDFs_Load(object sender, EventArgs e)
        {
            PrinterSettings settings = new PrinterSettings();
            lblDefaultPrinter.Text = settings.PrinterName;
            try
            {
                string path = "c:\\isshinryu";
                txtFileLocation.Text = path;
                var directoryInfo = new DirectoryInfo(path);
                foreach (var file in directoryInfo.GetFiles())
                    lbFiles.Items.Add(file.Name);
                btnPrint.Enabled = false;
            }
            catch
            {
                
            }

        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {

            openFileDialog1.Filter = "";

            // Set filter options and filter index.            
            openFileDialog1.FilterIndex = 1;            
            openFileDialog1.Multiselect = false;

            // Call the ShowDialog method to show the dialog box.
            var userClickedOK = openFileDialog1.ShowDialog();

           

        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {


        }

        private void lbFiles_SelectedValueChanged(object sender, EventArgs e)
        {
            btnPrint.Enabled = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {


            string fileName = "c:\\Isshinryu\\" + lbFiles.SelectedItem.ToString();
            string executableFileName = "";

            if (rbAdobeReader.Checked)
                //executableFileName = @"C:\Program Files\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe";
                executableFileName = @"C:\Program Files\Adobe\Acrobat DC\Acrobat\Acrobat.exe";
            else
                executableFileName = @"C:\Program Files (x86)\Foxit Software\Foxit Reader\FoxitReader.exe";

            Pdf.PrintPDFs(fileName, executableFileName);

            ////info.Arguments = "\"" + printername + "\"";

            //Process p = new Process();
            //p.StartInfo = info;
            //p.Start();

            //p.WaitForInputIdle();
            //System.Threading.Thread.Sleep(3000);
            //if (false == p.CloseMainWindow())
            //    p.Kill();

            //Process process = new Process();

            //process.StartInfo.FileName = info.FileName;
            //process.StartInfo.Verb = "printto";
            ////process.StartInfo.Arguments = "\"" + printerName + "\"";
            //process.Start();

            //process.WaitForInputIdle();
            //process.Kill();

            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-disposition", "inline;filename=" + filename + ".pdf");
            ////Response.AddHeader("content-disposition", "attachment;filename=" + filename + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //pnl_print.RenderControl(hw);

            //StringReader sr = new StringReader(sw.ToString());
            //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
            //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            //PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            //pdfDoc.Open();
            //htmlparser.Parse(sr);
            //pdfDoc.Close();
            //Response.Write(pdfDoc);
            //Response.End();

            //sr.Close();
            //hw.Close();
            //sw.Close();
        }

        private void btnViewPDF_Click(object sender, EventArgs e)
        {
            string fileName = "c:\\Isshinryu\\" + lbFiles.SelectedItem.ToString();
            string executableFileName = "";

            if (rbAdobeReader.Checked)
                //executableFileName = @"C:\Program Files\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe";
                executableFileName = @"C:\Program Files\Adobe\Acrobat DC\Acrobat\Acrobat.exe";
            else
                executableFileName = @"C:\Program Files (x86)\Foxit Software\Foxit Reader\FoxitReader.exe";

            Pdf.showPDF(fileName, executableFileName);
        }
    }
}
