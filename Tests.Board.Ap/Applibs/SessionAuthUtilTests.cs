using Board.Ap.Applibs;
using Board.Domain.Models;
using Board.Domain.Models.Enum;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Tests.Board.Ap.Applibs
{
    [TestClass()]
    public class SessionAuthUtilTests
    {
        private SessionAuthUtil _sessionAuthUtil;
        private SessionData _sessionData;

        [TestInitialize]
        public void Init()
        {
            _sessionAuthUtil = new SessionAuthUtil();

            int id = 1;
            EnumPermissions level = (EnumPermissions)63;

            _sessionData = _sessionAuthUtil.GenerateSessionData(id, level);            
        }

        [TestMethod()]
        public void IsValidTest()
        {
            // 先檢查正確的情境
            Assert.IsNotNull(_sessionData);
            Assert.IsTrue(_sessionAuthUtil.IsValidSession(_sessionData.SessionId));

            // 將時間設置為過期
            _sessionData.SessionTimeout = DateTime.Now.AddMinutes(-5);

            // Assert
            Assert.IsFalse(_sessionAuthUtil.IsValidSession(_sessionData.SessionId));

            // 將SessionId改成錯誤的
            Init();
            // Act
            _sessionData.SessionId = "WrongSessionId";
            // Assert
            Assert.IsFalse(_sessionAuthUtil.IsValidSession(_sessionData.SessionId));
        }

        [TestMethod()]
        public void GetSessionDataTest()
        {
            // 正確情境
            // Act
            SessionData getSessionData = _sessionAuthUtil.GetSessionData(_sessionData.SessionId);

            // Assert
            Assert.IsNotNull(getSessionData);
            Assert.AreEqual(_sessionData.Id, getSessionData.Id);
            Assert.AreEqual(_sessionData.Level, getSessionData.Level);
            Assert.AreEqual(_sessionData.SessionId, getSessionData.SessionId);
            Assert.AreEqual(_sessionData.SessionTimeout, getSessionData.SessionTimeout);

            // 將SessionId改成錯誤的
            _sessionData.SessionId = "WrongSessionId";
            // Act
            SessionData wrongSessionData = _sessionAuthUtil.GetSessionData(_sessionData.SessionId);
            // Assert
            Assert.IsNull(wrongSessionData);
        }

        [TestMethod()]
        public void ExpRefreshSessionDataTest()
        {
            // 先將時間設置DataTimeNow
            _sessionData.SessionTimeout = DateTime.Now;

            // Art 執行完時間會是DateTime.Now.AddMinutes(30)
            _sessionAuthUtil.ExpRefreshSessionData(_sessionData.SessionId);

            // Assert
            Assert.AreEqual(DateTime.Now.AddMinutes(30), _sessionData.SessionTimeout);
        }

        [TestMethod()]
        public void DelSessionDataTest()
        {
            // Art
            _sessionAuthUtil.DelSessionData(_sessionData.SessionId);
            SessionData wrongSessionData = _sessionAuthUtil.GetSessionData(_sessionData.SessionId);

            // Assert
            Assert.IsNull(wrongSessionData);
            Assert.IsFalse(_sessionAuthUtil.IsValidSession(_sessionData.SessionId));
        }
    }
}