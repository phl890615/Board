using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using System;

namespace Board.Domain.Repository.SQL
{
    public interface IUserRepository
    {
        //登入
        (Exception, LoginJwtDTO) LoginInfo(string email, string password);
        //會員註冊(新)
        (Exception, bool) AddUserAndAddQA(string email, string password, string nickname, string phone, bool gender, DateTime birth, EnumUserPwdQ pwdQ1, string pwdA1, EnumUserPwdQ pwdQ2, string pwdA2, EnumUserPwdQ pwdQ3, string pwdA3);
        // 忘記密碼表單 
        (Exception, bool) ForgetPwd(string email, EnumUserPwdQ pwdQ, string pwdA, string newPwd);
        //修改密碼表單
        (Exception, bool) EditPwd(int id, string oldPwd, string newPwd);
        // 會員檢視
        (Exception, UserRespReqDTO) GetUser(int id);
        //會員修改
        (Exception, bool) EditUser(int id, string nickname, string phone, bool gender, DateTime birth);
    }
}
