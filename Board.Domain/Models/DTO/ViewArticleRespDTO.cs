using System;

namespace Board.Domain.Models.DTO
{
    public class ViewArticleRespDTO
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
        /// 文章類別名稱
        /// </summary>
        public string CatNickname { get; set; }
        /// <summary>
        /// 文章標題
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 文章發表時間
        /// </summary>
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// 影片讚數
        /// </summary>
        public int Like { get; set; }
    }
}
