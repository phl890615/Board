using Autofac.Features.Indexed;
using Board.Ap.IApplibs;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using NLog;
using System;
using System.Timers;

namespace Board.Ap.Applibs
{
    public class AutoJudgmentHandler : IAutoJudgmentHandler
    {
        // SQL
        private readonly IManagerRepository _managerRepository;
        // Txt
        private readonly ITxtRepository _txtRepository;
        // 日誌紀錄
        private readonly Logger _log;
        // 定時器
        private readonly Timer _timer;


        public AutoJudgmentHandler(IManagerRepository managerRepository, IIndex<string, Logger> loggerIndex, ITxtRepository txtRepository)
        {
            _managerRepository = managerRepository;
            _txtRepository = txtRepository;
            _log = loggerIndex["Managers"];

            DateTime today2PM = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 14, 0, 0);
            DateTime next2PM;
            // 如果時間已過今天下午2點，設置為明天下午2點
            if (DateTime.Now > today2PM)
            {
                next2PM = today2PM.AddDays(1);
            }
            else // 否則設置為今天下午2點
            {
                next2PM = today2PM;
            }

            // 計算從現在到下一個下午2點的毫秒數
            double executionTime = (next2PM - DateTime.Now).TotalMilliseconds;
            // 初始化定時器
            _timer = new Timer(executionTime);
            _timer.Elapsed += OnTimedEvent; // 註冊事件處理器，每次間隔時間結束時，會調用OnTimedEvent方法
            _timer.AutoReset = false; // 間隔時間結束時，設置定時器不自動重置
            _timer.Enabled = false; // 初始化時不啟動
        }

        /// <summary>
        /// 啟動定時器
        /// </summary>
        public void StartProcessing()
        {
            _timer.Enabled = true;
        }

        /// <summary>
        /// 關閉定時器
        /// </summary>
        public void StopProcessing()
        {
            _timer.Enabled = false;
        }

        /// <summary>
        /// 定時器事件處理器
        /// </summary>
        private void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            // 暫停計時器
            StopProcessing();
            // 處理事件
            ProcessDelArtMsg();
            // 設置定時器為24小時後再觸發
            _timer.Interval = 24 * 60 * 60 * 1000; // 24小時的毫秒數
            // 繼續計時器
            StartProcessing();
        }

        /// <summary>
        /// 文章及留言刪除時間判斷
        /// </summary>
        public void ProcessDelArtMsg()
        {
            DateTime dateNow = DateTime.Now;
            // 執行SQL
            (Exception ex, int[] artIds, (int, int)[] artAndMsgIds) = _managerRepository.DelArtMsgByLockDate(dateNow);

            if (ex != null || artIds == null || artAndMsgIds == null)
            {
                _log.Warn($"DelArtMsgByLockDate error: {ex}");
                return;
            }

            if (artIds.Length != 0)
            {
                // 執行刪除整個文章資料夾
                foreach (int artId in artIds)
                {
                    (Exception exDelFolder, bool folderResult) = _txtRepository.DelFolder(artId.ToString(), false);

                    if (exDelFolder != null || !folderResult)
                    {
                        _log.Warn($"DelFolder error for artId {artId}: {exDelFolder}");
                    }

                    _log.Info($"成功刪除 FolderName: {artId} 的資料夾");
                }
            }

            if (artAndMsgIds.Length != 0)
            {
                foreach ((int artId, int msgId) in artAndMsgIds)
                {
                    // 執行刪除留言.txt檔
                    (Exception exDelTxt, bool fileResult) = _txtRepository.DelTxt(artId.ToString(), $"{artId}-{msgId}");

                    if (exDelTxt != null || !fileResult)
                    {
                        _log.Warn($"DelTxt error for artId {artId} and msgId {msgId}: {exDelTxt}");
                    }

                    _log.Info($"成功刪除 FolderName: {artId} 資料夾裡, txtName: {artId}-{msgId}的檔案");
                }
            }
        }

        /// <summary>
        /// 實現Dispose()
        /// </summary>
        public void Dispose()
        {
            // 停止和釋放計時器
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
        }
    }
}
