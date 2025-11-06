namespace Board.Domain.Models
{
    public class Report
    {
        /// <summary>
        /// 檢舉ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 文章或留言ID
        /// </summary>
        public int ArtMsgId { get; set; }
        /// <summary>
        /// 判斷是文章還是留言 0:文章, 1:留言
        /// </summary>
        public bool Decide { get; set; }
        /// <summary>
        /// 檢舉主旨
        /// </summary>
        public string Subject { get; set; }
        /// <summary>
        /// 判斷是否處理 0:未處理,1:已處理
        /// </summary>
        public bool IsProcessed { get; set; }
        /// <summary>
        /// 檢舉內容
        /// </summary>
        public string Content { get; set; }
    }
}



