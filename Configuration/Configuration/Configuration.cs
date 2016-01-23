using System;
using System.Configuration;
using System.Drawing;

namespace ApplicationConfiguration
{
    public class Configuration
    {
        public static String TitleForm
        {
            get
            {
                return ConfigurationManager.AppSettings["TitleForm"];
            }
        }

        public static Image SystemLogo
        {
            get
            {
                try
                {
                    //return new Bitmap(ConfigurationManager.AppSettings["SystemLogo"]);
                    return new Bitmap(string.Concat(@Environment.CurrentDirectory, @"\Msg.png"));
                }
                catch (ArgumentException)
                {
                    return new Bitmap(1,1);
                }
                
            }
        }

        public static string ApplicationStarterAssemblyPath
        {
            get { return ConfigurationManager.AppSettings["ApplicationStarterAssemblyPath"]; }
        }

        public static string ClassApplicationStarter
        {
            get { return ConfigurationManager.AppSettings["ClassApplicationStarter"]; }
        }

        public static string MethodClassApplicationStarter
        {
            get { return ConfigurationManager.AppSettings["MethodClassApplicationStarter"]; }
        }
    }
}
