using Board.Domain.Models.Enum;

namespace Board.Domain.Models.DTO
{
    public class ArticleReqDTO
    {
        /// <summary>
        /// 文章類別ID
        /// </summary>
        public EnumCategory? CatId { get; set; }
        /// <summary>
        /// 文章標題
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 新文章內容
        /// </summary>
        public string NewContent { get; set; }
    }
}
