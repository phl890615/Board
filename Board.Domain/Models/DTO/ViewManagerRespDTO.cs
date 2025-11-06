using Board.Domain.Models.Enum;

namespace Board.Domain.Models.DTO
{
    public class ViewManagerRespDTO
    {
        /// <summary>
        /// 管理員ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 管理員名稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 管理員權限
        /// </summary>
        public EnumPermissions? Level { get; set; }
    }
}

