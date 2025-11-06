using System;
using System.Configuration;
using System.IO;

namespace Tests.Board.Persistent
{
    public class ConfigHelper
    {
        // SQL 連線字串
        public static string DbConnString = ConfigurationManager.ConnectionStrings["DbConnectionString"].ConnectionString;

        // TokenKey
        public static string Secrekey = ConfigurationManager.AppSettings["TokenKey"];

        // TxtFilePath
        public static string TxtFilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Board.Ap", ConfigurationManager.AppSettings["TxtFilePath"]);

        // ReportTxtFilePath
        public static string ReportTxtFilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Board.Ap", ConfigurationManager.AppSettings["ReportTxtFilePath"]);

        // ExceptionFilePath
        public static string ExceptionFilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "ExceptionFile");

        // Web API host
        public static string ServiceUrl = "https://localhost:44349/";

        // SuperUser帳號
        public static string SuperUserAccount = ConfigurationManager.AppSettings["SuperUserAccount"];
        // SuperUser密碼
        public static string SuperUserPassword = ConfigurationManager.AppSettings["SuperUserPassword"];
    }
}