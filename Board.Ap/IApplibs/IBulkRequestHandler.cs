using System;

namespace Board.Ap.IApplibs
{
    public interface IBulkRequestHandler : IDisposable
    {
        /// <summary>
        /// 啟動定時器
        /// </summary>
        void StartProcessing();
        /// <summary>
        /// 關閉定時器
        /// </summary>
        void StopProcessing();
        /// <summary>
        /// 獲取Timer時間內，request按讚的資料
        /// </summary>
        void AddLikesCache(int artId, int memId);
        /// <summary>
        /// 檢查_likesCaches是否包含指定的key
        /// </summary>
        bool CheckLikesCache(int artId, int memId);
        /// <summary>
        /// 獲取Timer時間內，request取消按讚
        /// </summary>
        void DelLikesCache(int artId, int memId);
        /// <summary>
        /// 處理LikesCaches中的資料
        /// </summary>
        void ProcessLikesCaches();
        /// <summary>
        /// Timer時間內，request新增留言的資料
        /// </summary>
        void AddMsgsCache(int memId, int artId, DateTime createDate, string content, DateTime lockDate, string guidString);
        /// <summary>
        /// 檢查_msgsCaches是否包含指定的key
        /// </summary>
        bool CheckMsgsCache(int artId, int memId, string guidString);
        /// <summary>
        /// Timer時間內，request取消留言
        /// </summary>
        void DelMsgsCache(int artId, int memId, string guidString);
        /// <summary>
        /// Timer時間內，request修改留言
        /// </summary>
        void EditMsgsCache(int artId, int memId, string newContent, string guidString);
        /// <summary>
        /// 處理MsgsCaches中的資料
        /// </summary>
        void ProcessMsgsCaches(); 
    }
}
