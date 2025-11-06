using Board.Domain.Models.Enum;

namespace Board.Domain.Models.DTO
{
    public class ViewArticleReqDTO
    {
        /// <summary>
        /// 會員ID
        /// </summary>
        public int MemId { get; set; } = 0;
        /// <summary>
        /// 文章類別ID
        /// </summary>
        public EnumCategory CatId { get; set; }
        /// <summary>
        /// 文章標題查詢字串
        /// </summary>
        public string TitleKeyword { get; set; } = "TitleKeyword";
        /// <summary>
        /// 分頁索引
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 分頁大小
        /// </summary>
        public int PageSize { get; set; } = 30;
    }
}
