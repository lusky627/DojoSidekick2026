


namespace DojoSidekick
{
    public struct dskConfig
    {
        public string pdfExecutableAdobe;
        public string pdfExecutableFoxit;
    }

    
    
    public class dskClass
    {
        public static System.Reflection.Assembly assemblyVersion = System.Reflection.Assembly.GetExecutingAssembly();
        public static string strAppPath = System.IO.Path.GetDirectoryName(assemblyVersion.Location);

        public static void saveINI()
        {

        }

        public void loadINI(string iniFile)
        {

            //// Don't try to open the file if someone else is messing with it...
            ////if (MainForm.svConfigReadWriteActive)
            ////    return false;
            //Main. = true;
            //Console.WriteLine("Reading dsk Config " + strAppPath + svConfigurationFileName);
            //XmlDocument doc = new XmlDocument();
            //doc.PreserveWhitespace = true;
            //try
            //{
            //    doc.Load(strAppPath + svConfigurationFileName);
            //    string returnValue;
            //    string configGroup = "Configuration";

            //    returnValue = getConfigValue(doc, configGroup, "refreshFPS");
            //    if (returnValue != "Error")
            //    {
            //        svConfig.refreshFPS = int.Parse(returnValue);
            //        svConfig.refreshFPSIntervalMs = (int)((1.0m / (decimal)svConfig.refreshFPS) * 1000);
            //        //MessageBox.Show("FPS: " + svConfig.refreshFPS.ToString() + " - Interval: " + svConfig.refreshFPSIntervalMs.ToString());
            //    }

            //    else
            //    {
            //        svConfig.refreshFPS = 20;
            //        svConfig.refreshFPSIntervalMs = (int)((1.0m / (decimal)svConfig.refreshFPS) * 1000);
            //    }

            //    returnValue = getConfigValue(doc, configGroup, "zoomWindowCount");
            //    if (returnValue != "Error")
            //        svConfig.zoomWindowCount = int.Parse(returnValue);
            //    else
            //        svConfig.zoomWindowCount = 3;

            //    // Zoom Window Configurations
            //    returnValue = getConfigValue(doc, configGroup, "mainZoomConfig");
            //    if (returnValue != "Error")
            //        svConfig.mainZoomConfig = parseZoomConfig(returnValue.ToString());
            //    else
            //    {
            //        svConfig.mainZoomConfig = new zoomConfig();
            //        svConfig.mainZoomConfig.scrollX = 0;
            //        svConfig.mainZoomConfig.scrollY = 0;
            //        svConfig.mainZoomConfig.zoomValue = 1;
            //    }
            //    Console.WriteLine("Main Zoom Config from readSVConfig: " + svConfig.mainZoomConfig.scrollX.ToString() + "-" + svConfig.mainZoomConfig.scrollY.ToString() + "-" + svConfig.mainZoomConfig.zoomValue.ToString());
            //    returnValue = getConfigValue(doc, configGroup, "wagonReferenceMM");
            //    if (returnValue != "Error")
            //        svConfig.wagonReferenceMM = decimal.Parse(returnValue.ToString());

            //    returnValue = getConfigValue(doc, configGroup, "wagonReferencePixel");
            //    if (returnValue != "Error")
            //        svConfig.wagonReferencePixel = int.Parse(returnValue.ToString());

            //    returnValue = getConfigValue(doc, configGroup, "verticalPixelsPerMM");
            //    if (returnValue != "Error")
            //        svConfig.verticalPixelsPerMM = int.Parse(returnValue.ToString());

            //    returnValue = getConfigValue(doc, configGroup, "mainImageHeight");
            //    if (returnValue != "Error")
            //        svConfig.mainImageHeight = int.Parse(returnValue.ToString());

            }

    }
}
