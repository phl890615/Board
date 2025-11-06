using Board.Domain.Models.Enum;

namespace Board.Domain.Models.DTO
{
    public class ForgetPwdReqDTO
    {
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 問題
        /// </summary>
        public EnumUserPwdQ? PwdQ { get; set; } // 若不符合會是null
        /// <summary>
        /// 答案
        /// </summary>
        public string PwdA { get; set; }
        /// <summary>
        /// 新密碼
        /// </summary>
        public string NewPwd { get; set; }
    }    
}