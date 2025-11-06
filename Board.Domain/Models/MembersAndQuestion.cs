using Board.Domain.Models.Enum;
using System;

namespace Board.Domain.Models
{
    public class UserAndQA
    {
        public Members User { get; set; }
        public Question QA { get; set; }
    }
    public class Members
    {
        /// <summary>
        /// 會員Id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 密碼
        /// </summary>
        public string Password { get; set; }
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
        public DateTime Birth { get; set; } = new DateTime(1980, 1, 1); //預設值
        /// <summary>
        /// 文章或留言鎖定次數
        /// </summary>
        public byte ReportNum { get; set; }
        /// <summary>
        /// 封鎖次數
        /// </summary>
        public byte BanNum { get; set; }
        /// <summary>
        /// 解鎖日期
        /// </summary>
        public DateTime UnbanDate { get; set; }
    }

    public class Question
    {
        /// <summary>
        /// 問題1
        /// </summary>
        public EnumUserPwdQ? PwdQ1 { get; set; } // 若不符合會是null
        /// <summary>
        /// 答案1
        /// </summary>
        public string PwdA1 { get; set; }
        /// <summary>
        /// 問題2
        /// </summary>
        public EnumUserPwdQ? PwdQ2 { get; set; } // 若不符合會是null
        /// <summary>
        /// 答案2
        /// </summary>
        public string PwdA2 { get; set; }
        /// <summary>
        /// 問題3
        /// </summary>
        public EnumUserPwdQ? PwdQ3 { get; set; } // 若不符合會是null
        /// <summary>
        /// 答案3
        /// </summary>
        public string PwdA3 { get; set; }
    }
}