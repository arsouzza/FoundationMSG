using System;
using System.Configuration;
using System.Drawing;

namespace ApplicationConfiguration
{
    public class Configuration
    {
        #region Public Properties

        public static string ApplicationStarterAssemblyPath
        {
            get { return ConfigurationManager.AppSettings["ApplicationStarterAssemblyPath"]; }
        }

        public static string ClassApplicationStarter
        {
            get { return ConfigurationManager.AppSettings["ClassApplicationStarter"]; }
        }

        public static Image Liv3Logo
        {
            get
            {
                try
                {
                    //return new Bitmap(ConfigurationManager.AppSettings["SystemLogo"]);
                    return new Bitmap(string.Concat(@Environment.CurrentDirectory, @"\Liv3.png"));
                }
                catch (ArgumentException)
                {
                    return new Bitmap(1, 1);
                }
            }
        }

        public static string MethodClassApplicationStarter
        {
            get { return ConfigurationManager.AppSettings["MethodClassApplicationStarter"]; }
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
                    return new Bitmap(1, 1);
                }
            }
        }

        public static String TitleForm
        {
            get
            {
                return ConfigurationManager.AppSettings["TitleForm"];
            }
        }

        #endregion
    }
}