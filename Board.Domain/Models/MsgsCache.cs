using System;

namespace Board.Domain.Models
{
    public class MsgsCache
    {
        /// <summary>
        /// 會員ID
        /// </summary>
        public int MemId { get; set; }
        /// <summary>
        /// 文章ID
        /// </summary>
        public int ArtId { get; set; }
        /// <summary>
        /// 留言發表時間
        /// </summary>
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// 留言內容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 留言鎖定時間
        /// </summary>
        public DateTime _LockDate { get; set; } = new DateTime(1980, 1, 1); //預設值
    }
}
