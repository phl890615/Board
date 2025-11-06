using System;

namespace Board.Ap.IApplibs
{
    public interface IAutoJudgmentHandler : IDisposable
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
        /// 文章及留言刪除時間判斷
        /// </summary>
        void ProcessDelArtMsg();
    }
}
