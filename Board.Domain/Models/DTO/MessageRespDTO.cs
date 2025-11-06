using System;

namespace Board.Domain.Models.DTO
{
    [Serializable] // 可序列化
    public class MessageRespDTO
    {
        /// <summary>
        /// 留言ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 會員名稱
        /// </summary>
        public string MemNickname { get; set; }
        /// <summary>
        /// 留言內容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 留言發表時間
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}
