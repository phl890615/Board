using System;

namespace Board.Domain.Models.DTO
{
    public class ViewMemberRespDTO
    {
        /// <summary>
        /// 會員Id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 會員名稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 會員手機
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 解鎖日期
        /// </summary>
        public DateTime UnbanDate { get; set; }
    }
}
