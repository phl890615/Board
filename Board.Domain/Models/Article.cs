using Board.Domain.Models.Enum;
using System;

namespace Board.Domain.Models
{
    public class Article
    {
        /// <summary>
        /// 文章ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 會員名稱
        /// </summary>
        public string MemNickname { get; set; }
        /// <summary>
        /// 文章類別ID
        /// </summary>
        public EnumCategory? CatId { get; set; }
        /// <summary>
        /// 文章標題
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 文章內容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 文章發表時間
        /// </summary>
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// 影片按讚
        /// </summary>
        public int Like { get; set; }
    }
}
