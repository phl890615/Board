using System;

namespace Board.Domain.Models.DTO
{
    public class UserRespReqDTO
    {
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 會員名稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 會員手機
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 判斷男女 0:女, 1:男
        /// </summary>
        public bool Gender { get; set; }
        /// <summary>
        /// 會員生日
        /// </summary>
        public DateTime Birth { get; set; }
    }
}