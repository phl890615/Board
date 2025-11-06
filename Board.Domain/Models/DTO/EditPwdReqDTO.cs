namespace Board.Domain.Models.DTO
{
    public class EditPwdReqDTO
    {
        /// <summary>
        /// 舊密碼
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        /// 新密碼
        /// </summary>    
        public string NewPwd { get; set; }
    }
}
