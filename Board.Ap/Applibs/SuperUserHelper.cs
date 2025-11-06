using Board.Domain.Models.Enum;

namespace Board.Ap.Applibs
{
    public class SuperUserHelper
    {
        private readonly string _account = string.Empty;
        private readonly string _password = string.Empty;
        public SuperUserHelper(string account, string password)
        {
            _account = account;
            _password = password;
        }

        /// <summary>
        /// SuperUser判斷，確認後回傳權限
        /// </summary>
        public (bool , EnumPermissions) IsSuperUser(string hashAccount, string hashPassword)
        {
            if (hashAccount == _account && hashPassword == _password)
            {
                return (true, GetSuperUserPermissions());
            }

            return (false, 0);
        }

        /// <summary>
        /// 獲取權限
        /// </summary>
        private EnumPermissions GetSuperUserPermissions()
        {
            return EnumPermissions.DelManager | EnumPermissions.EditManager | EnumPermissions.AddManager | EnumPermissions.GetManager | 
                EnumPermissions.EditMemberStatus | EnumPermissions.DelReport | EnumPermissions.DelCatgory | EnumPermissions.EditCatgory | EnumPermissions.AddCatgory;
        }
    }
}
