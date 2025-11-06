using System;

namespace Board.Domain.Models.DTO
{
    public class LoginJwtDTO
    {
        /// <summary>
        /// 會員ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 會員名稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 解鎖時間
        /// </summary>
        public DateTime UnbanDate { get; set; }
    }
}
