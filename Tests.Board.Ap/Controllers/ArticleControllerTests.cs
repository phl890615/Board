using Autofac.Features.Indexed;
using Board.Ap.Controllers;
using Board.Ap.IApplibs;
using Board.Domain.Helper;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using NLog;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace Tests.Board.Ap.Controllers
{
    [TestClass]
    public class ArticleControllerTests
    {
        private ArticleController _articleController;
        private IArticleRepository _articleRepository;
        private ITxtRepository _txtRepository;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;
        private IJwtAuthUtil _jwtAuthUtil;
        private IBulkRequestHandler _bulkRequestHandler;
        private Lz4CompressedHelper _lz4CompressedHelper;

        [TestInitialize]
        public void Init()
        {
            _articleRepository = Substitute.For<IArticleRepository>();
            _txtRepository = Substitute.For<ITxtRepository>();
            _jwtAuthUtil = Substitute.For<IJwtAuthUtil>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Members"].Returns(_log);
            _bulkRequestHandler = Substitute.For<IBulkRequestHandler>();
            _lz4CompressedHelper = Substitute.For<Lz4CompressedHelper>();

            HttpRequestMessage request = new HttpRequestMessage
            {
                RequestUri = new Uri("https://localhost/api")
            };

            _articleController = new ArticleController(_articleRepository, _txtRepository, _loggerIndex, _jwtAuthUtil, _bulkRequestHandler, _lz4CompressedHelper)
            {
                Request = request,
                Configuration = new HttpConfiguration()
            };
        }

        // 新增文章
        [TestMethod]
        public void AddArticleTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleJwtObjectIsNotDictionary()
        {
            // Arrange
            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleIsLock()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleEnumCategoryIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Article model = new Article { CatId = null, Title = "testTitle", Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleEnumCategoryFailed()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Article model = new Article { CatId = (EnumCategory)999, Title = "testTitle", Content = "testContent" }; // Invalid category

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, "testContent")] // 標題為空
        [DataRow("", "testContent")] // 標題為空字符串
        [DataRow(" ", "testContent")] // 標題為空白字符串
        [DataRow("testTitle", null)] // 內容為空
        [DataRow("testTitle", "")] // 內容為空字符串
        [DataRow("testTitle", " ")] // 內容為空白字符串
        public void AddArticleTitleOrContentIsNullOrWhiteSpace(string title, string content)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Article model = new Article { CatId = EnumCategory.運動, Title = title, Content = content };

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleTitleToLong()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Article model = new Article { CatId = EnumCategory.運動, Title = Guid.NewGuid().ToString() + Guid.NewGuid().ToString() + Guid.NewGuid().ToString(), Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };
            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((null, 0));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((new Exception("Database error"), 1));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleSQLExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((new Exception("Database error"), 0));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleAddTxtFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };
            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((null, 1));

            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleAddTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };
            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((null, 1));

            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt error"), true));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleAddTxtExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };
            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((null, 1));

            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt error"), false));

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddArticleSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            Article model = new Article { CatId = EnumCategory.運動, Title = "testTitle", Content = "testContent" };

            _articleRepository.AddArticle(Arg.Any<int>(), model.CatId.Value, Arg.Any<string>(), Arg.Any<DateTime>()).Returns((null, 1));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, true));

            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            // Act
            IHttpActionResult actionResult = _articleController.AddArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 單一文章頁面
        [TestMethod]
        public void GetArticleTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            int id = 1;
            int offset = 1;

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(id, offset);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleJwtObjectIsNotDictionary()
        {
            // Arrange
            int id = 1;
            int offset = 1;

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(id, offset);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(0, 1)]
        [DataRow(-1, 1)]
        [DataRow(1, -1)]
        public void GetArticleWrongIdAndOffset(int id, int offset)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(id, offset);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database error"), null));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleSQLNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, null));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, new ArticleDataDTO()));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("GetTxt Error"), "1"));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleTxtNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, new ArticleDataDTO()));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, null));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleTxtSpace()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, new ArticleDataDTO()));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, " "));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleSuccessfulButNoMessages()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            ArticleDataDTO articleData = new ArticleDataDTO
            {
                MemNickname = "Nickname1",
                CatId = EnumCategory.運動,
                Title = "testTitle",
                CreateDate = DateTime.Now,
                LikeCount = 10,
                Messages = new List<MessageDataDTO>()
            };

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, articleData));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, "testContent"));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            // 進一步檢查返回的內容
            string responseContent = response.Content.ReadAsStringAsync().Result;

            // 解析返回的 JSON
            ArticleRespDTO getArticle = JsonConvert.DeserializeObject<ArticleRespDTO>(responseContent);

            // 檢查返回的內容是否正確
            Assert.AreEqual(articleData.MemNickname, getArticle.MemNickname);
            Assert.AreEqual(Enum.GetName(typeof(EnumCategory), articleData.CatId), getArticle.CatNickname);
            Assert.AreEqual(articleData.Title, getArticle.Title);
            Assert.AreEqual(articleData.CreateDate, getArticle.CreateDate);
            Assert.AreEqual(articleData.LikeCount, getArticle.Like);
            Assert.AreEqual("", getArticle.CompressedMessages);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        [TestMethod]
        public void GetArticleMessagesException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleDataDTO articleData = new ArticleDataDTO
            {
                MemNickname = "Nickname1",
                CatId = EnumCategory.運動,
                Title = "testTitle",
                CreateDate = DateTime.Now,
                LikeCount = 10,
                Messages = Enumerable.Range(1, 20).Select(i => new MessageDataDTO
                {
                    Id = i,
                    MemNickname = "Nickname" + i,
                    CreateDate = DateTime.Now.AddMinutes(-i)
                }).ToList()
            };

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, articleData));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, "testContent"));

            _txtRepository.GetMsgTxts(Arg.Any<string>(), Arg.Any<string[]>()).Returns((new Exception("GetMsgTxts error"), new string[0]));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleMessagesWrongLength()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleDataDTO articleData = new ArticleDataDTO
            {
                MemNickname = "Nickname1",
                CatId = EnumCategory.運動,
                Title = "testTitle",
                CreateDate = DateTime.Now,
                LikeCount = 10,
                Messages = Enumerable.Range(1, 20).Select(i => new MessageDataDTO
                {
                    Id = i,
                    MemNickname = "Nickname" + i,
                    CreateDate = DateTime.Now.AddMinutes(-i)
                }).ToList()
            };

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, articleData));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, "testContent"));

            _txtRepository.GetMsgTxts(Arg.Any<string>(), Arg.Any<string[]>()).Returns((null, new string[10]));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetArticleSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            ArticleDataDTO articleData = new ArticleDataDTO
            {
                MemNickname = "Nickname1",
                CatId = EnumCategory.運動,
                Title = "testTitle",
                CreateDate = DateTime.Now,
                LikeCount = 10,
                Messages = Enumerable.Range(1, 20).Select(i => new MessageDataDTO
                {
                    Id = i,
                    MemNickname = "Nickname" + i,
                    CreateDate = DateTime.Now.AddMinutes(-i)
                }).ToList()
            };

            _articleRepository.GetArticleAndGetMsgs(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, articleData));
            _txtRepository.GetTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, "testContent"));

            string[] msgTxts = Enumerable.Range(1, 20).Select(i => $"testTxt{i}").ToArray();

            _txtRepository.GetMsgTxts(Arg.Any<string>(), Arg.Any<string[]>()).Returns((null, msgTxts));

            // Act
            IHttpActionResult actionResult = _articleController.GetArticle(1, 1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            // 進一步檢查返回的內容
            string responseContent = response.Content.ReadAsStringAsync().Result;

            // 解析返回的 JSON
            ArticleRespDTO getArticle = JsonConvert.DeserializeObject<ArticleRespDTO>(responseContent);

            // 檢查返回的內容是否正確
            Assert.AreEqual(articleData.MemNickname, getArticle.MemNickname);
            Assert.AreEqual(Enum.GetName(typeof(EnumCategory), articleData.CatId), getArticle.CatNickname);
            Assert.AreEqual(articleData.Title, getArticle.Title);
            Assert.AreEqual(articleData.CreateDate, getArticle.CreateDate);
            Assert.AreEqual(articleData.LikeCount, getArticle.Like);
            Assert.IsFalse(string.IsNullOrWhiteSpace(getArticle.CompressedMessages));

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 編輯文章
        [TestMethod]
        public void EditArticleTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleJwtObjectIsNotDictionary()
        {
            // Arrange
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleIsLock()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleWrongId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(0, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleWrongIdAndModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(0, null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleEnumCategoryIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = null, Title = "testTitle", NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleEnumCategoryFailed()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = (EnumCategory)999, Title = "testTitle", NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, "testContent")] // 標題為空
        [DataRow("", "testContent")] // 標題為空字符串
        [DataRow(" ", "testContent")] // 標題為空白字符串
        [DataRow("testTitle", null)] // 內容為空
        [DataRow("testTitle", "")] // 內容為空字符串
        [DataRow("testTitle", " ")] // 內容為空白字符串
        public void EditArticleTitleOrContentIsNullOrWhiteSpace(string title, string newContent)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = title, NewContent = newContent };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleTitleToLong()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"), NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [TestMethod]
        public void EditArticleSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((new Exception("Database error"), false));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };

            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleEditTxtFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };
            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleEditTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };
            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("AddTxt error"), true));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleEditTxtExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };
            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("AddTxt error"), false));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            ArticleReqDTO model = new ArticleReqDTO { CatId = EnumCategory.運動, Title = "testTitle", NewContent = "testNewContent" };
            _articleRepository.EditArticle(Arg.Any<int>(), Arg.Any<int>(), model.CatId.Value, Arg.Any<string>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _articleController.EditArticle(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 刪除文章
        [TestMethod]
        public void DelArticleTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleWrongId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(0);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditArticleSQLExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleDelFolderFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleDelFolderException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("DelFolder Null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleDelFolderExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("DelFolder Null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelArticleSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            _articleRepository.DelArticle(Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _articleController.DelArticle(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 文章總覽
        [TestMethod]
        public void ViewArticleTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleJwtObjectIsNotDictionary()
        {
            // Arrange
            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleWrongPageSize()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 50 };

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleSQLNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            _articleRepository.ViewArticle(Arg.Any<int>(), model.CatId, Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>()).Returns((null, null));

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            _articleRepository.ViewArticle(Arg.Any<int>(), model.CatId, Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>()).Returns((new Exception("Database null"), new List<Article>()));

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ViewArticleSQLExceptionAndNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            _articleRepository.ViewArticle(Arg.Any<int>(), model.CatId, Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>()).Returns((new Exception("Database null"), null));

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow("testTitleKeyword")] 
        [DataRow(null)] 
        [DataRow("")]
        [DataRow(" ")] 
        public void ViewArticleSuccessfulButNoArticle(string titleKeyword)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = titleKeyword, PageIndex = 1, PageSize = 30 };

            _articleRepository.ViewArticle(Arg.Any<int>(), model.CatId, Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>()).Returns((null, new List<Article>()));

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        [TestMethod]
        public void ViewArticleSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            ViewArticleReqDTO model = new ViewArticleReqDTO { MemId = 0, CatId = EnumCategory.美食, TitleKeyword = "TitleKeyword", PageIndex = 1, PageSize = 30 };

            List<Article> articles = Enumerable.Range(1, 20).Select(i => new Article
            {
                Id = i,
                MemNickname = "Nickname" + i,
                CatId = model.CatId,
                Title = "Title" + i,
                Like = 100 - i,
                CreateDate = DateTime.Now.AddMinutes(-i)
            }).ToList();

            _articleRepository.ViewArticle(Arg.Any<int>(), model.CatId, Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>()).Returns((null, articles));

            // Act
            IHttpActionResult actionResult = _articleController.ViewArticle(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            // 進一步檢查返回的內容
            string responseContent = response.Content.ReadAsStringAsync().Result;

            // 解析返回的 JSON
            List<ViewArticleRespDTO> articlesDatas = JsonConvert.DeserializeObject<List<ViewArticleRespDTO>>(responseContent);

            // 檢查返回的內容是否正確
            Assert.AreEqual(articles.Count, articlesDatas.Count);
            foreach (Article article in articles)
            {
                ViewArticleRespDTO articlesData = articlesDatas.FirstOrDefault(a => a.Id == article.Id);
                Assert.IsNotNull(articlesData);
                Assert.AreEqual(article.MemNickname, articlesData.MemNickname);
                Assert.AreEqual(Enum.GetName(typeof(EnumCategory), article.CatId), articlesData.CatNickname);
                Assert.AreEqual(article.Title, articlesData.Title);
                Assert.AreEqual(article.CreateDate, articlesData.CreateDate);
                Assert.AreEqual(article.Like, articlesData.Like);
            }

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 新增讚
        [TestMethod]
        public void AddLikeTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _articleController.AddLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddLikeJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.AddLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddLikeWrongId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.AddLike(0);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddLikeSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            // Act
            IHttpActionResult actionResult = _articleController.AddLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // 測試是否執行一次
            _bulkRequestHandler.Received(1).AddLikesCache(Arg.Any<int>(), Arg.Any<int>());

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 刪除讚
        [TestMethod]
        public void DelLikeTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeWrongId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(0);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeIsLikesCacheSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken"); 
            _bulkRequestHandler.CheckLikesCache(Arg.Any<int>(), Arg.Any<int>()).Returns(true);

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // 測試是否執行一次
            _bulkRequestHandler.Received(1).DelLikesCache(Arg.Any<int>(), Arg.Any<int>());

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        [TestMethod]
        public void DelLikeSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _bulkRequestHandler.CheckLikesCache(Arg.Any<int>(), Arg.Any<int>()).Returns(false);

            _articleRepository.DelLike(Arg.Any<int>(), Arg.Any<int>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _bulkRequestHandler.CheckLikesCache(Arg.Any<int>(), Arg.Any<int>()).Returns(false);

            _articleRepository.DelLike(Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeSQLExceptionAndNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _bulkRequestHandler.CheckLikesCache(Arg.Any<int>(), Arg.Any<int>()).Returns(false);

            _articleRepository.DelLike(Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelLikeNoLikesCacheSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            _bulkRequestHandler.CheckLikesCache(Arg.Any<int>(), Arg.Any<int>()).Returns(false);
            _articleRepository.DelLike(Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _articleController.DelLike(1);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 新增留言
        [TestMethod]
        public void AddMsgTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            Message model = new Message { Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddMsgJwtObjectIsNotDictionary()
        {
            // Arrange
            Message model = new Message { Content = "testContent" };
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddMsgIsLock()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Message model = new Message { Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddMsgModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(1, null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(0,"testContent")] // artId為0
        [DataRow(1, null)] // 內容為空
        [DataRow(1, "")] // 內容為空字符串
        [DataRow(1, " ")] // 內容為空白字符串
        public void AddMsgdWrongArtIdAndIsNullOrWhiteSpace(int artId, string content)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Message model = new Message { Content = content };

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(artId, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddMsgSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            Message model = new Message { Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddMsg(1, model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsTrue(response.Content.ReadAsStringAsync().Result.Contains("\"Status\":true"));

            // 測試是否執行一次
            _bulkRequestHandler.Received(1).AddMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<string>(), Arg.Any<DateTime>(), Arg.Any<string>());

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 修改留言
        [TestMethod]
        public void EditMsgTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgJwtObjectIsNotDictionary()
        {
            // Arrange
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "testNewContent" };
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgIsLock()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "testNewContent" };

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(0, "testNewContent")] // artId為0
        [DataRow(1, null)] // 內容為空
        [DataRow(1, "")] // 內容為空字符串
        [DataRow(1, " ")] // 內容為空白字符串
        public void EditMsgWrongArtIdAndIsNullOrWhiteSpace(int artId, string newContent)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = newContent };

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(artId, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgIsMsgsCacheSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(true);

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // 測試是否執行一次
            _bulkRequestHandler.Received(1).EditMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>());

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        [TestMethod]
        public void EditMsgSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgSQLExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgEditTxtFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgEditTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("EditTxt null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgEditTxtExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("EditTxt null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditMsgSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            MessageReqDTO model = new MessageReqDTO { Id = 1, NewContent = "newContent" };
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.EditMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));

            _txtRepository.EditTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _articleController.EditMsg(1, "guidString", model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
                       
            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 刪除留言
        [TestMethod]
        public void DelMsgTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(0, 1, "guidString")]
        [DataRow(1, 0, "guidString")]
        [DataRow(0, 0, "guidString")]
        [DataRow(1, 1, "")]
        [DataRow(1, 1, null)]
        [DataRow(1, 1, " ")]
        [DataRow(0, 0, null)]
        [DataRow(0, 1, null)]
        [DataRow(1, 0, null)]
        public void DelMsgWrongIdAndArtIdAndGuidStringIsNullOrWhiteSpace(int artId, int id, string guidString)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(artId, id, guidString);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [TestMethod]
        public void DelMsgIsMsgsCacheSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(true);

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // 測試是否執行一次
            _bulkRequestHandler.Received(1).DelMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>());

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        [TestMethod]
        public void DelMsgSQLFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            
            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgSQLExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((new Exception("Database null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgDelTxtFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgDelTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("DelTxt null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgDelTxtExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("DelTxt null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void DelMsgSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            _bulkRequestHandler.CheckMsgsCache(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>()).Returns(false);

            _articleRepository.DelMsg(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns((null, true));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _articleController.DelMsg(1, 1, "guidString");
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }


        // 文章及留言檢舉功能
        [TestMethod]
        public void AddReportTryGetValueFalse()
        {
            // Arrange
            _articleController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(new Report());
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _articleController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(new Report());
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportIsLock()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", new DateTime(2024, 9, 9) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(new Report());
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportModelNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportWrongArtMsgId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 0 };

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow(null, "testContent")]
        [DataRow("", "testContent")]
        [DataRow(" ", "testContent")]
        [DataRow("testSubject", null)]
        [DataRow("testSubject", "")]
        [DataRow("testSubject", " ")]
        [DataRow(null, null)]
        public void AddReportSubjectAndContentIsNullOrWhiteSpace(string subject , string content)
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = subject, Content = content };

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportSubjectToLong()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = Guid.NewGuid().ToString() + Guid.NewGuid().ToString() + Guid.NewGuid().ToString(), Content = "testContent" };

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((new Exception("Database null"), 1));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportSQLWrongRepId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((null, 0));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportSQLExceptionAndWrongRepId()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((new Exception("Database null"), 0));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportAddTxtException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((null, 1));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt null"), true));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportAddTxtFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((null, 1));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportAddTxtExceptionAndFalse()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((null, 1));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt null"), false));

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddReportSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 }, { "unbanDate", DateTime.Now.AddDays(-1) } };
            _articleController.Request.Properties["jwtObject"] = jwtObject;
            Report model = new Report { ArtMsgId = 1, Subject = "testSubject", Content = "testContent" };

            _articleRepository.AddReport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<string>()).Returns((null, 1));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, true));

            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            // Act
            IHttpActionResult actionResult = _articleController.AddReport(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
                       
            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }
    }
}
