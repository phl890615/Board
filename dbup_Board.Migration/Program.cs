
namespace dbup_Board.Migration
{
    using System;
    using System.Configuration;
    using System.Reflection;
    using DbUp;
    using DbUp.Engine;

    class Program
    {
        static int Main(string[] args)
        {
            // 讀取連接字串
            string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();

            // 確保資料庫存在
            EnsureDatabase.For.SqlDatabase(connectionString);

            // 創建資料庫遷移器
            UpgradeEngine upgrader = DeployChanges.To
                .SqlDatabase(connectionString) // 指定目標資料庫
                .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly()) // 使用嵌入在組件中的腳本
                .LogToConsole() // 將日誌輸出到控制台
                .Build(); // 建構遷移器

            // 執行資料庫遷移
            DatabaseUpgradeResult result = upgrader.PerformUpgrade();

            // 檢查遷移結果
            if (!result.Successful)
            {
                // 如果遷移失敗，輸出錯誤訊息到控制台並返回 -1
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(result.Error);
                Console.ResetColor();
                Console.ReadLine();
                return -1;
            }

            // 如果遷移成功，輸出成功訊息到控制台並返回 0
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Success!");
            Console.ResetColor();
            Console.ReadLine();
            return 0;
        }
    }
}
