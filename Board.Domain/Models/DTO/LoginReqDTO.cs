namespace Board.Domain.Models.DTO
{
    public class LoginReqDTO
    {
        /// <summary>
        /// 帳號(Email)
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 密碼
        /// </summary>
        public string Password { get; set; }
    }    
}