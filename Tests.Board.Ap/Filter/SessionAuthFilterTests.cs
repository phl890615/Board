using Autofac.Features.Indexed;
using Board.Ap.Filter;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Models.Enum;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using NSubstitute;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Tests.Board.Ap.Filter
{
    [TestClass()]
    public class SessionAuthFilterTests
    {
        private SessionAuthFilter _sessionAuthFilter;
        private ISessionAuthUtil _sessionAuthUtil;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;
        private HttpRequestMessage _request;
        private HttpActionContext _actionContext;

        [TestInitialize]
        public void Init()
        {
            _sessionAuthUtil = Substitute.For<ISessionAuthUtil>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Managers"].Returns(_log);

            _sessionAuthFilter = new SessionAuthFilter(_sessionAuthUtil, _loggerIndex);

            _request = new HttpRequestMessage
            {
                RequestUri = new Uri("https://localhost/api")
            };

            _actionContext = new HttpActionContext
            {
                ControllerContext = new HttpControllerContext
                {
                    Request = _request
                }
            };
        }

        [TestMethod]
        public void OnActionExecutingAsync_SessionIdIsNull()
        {
            // Arrange
            _request.Headers.Authorization = null; // 模擬沒有 Authorization header

            // Act
            _sessionAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("false", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutingAsync_IsValidSessionSessionIdFalse()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "SessionId");
            string sessionId = _request.Headers.Authorization.Parameter;
            _sessionAuthUtil.IsValidSession(sessionId).Returns(false); // 模擬 sessionId 無效

            // Act
            _sessionAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("false", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutingAsync_Successful()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "SessionId");
            string sessionId = _request.Headers.Authorization.Parameter;
            SessionData sessionData = new SessionData
            {
                Id = 1,
                SessionId = "sessionId",
                Level = (EnumPermissions)255,
                SessionTimeout = DateTime.Now.AddMinutes(30)
            };

            _sessionAuthUtil.IsValidSession(sessionId).Returns(true);
            _sessionAuthUtil.GetSessionData(sessionId).Returns(sessionData);

            // Act
            _sessionAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();

            // Assert
            Assert.IsNull(_actionContext.Response); // 因為成功會進入Action所以沒有Response
            Assert.IsTrue(_actionContext.Request.Properties.TryGetValue("SessionData", out object sessionDataObj));
            SessionData propertiesSessionData = sessionDataObj as SessionData;
            Assert.IsNotNull(propertiesSessionData);
            Assert.AreEqual(sessionData.Id, propertiesSessionData.Id); // 確認存儲的值與預期的相同
            Assert.AreEqual(sessionData.SessionId, propertiesSessionData.SessionId); // 確認存儲的值與預期的相同
            Assert.AreEqual(sessionData.Level, propertiesSessionData.Level); // 確認存儲的值與預期的相同
            Assert.AreEqual(sessionData.SessionTimeout, propertiesSessionData.SessionTimeout); // 確認存儲的值與預期的相同
        }

        [TestMethod]
        public void OnActionExecutingAsync_ThrowsException()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "SessionId");
            string sessionId = _request.Headers.Authorization.Parameter;
            _sessionAuthUtil.IsValidSession(sessionId).Returns(true);

            //_sessionAuthUtil.GetSessionData 方法被調用且參數sessionId正確時，拋出一個 Exception。
            _sessionAuthUtil.When(x => x.GetSessionData(sessionId)).Do(x => { throw new Exception("Invalid SessionId"); });
            // Act
            _sessionAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("SessionId NotMatch", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutedAsyncTests()
        {
            // Act
            _sessionAuthFilter.OnActionExecutedAsync(new HttpActionExecutedContext(_actionContext, null), CancellationToken.None).Wait();
        }
    }
}