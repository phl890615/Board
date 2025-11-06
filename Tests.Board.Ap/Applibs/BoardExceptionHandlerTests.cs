using Autofac.Features.Indexed;
using Board.Ap.Applibs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using NSubstitute;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;

namespace Tests.Board.Ap.Applibs
{
    [TestClass()]
    public class BoardExceptionHandlerTests
    {
        private BoardExceptionHandler _boardExceptionHandler;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;
        private HttpRequestMessage _request;
        private HttpActionContext _actionContext;
        private ExceptionContext _exceptionContext;
        private ExceptionContextCatchBlock _catchBlock;

        [TestInitialize]
        public void Init()
        {
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Exception"].Returns(_log); 

            _boardExceptionHandler = new BoardExceptionHandler(_loggerIndex);

            _request = new HttpRequestMessage
            {
                RequestUri = new Uri("https://localhost/api")
            };

            // 創建模擬的 HttpActionContext，並將模擬的 HTTP 請求設置為 ControllerContext 的 Request
            _actionContext = new HttpActionContext
            {
                ControllerContext = new HttpControllerContext
                {
                    Request = _request
                }
            };

            // 創建 ExceptionContextCatchBlock
            _catchBlock = new ExceptionContextCatchBlock("TestCatchBlock", true, true);

            // 創建 ExceptionContext，並設置 ControllerContext 和模擬的異常
            _exceptionContext = new ExceptionContext(new Exception("Test exception"), _catchBlock, _request)
            {
                ControllerContext = _actionContext.ControllerContext
            };
        }
    

        [TestMethod()]
        public void HandleTest()
        {
            // Arrange
            ExceptionHandlerContext exceptionHandlerContext = new ExceptionHandlerContext(_exceptionContext);
            
            // Act
            _boardExceptionHandler.Handle(exceptionHandlerContext);
            ResponseMessageResult result = exceptionHandlerContext.Result as ResponseMessageResult;
            HttpResponseMessage response = result.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.AreEqual("{\"Status\": \"Error\"}", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void HandleNoURITest()
        {
            // Arrange
            // 因為 ExceptionContext 的構造函數不允許直接傳入 null 作為 Request，所以使用反射將 Request 設置為 null
            // typeof(ExceptionContext).GetProperty("Request") 從 ExceptionContext 類型中獲取名為 Request 的屬性
            // SetValue(_exceptionContext, null)，把 _exceptionContext 的 Request 屬性設置為 null
            typeof(ExceptionContext).GetProperty("Request").SetValue(_exceptionContext, null);

            ExceptionHandlerContext exceptionHandlerContext = new ExceptionHandlerContext(_exceptionContext);

            // Act
            _boardExceptionHandler.Handle(exceptionHandlerContext);
            ResponseMessageResult result = exceptionHandlerContext.Result as ResponseMessageResult;
            HttpResponseMessage response = result.Response;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.AreEqual("{\"Status\": \"Error\"}", response.Content.ReadAsStringAsync().Result);
        }
    }
}