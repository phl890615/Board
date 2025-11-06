using System;
using System.Collections.Generic;

namespace Board.Ap.IApplibs
{
    public interface IJwtAuthUtil
    {
        /// <summary>
        /// JwtToken 生成功能
        /// </summary>
        string GenerateToken(int id, string email, string nickname, DateTime unbanDate);
        /// <summary>
        /// 生成刷新效期的 JwtToken
        /// </summary>
        string ExpRefreshToken(Dictionary<string, object> tokenData);
        /// <summary>
        /// 將 Token 解密取得夾帶的資料
        /// </summary>
        Dictionary<string, object> GetToken(string token);
    }
}
