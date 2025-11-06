using Autofac.Features.Indexed;
using Board.Ap.Filter;
using Board.Ap.IApplibs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Tests.Board.Ap.Filter
{
    [TestClass()]
    public class JwtAuthFilterTests
    {
        private JwtAuthFilter _jwtAuthFilter;
        private IJwtAuthUtil _jwtAuthUtil;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;
        private HttpRequestMessage _request;
        private HttpActionContext _actionContext;

        [TestInitialize]
        public void Init()
        {
            _jwtAuthUtil = Substitute.For<IJwtAuthUtil>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Members"].Returns(_log);

            _jwtAuthFilter = new JwtAuthFilter(_jwtAuthUtil, _loggerIndex);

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
        public void OnActionExecutingAsync_JwtTokenIsNull()
        {
            // Arrange
            _request.Headers.Authorization = null; // 模擬沒有 Authorization header

            // Act
            _jwtAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("false", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutingAsync_WrongScheme()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Basic", "JwtToken"); // 模擬 scheme 不正確

            // Act
            _jwtAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("false", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutingAsync_ExpiredJwtToken()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "JwtToken");

            Dictionary<string, object> jwtObject = new Dictionary<string, object>
            {
                { "exp", DateTime.Now.AddMinutes(-5).ToString() } // 設置過期時間
            };

            _jwtAuthUtil.GetToken(_request.Headers.Authorization.Parameter).Returns(jwtObject);

            // Act
            _jwtAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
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
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "jwtObject");

            Dictionary<string, object> jwtObject = new Dictionary<string, object>
            {
                { "exp", DateTime.Now.AddMinutes(30).ToString() } // JwtToken 時效設定 30 分
            };

            _jwtAuthUtil.GetToken(_request.Headers.Authorization.Parameter).Returns(jwtObject);

            // Act
            _jwtAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();

            // Assert
            Assert.IsNull(_actionContext.Response); // 因為成功會進入Action所以沒有Response
            Assert.IsTrue(_actionContext.Request.Properties.TryGetValue("jwtObject", out object propertiesJwtObject));
            Dictionary<string, object> userToken = propertiesJwtObject as Dictionary<string, object>;
            Assert.IsNotNull(userToken);
            Assert.AreEqual(jwtObject["exp"], userToken["exp"]); // 確認存儲的 exp 值與預期的相同
        }

        [TestMethod]
        public void OnActionExecutingAsync_GetTokenThrowsException()
        {
            // Arrange
            _request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "jwtObject");

            //當_jwtAuthUtil.GetToken 方法被調用且參數_request.Headers.Authorization.Parameter正確時，拋出一個 Exception。
            _jwtAuthUtil.When(x => x.GetToken(_request.Headers.Authorization.Parameter)).Do(x => { throw new Exception("Invalid token"); });

            // Act
            _jwtAuthFilter.OnActionExecutingAsync(_actionContext, CancellationToken.None).Wait();
            HttpResponseMessage response = _actionContext.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("JwtToken NotMatch", response.ReasonPhrase);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":false}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void OnActionExecutedAsyncTests()
        {
            // Act
            _jwtAuthFilter.OnActionExecutedAsync(new HttpActionExecutedContext(_actionContext, null), CancellationToken.None).Wait();
        }
    }
}