using Autofac.Features.Indexed;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Timers;

namespace Board.Ap.Applibs
{
    public class BulkRequestHandler : IBulkRequestHandler
    {
        // SQL
        private readonly IArticleRepository _articleRepository;
        // Txt
        private readonly ITxtRepository _txtRepository;
        // 日誌紀錄
        private readonly Logger _log;
        // 定時器
        private readonly Timer _timer;
        // ConcurrentDictionary.LikesCache
        private readonly ConcurrentDictionary<string, LikesCache> _likesCaches = new ConcurrentDictionary<string, LikesCache>();
        // ConcurrentDictionary.MsgsCache
        private readonly ConcurrentDictionary<string, MsgsCache> _msgsCaches = new ConcurrentDictionary<string, MsgsCache>();

        public BulkRequestHandler(IArticleRepository articleRepository, IIndex<string, Logger> loggerIndex, ITxtRepository txtRepository)
        {
            _articleRepository = articleRepository;
            _txtRepository = txtRepository;
            _log = loggerIndex["Members"];
            _timer = new Timer(30000); // 間隔時間設置為30秒
            _timer.Elapsed += OnTimedEvent; // 註冊事件處理器，每次間隔時間結束時，會調用OnTimedEvent方法
            _timer.AutoReset = true; // 間隔時間結束時，設置定時器自動重置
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
            //處理事件
            ProcessLikesCaches();
            ProcessMsgsCaches();
            // 繼續計時器
            StartProcessing();
        }

        /// <summary>
        /// 獲取Timer時間內，request按讚的資料
        /// </summary>
        public void AddLikesCache(int artId, int memId)
        {
            string key = $"{artId}-{memId}";
            LikesCache likesCache = new LikesCache
            {
                ArtId = artId,
                MemId = memId
            };

            // 將資料新增至字典中，TryAdd
            _likesCaches.TryAdd(key, likesCache);
        }

        /// <summary>
        /// 檢查_likesCaches是否包含指定的key
        /// </summary>
        public bool CheckLikesCache(int artId, int memId)
        {
            string key = $"{artId}-{memId}";
            return _likesCaches.ContainsKey(key);
        }

        /// <summary>
        /// 獲取Timer時間內，request取消按讚
        /// </summary>
        public void DelLikesCache(int artId, int memId)
        {
            string key = $"{artId}-{memId}";

            // 從字典中移除資料
            _likesCaches.TryRemove(key, out _);
        }

        /// <summary>
        /// 處理LikesCaches中的資料
        /// </summary>
        public void ProcessLikesCaches()
        {
            // 先檢查字典是否有資料
            if (!_likesCaches.Any()) return;

            List<(int MemId, int ArtId)> likesList = _likesCaches.Values.Select(like => (like.MemId, like.ArtId)).ToList();

            // 清除字典
            _likesCaches.Clear();

            if (likesList.Count > 0)
            {
                (Exception ex, bool result) = _articleRepository.AddLikes(likesList);

                if (ex != null || !result)
                {
                    _log.Warn($"Addlikes error: {ex}");
                }
            }
        }

        /// <summary>
        /// Timer時間內，request新增留言的資料
        /// </summary>
        public void AddMsgsCache(int memId, int artId, DateTime createDate, string content, DateTime lockDate, string guidString)
        {
            string key = $"{artId}-{memId}-{guidString}";
            MsgsCache msgsCache = new MsgsCache
            {
                MemId = memId,
                ArtId = artId,
                CreateDate = createDate,
                Content = content,
                _LockDate = lockDate
            };

            // 將資料新增至字典中，TryAdd
            _msgsCaches.TryAdd(key, msgsCache);
        }

        /// <summary>
        /// 檢查_msgsCaches是否包含指定的key
        /// </summary>
        public bool CheckMsgsCache(int artId, int memId, string guidString)
        {
            string key = $"{artId}-{memId}-{guidString}";
            return _msgsCaches.ContainsKey(key);
        }

        /// <summary>
        /// Timer時間內，request取消留言
        /// </summary>
        public void DelMsgsCache(int artId, int memId, string guidString)
        {
            string key = $"{artId}-{memId}-{guidString}";
            // 從字典中移除資料
            _msgsCaches.TryRemove(key, out _);
        }

        /// <summary>
        /// Timer時間內，request修改留言
        /// </summary>
        public void EditMsgsCache(int artId, int memId, string newContent, string guidString)
        {
            string key = $"{artId}-{memId}-{guidString}";

            if (_msgsCaches.TryGetValue(key, out MsgsCache msgsCache))
            {
                // 先準備舊資料
                MsgsCache originalMsgsCache = msgsCache;
                // 修改內容
                msgsCache.Content = newContent;
                // 將資料更新
                _msgsCaches.TryUpdate(key, msgsCache, originalMsgsCache);
            }
        }

        /// <summary>
        /// 處理MsgsCaches中的資料
        /// </summary>
        public void ProcessMsgsCaches()
        {
            // 先檢查字典是否有資料
            if (!_msgsCaches.Any()) return;

            // 從 _msgsCaches 中提取所有資料
            List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate, string Content)> msgsList = _msgsCaches
                .Select(request => (request.Key, request.Value.MemId, request.Value.ArtId, request.Value.CreateDate, request.Value._LockDate, request.Value.Content))
                .ToList();

            // 清除字典_msgsCaches
            _msgsCaches.Clear();

            // 從msgsList抓取資料，排除 Content
            List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)> addMsgsList = msgsList
                .Select(o => (o.Key, o.MemId, o.ArtId, o.CreateDate, o._LockDate))
                .ToList();

            // 執行SQL
            (Exception ex, (string key, int msgId)[] keyMsgIds) = _articleRepository.AddMsgs(addMsgsList);

            if (ex != null || keyMsgIds == null)
            {
                _log.Warn($"AddMsgs error: {ex}");
                return;
            }

            if (keyMsgIds.Length == 0)
            {
                _log.Info("AddMsgs進庫後無符合的資料，keyMsgIds空集合");
                return;
            }


            // 使用key做匹配，並新增txt檔案
            foreach ((string key, int msgId) in keyMsgIds)
            {
                (string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate, string Content) msg = msgsList.FirstOrDefault(o => o.Key == key);

                if (msg != default)
                {
                    (Exception addTxtEx, bool result) = _txtRepository.AddTxt(msg.ArtId.ToString(), $"{msg.ArtId}-{msgId}", msg.Content, false);

                    if (addTxtEx != null || !result)
                    {
                        _log.Warn($"AddTxt error: {addTxtEx}");
                        continue;
                    }

                    _log.Info($"成功新增留言 Txt 文件: {msg.ArtId}-{msgId}.txt");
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

            // 清除字典
            _likesCaches.Clear();
            _msgsCaches.Clear();
        }
    }
}

