using Board.Domain.Models.Enum;
using System;

namespace Board.Domain.Models
{
    public class SessionData
    {
        /// <summary>
        /// 管理者ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// SessionId
        /// </summary>
        public string SessionId { get; set; }
        /// <summary>
        /// 管理者權限
        /// </summary>
        public EnumPermissions? Level { get; set; }
        /// <summary>
        /// Session時效
        /// </summary>
        public DateTime SessionTimeout { get; set; }
    }
}
