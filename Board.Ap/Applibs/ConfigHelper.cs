using System;
using System.Configuration;
using System.IO;

namespace Board.Ap.Applibs
{
    public class ConfigHelper
    {
        // SQL 連線字串
        public string DbConnString = ConfigurationManager.ConnectionStrings["DbConnectionString"].ConnectionString;

        // TokenKey
        public string Secrekey = ConfigurationManager.AppSettings["TokenKey"];

        // TxtFilePath
        public string TxtFilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, ConfigurationManager.AppSettings["TxtFilePath"]);

        // ReportTxtFilePath
        public string ReportTxtFilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, ConfigurationManager.AppSettings["ReportTxtFilePath"]);

        // Web API host
        public string ServiceUrl = "https://localhost:44349/";

        // SuperUser帳號
        public string SuperUserAccount = ConfigurationManager.AppSettings["SuperUserAccount"];
        // SuperUser密碼
        public string SuperUserPassword = ConfigurationManager.AppSettings["SuperUserPassword"];

        public ConfigHelper()
        {

        }
    }
}