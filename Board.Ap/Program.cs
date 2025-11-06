using Board.Ap.Applibs;
using Microsoft.Owin.Hosting;
using NLog;
using System;
using System.Threading.Tasks;

namespace Board.Ap
{
    class Program
    {
        static void Main(string[] args)
        {
            // 註冊異常錯誤攔截器 
            RegisterExceptionCatch();

            ConfigHelper _config = new ConfigHelper();
            Console.WriteLine("Start OWIN host ...");

            using (WebApp.Start<Startup>(url: _config.ServiceUrl))
            {
                Console.WriteLine("Wait for a request ...");
                while (Console.ReadLine()?.ToLower() != "exit")
                {
                }
            }
        }

        // 異常錯誤攔截器
        private static void RegisterExceptionCatch()
        {
            Logger log = LogManager.GetLogger("NLogException");

            // 捕獲異常錯誤訊息
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                if (ex != null)
                {
                    log.Fatal(ex, $"異常例外訊息\r\nIsTerminating: {e.IsTerminating}\r\nMessage: {ex.Message}\r\nStackTrace: {ex.StackTrace}");
                }
            };

            // 捕獲task異常錯誤訊息
            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                if (e.Exception.InnerException != null && e.Exception.InnerException.StackTrace != null)
                {                    
                    log.Fatal(e.Exception, $"異常例外訊息\r\nObserved: {e.Observed}\r\nMessage: {e.Exception.InnerException.Message}\r\nStackTrace: {e.Exception.InnerException.StackTrace}\r\nInnerException: {e.Exception.InnerException}");
                }
                else
                {                    
                    log.Fatal(e.Exception, $"異常例外訊息\r\nObserved: {e.Observed}\r\nMessage: {e.Exception.Message}\r\nStackTrace: {e.Exception.StackTrace}\r\nInnerException: {e.Exception.InnerException}");
                }
                e.SetObserved(); // 將例外設定為已處理
            };
        }
    }
}
