namespace Board.Domain.Models.DTO
{
    public class MessageReqDTO
    {
        /// <summary>
        /// 留言ID
        /// </summary>
        public int Id { get; set; }        
        /// <summary>
        /// 新文章內容
        /// </summary>
        public string NewContent { get; set; }
    }
}
