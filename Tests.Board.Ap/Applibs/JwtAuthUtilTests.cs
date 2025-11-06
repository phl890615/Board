using Board.Ap.Applibs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Tests.Board.Ap.Applibs
{
    [TestClass()]
    public class JwtAuthUtilTests
    {
        private JwtAuthUtil _jwtAuthUtil;

        [TestInitialize]
        public void Init()
        {
            _jwtAuthUtil = new JwtAuthUtil("aa88889999");
        }

        [TestMethod()]
        public void JwtAuthUtilTest()
        {
            //GenerateTokenTest
            int id = 1;
            string email = "test@example.com";
            string nickname = "Nickname1";
            DateTime unbanDate = new DateTime(1980, 1, 1);

            // Act
            string tokenString = _jwtAuthUtil.GenerateToken(id, email, nickname, unbanDate);

            // token不能為null, 空值
            Assert.IsFalse(string.IsNullOrWhiteSpace(tokenString));

            // Arrage
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "id", id },
                { "email", email },
                { "nickname", nickname },
                { "unbanDate", unbanDate },
                { "exp", DateTime.Now.AddMinutes(30).ToString() } // JwtToken 時效刷新設定 30 分
            };

            // Act
            Dictionary<string, object> getToken = _jwtAuthUtil.GetToken(tokenString);

            // Assert 
            Assert.IsNotNull(getToken);
            Assert.AreEqual(payload["id"], getToken["id"]);
            Assert.AreEqual(payload["email"], getToken["email"]);
            Assert.AreEqual(payload["nickname"], getToken["nickname"]);
            // 將時間傳換為UTC
            Assert.AreEqual(Convert.ToDateTime(payload["unbanDate"]).ToUniversalTime(), getToken["unbanDate"]);
            Assert.AreEqual(payload["exp"], getToken["exp"]);

            //ExpRefreshTokenTest
            string expRefreshTokenString = _jwtAuthUtil.ExpRefreshToken(getToken);

            // Assert 
            Assert.IsFalse(string.IsNullOrWhiteSpace(expRefreshTokenString));

            // Act
            Dictionary<string, object> expRefreshToken = _jwtAuthUtil.GetToken(expRefreshTokenString);

            // Assert 
            Assert.IsNotNull(expRefreshToken);
            Assert.AreEqual(getToken["id"], expRefreshToken["id"]);
            Assert.AreEqual(getToken["email"], expRefreshToken["email"]);
            Assert.AreEqual(getToken["nickname"], expRefreshToken["nickname"]);
            Assert.AreEqual(getToken["unbanDate"], expRefreshToken["unbanDate"]);
            Assert.AreEqual(DateTime.Now.AddMinutes(30).ToString(), expRefreshToken["exp"]);
        }     
    }
}