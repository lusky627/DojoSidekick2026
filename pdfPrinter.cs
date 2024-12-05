using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DojoSidekick
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;


    public class Pdf
        {
            public static Boolean PrintPDFs(string pdfFileName, string executableFileName)
            {
                try
                { 

                    Process proc = new Process();
                    proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    proc.StartInfo.Verb = "print";
                    //@"C:\Program Files (x86)\Adobe\Reader 11.0\Reader\AcroRd32.exe";
                    //@"C:\Program Files (x86)\Foxit Software\Foxit Reader\FoxitReader.exe";
                    //Define location of adobe reader/command line
                    //switches to launch adobe in "print" mode
                    proc.StartInfo.FileName = executableFileName;
                    //proc.StartInfo.FileName = 

                    proc.StartInfo.Arguments = String.Format(@"/p /h {0}", pdfFileName);
                    proc.StartInfo.UseShellExecute = false;
                    proc.StartInfo.CreateNoWindow = true;

                    proc.Start();
                    proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    if (proc.HasExited == false)
                    {
                        proc.WaitForExit(10000);
                    }

                    proc.EnableRaisingEvents = true;

                    proc.Close();
                    KillAdobe("AcroRd32");
                    KillAdobe("FoxitReader");
                    MessageBox.Show(pdfFileName + " Sent to Printer...","Print Complete", MessageBoxButtons.OK);

                return true;
                }
                catch (Exception e)
                {
                MessageBox.Show(e.Message, "Print Error", MessageBoxButtons.OK);
                return false;
                }
            }


        public static Boolean showPDF(string pdfFileName, string executableFileName)
        {
            try
            {
                Process proc = new Process();
                proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                proc.StartInfo.Verb = "print";

                proc.StartInfo.FileName = executableFileName;
                //proc.StartInfo.FileName = 

                proc.StartInfo.Arguments = String.Format(@"/s {0}", pdfFileName);
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true;

                proc.Start();
                proc.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                if (proc.HasExited == false)
                {
                    proc.WaitForExit(10000);
                }

                proc.EnableRaisingEvents = true;
                proc.Close();
           
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Print Error", MessageBoxButtons.OK);
                return false;
            }
        }


        //For whatever reason, sometimes adobe likes to be a stage 5 clinger.
        //So here we kill it with fire.
        private static bool KillAdobe(string name)
            {
                foreach (Process clsProcess in Process.GetProcesses().Where(
                             clsProcess => clsProcess.ProcessName.StartsWith(name)))
                {
                    clsProcess.Kill();
                    return true;
                }
                return false;
            }
        }//END Class
    
}
