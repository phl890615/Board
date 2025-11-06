using Board.Domain.Models.Enum;

namespace Board.Domain.Models
{
    public class Manager
    {
        /// <summary>
        /// 管理員ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 管理員帳號
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 管理員密碼
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 管理員名稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 管理員權限
        /// </summary>
        public EnumPermissions Level { get; set; }
    }
}
