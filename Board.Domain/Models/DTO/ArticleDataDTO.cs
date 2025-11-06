using Board.Domain.Models.Enum;
using System;
using System.Collections.Generic;

namespace Board.Domain.Models.DTO
{
    public class ArticleDataDTO
    {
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
        /// 文章發表時間
        /// </summary>
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// 影片讚數
        /// </summary>
        public int LikeCount { get; set; }
        /// <summary>
        /// 文章的留言列表
        /// </summary>
        public List<MessageDataDTO> Messages { get; set; }

    }
}
