using Board.Ap.IApplibs;
using Jose;
using System;
using System.Collections.Generic;
using System.Text;

namespace Board.Ap.Applibs
{
    public class JwtAuthUtil : IJwtAuthUtil
    {
        private readonly string _secrekey = string.Empty;
        public JwtAuthUtil(string secrekey)
        {
            _secrekey = secrekey;
        }

        /// <summary>
        /// JwtToken 生成功能
        /// </summary>
        public string GenerateToken(int id, string email, string nickname, DateTime unbanDate)
        {
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "id", id},
                { "email", email},
                { "nickname", nickname},
                { "unbanDate", unbanDate},
                { "exp", DateTime.Now.AddMinutes(30).ToString() } // JwtToken 時效設定 30 分
            };

            // 產生 JwtToken
            string token = JWT.Encode(payload, Encoding.UTF8.GetBytes(_secrekey), JwsAlgorithm.HS512);
            return token;
        }

        /// <summary>
        /// 生成刷新效期的 JwtToken
        /// </summary>
        public string ExpRefreshToken(Dictionary<string, object> tokenData)
        {
            // payload 從原本 token 傳遞的資料沿用，並刷新效期
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "id", tokenData["id"] },
                { "email", tokenData["email"] },
                { "nickname", tokenData["nickname"] },
                { "unbanDate", tokenData["unbanDate"] },
                { "exp", DateTime.Now.AddMinutes(30).ToString() } // JwtToken 時效刷新設定 30 分
            };

            //產生刷新時效的 JwtToken
            string token = JWT.Encode(payload, Encoding.UTF8.GetBytes(_secrekey), JwsAlgorithm.HS512);
            return token;
        }

        /// <summary>
        /// 將 Token 解密取得夾帶的資料
        /// </summary>
        public Dictionary<string, object> GetToken(string token)
        {
            return JWT.Decode<Dictionary<string, object>>(token, Encoding.UTF8.GetBytes(_secrekey), JwsAlgorithm.HS512);
        }
    }
}

