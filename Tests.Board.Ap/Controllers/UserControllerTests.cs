using Autofac.Features.Indexed;
using Board.Ap.Controllers;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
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
    public class UserControllerTests
    {
        private UserController _userController;
        private IUserRepository _userRepository;
        private IJwtAuthUtil _jwtAuthUtil;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;

        [TestInitialize]
        public void Init()
        {
            _userRepository = Substitute.For<IUserRepository>();
            _jwtAuthUtil = Substitute.For<IJwtAuthUtil>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Members"].Returns(_log);

            HttpRequestMessage request = new HttpRequestMessage
            {
                RequestUri = new Uri("https://localhost/api")
            };

            _userController = new UserController(_userRepository, _jwtAuthUtil, _loggerIndex)
            {
                Request = request,
                Configuration = new HttpConfiguration()
            };
        }

        [TestMethod]
        public void LoginLoginInfoNull()
        {
            // Act
            IHttpActionResult actionResult = _userController.Login(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow("account", null)]
        [DataRow(null, "password")]
        [DataRow("account", "   ")]
        [DataRow("   ", "password")]
        public void LoginIsNullOrWhiteSpace(string account, string password)
        {
            // Arrange
            LoginReqDTO loginReq = new LoginReqDTO { Account = account, Password = password };

            // Act
            IHttpActionResult actionResult = _userController.Login(loginReq);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow("test", "password")]
        [DataRow("@test.com", "password")]
        [DataRow("test@.com.my", "password")]
        [DataRow("test@gmail.a", "password")]
        [DataRow("test@.com", "password")]
        [DataRow("test@.com.com", "password")]
        [DataRow(".test@gmail.com", "password")]
        [DataRow("test@gmail.com.", "password")]
        [DataRow("test@gmail..com", "password")]
        public void LoginAccountRegexIsMatch(string account, string password)
        {
            // Arrange
            LoginReqDTO loginReq = new LoginReqDTO { Account = account, Password = password };

            // Act
            IHttpActionResult actionResult = _userController.Login(loginReq);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void LoginUserSQLException()
        {
            // Arrange
            LoginReqDTO loginReq = new LoginReqDTO { Account = "test@gmail.com", Password = "password" };
            _userRepository.LoginInfo(Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("Database error"), null));

            // Act
            IHttpActionResult actionResult = _userController.Login(loginReq);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void LoginUserSQLReturnsNull()
        {
            // Arrange
            LoginReqDTO loginReq = new LoginReqDTO { Account = "test@gmail.com", Password = "password" };
            _userRepository.LoginInfo(Arg.Any<string>(), Arg.Any<string>()).Returns((null, null));

            // Act
            IHttpActionResult actionResult = _userController.Login(loginReq);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }
        
        [TestMethod]
        public void LoginSuccessful()
        {
            // Arrange
            LoginReqDTO loginReq = new LoginReqDTO { Account = "test@gmail.com", Password = "password" };
            LoginJwtDTO loginJwtDTO = new LoginJwtDTO { Id = 1, Email = "test@gmail.com", Nickname = "test1", UnbanDate = new DateTime(1980, 1, 1) };
            string mockJwtToken = "mockJwtToken";

            _userRepository.LoginInfo(Arg.Any<string>(), Arg.Any<string>()).Returns((null, loginJwtDTO));
            _jwtAuthUtil.GenerateToken(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<DateTime>()).Returns(mockJwtToken);

            // Act
            IHttpActionResult actionResult = _userController.Login(loginReq);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("mockJwtToken", values.FirstOrDefault());           
        }

        // 登出
        [TestMethod()]
        public void LogoutTest()
        {
            // Act
            IHttpActionResult actionResult = _userController.Logout();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("", values.FirstOrDefault());
        }

        [TestMethod]
        public void AddUserAndAddQAModelIsNull()
        {
            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddUserAndAddQAUserIsNull()
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = null,
                QA = new Question()
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddUserAndAddQAQAIsNull()
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members(),
                QA = null
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, "password", "1234567890", "nickname")]
        [DataRow("test@example.com", null, "1234567890", "nickname")]
        [DataRow("test@example.com", "password", null, "nickname")]
        [DataRow("test@example.com", "password", "1234567890", null)]
        [DataRow(" ", "password", "1234567890", "nickname")]
        [DataRow("test@example.com", " ", "1234567890", "nickname")]
        [DataRow("test@example.com", "password", " ", "nickname")]
        [DataRow("test@example.com", "password", "1234567890", " ")]
        public void AddUserAndAddQAUserIsNullOrWhiteSpace(string email, string password, string phone, string nickname)
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = email,
                    Password = password,
                    Phone = phone,
                    Nickname = nickname
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdA1 = "answer"
                }
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow("invalid-email", "password", "0912345678", "nickname", "2020-01-01")]
        [DataRow("test@example.com", "password", "invalid-phone", "nickname", "2020-01-01")]
        [DataRow("test@example.com", "password", "0912345678", "超出20charsNickname0000000000000000000000000000", "2020-01-01")]
        [DataRow("test@example.com", "password", "0912345678", "nickname", "2099-01-01")]
        public void AddUserAndAddQAUserIsFormat(string email, string password, string phone, string nickname, string birth)
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = email,
                    Password = password,
                    Phone = phone,
                    Nickname = nickname,
                    Birth = DateTime.Parse(birth)
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdA1 = "answer"
                }
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow(null, "answer2", "answer3")]
        [DataRow("answer1", null, "answer3")]
        [DataRow("answer1", "answer2", null)]
        [DataRow(" ", "answer2", "answer3")]
        [DataRow("answer1", " ", "answer3")]
        [DataRow("answer1", "answer2", " ")]
        public void AddUserAndAddQAAnswerIsNullOrWhiteSpace(string pwdA1, string pwdA2, string pwdA3)
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdA1 = pwdA1,
                    PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                    PwdA2 = pwdA2,
                    PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                    PwdA3 = pwdA3
                }
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, EnumUserPwdQ.最喜歡的電影, EnumUserPwdQ.最喜歡的旅遊地點)]
        [DataRow(EnumUserPwdQ.最喜歡的食物, null, EnumUserPwdQ.第一次養的寵物名)]
        [DataRow(EnumUserPwdQ.最喜歡的旅遊地點, EnumUserPwdQ.最喜歡的食物, null)]
        public void AddUserAndAddQAQuestionIsNull(EnumUserPwdQ? pwdQ1, EnumUserPwdQ? pwdQ2, EnumUserPwdQ? pwdQ3)
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = pwdQ1,
                    PwdQ2 = pwdQ2,
                    PwdQ3 = pwdQ3,
                    PwdA1 = "answer1",
                    PwdA2 = "answer2",
                    PwdA3 = "answer3"
                }
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow((EnumUserPwdQ)999, EnumUserPwdQ.最喜歡的旅遊地點, EnumUserPwdQ.最喜歡的電影)]
        [DataRow(EnumUserPwdQ.第一份工作的地點, (EnumUserPwdQ)999, EnumUserPwdQ.最喜歡的旅遊地點)]
        [DataRow(EnumUserPwdQ.第一次養的寵物名, EnumUserPwdQ.最喜歡的電影, (EnumUserPwdQ)999)]
        public void AddUserAndAddIsQAQuestions(EnumUserPwdQ pwdQ1, EnumUserPwdQ pwdQ2, EnumUserPwdQ pwdQ3)
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = pwdQ1,
                    PwdQ2 = pwdQ2,
                    PwdQ3 = pwdQ3,
                    PwdA1 = "answer1",
                    PwdA2 = "answer2",
                    PwdA3 = "answer3"
                }
            };

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddUserAndAddQASQLException()
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Gender = true,
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                    PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                    PwdA1 = "answer1",
                    PwdA2 = "answer2",
                    PwdA3 = "answer3"
                }
            };

            _userRepository.AddUserAndAddQA(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>(), Arg.Any<EnumUserPwdQ>(), 
                Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>()).Returns((new Exception("Database error"), false));

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddUserAndAddQASQLFalse()
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Gender = true,
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                    PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                    PwdA1 = "answer1",
                    PwdA2 = "answer2",
                    PwdA3 = "answer3"
                }
            };

            _userRepository.AddUserAndAddQA(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>(), 
                Arg.Any<EnumUserPwdQ>(), Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void AddUserAndAddQASuccessful()
        {
            // Arrange
            UserAndQA model = new UserAndQA
            {
                User = new Members
                {
                    Email = "test@example.com",
                    Password = "password",
                    Phone = "0912345678",
                    Nickname = "nickname",
                    Gender = true,
                    Birth = new DateTime(1990, 1, 1)
                },
                QA = new Question
                {
                    PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                    PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                    PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                    PwdA1 = "answer1",
                    PwdA2 = "answer2",
                    PwdA3 = "answer3"
                }
            };

            _userRepository.AddUserAndAddQA(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>(), 
                Arg.Any<EnumUserPwdQ>(), Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>(), Arg.Any<EnumUserPwdQ>(), Arg.Any<string>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _userController.AddUserAndAddQA(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;
            
            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
        }

        // 忘記密碼
        [TestMethod]
        public void ForgetPwdModelIsNull()
        {
            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, "newpassword", "answer", EnumUserPwdQ.最喜歡的旅遊地點)]
        [DataRow("test@example.com", null, "answer", EnumUserPwdQ.最喜歡的球隊)]
        [DataRow("test@example.com", "newpassword", null, EnumUserPwdQ.最喜歡的電影)]
        [DataRow("test@example.com", "newpassword", "answer", null)]
        [DataRow(" ", "newpassword", "answer", EnumUserPwdQ.最喜歡的電影)]
        [DataRow("test@example.com", " ", "answer", EnumUserPwdQ.第一份工作的地點)]
        [DataRow("test@example.com", "newpassword", " ", EnumUserPwdQ.第一次養的寵物名)]
        public void ForgetPwd_InvalidFields(string email, string newPwd, string pwdA, EnumUserPwdQ? pwdQ)
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = email,
                NewPwd = newPwd,
                PwdA = pwdA,
                PwdQ = pwdQ
            };

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow("email")]
        [DataRow("test@.com")]
        [DataRow("test@com")]
        [DataRow("@example.com")]
        [DataRow("test@.com.")]
        [DataRow("test@@example.com")]
        [DataRow("test@ example.com")]
        public void ForgetPwdEmailFormat(string email)
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = email,
                NewPwd = "newpassword",
                PwdA = "answer",
                PwdQ = EnumUserPwdQ.最喜歡的旅遊地點
            };

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow((EnumUserPwdQ)999)]
        [DataRow((EnumUserPwdQ)(-1))]
        public void ForgetPwdIsPwdQ(EnumUserPwdQ pwdQ)
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = "test@example.com",
                NewPwd = "newpassword",
                PwdA = "answer",
                PwdQ = pwdQ
            };

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [TestMethod]
        public void ForgetPwdSQLException()
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = "test@example.com",
                NewPwd = "newpassword",
                PwdA = "answer",
                PwdQ = EnumUserPwdQ.最喜歡的旅遊地點
            };

            _userRepository.ForgetPwd(Arg.Any<string>(), model.PwdQ.Value, Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("Database error"), false));

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ForgetPwdSQLFalse()
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = "test@example.com",
                NewPwd = "newpassword",
                PwdA = "wronganswer",
                PwdQ = EnumUserPwdQ.最喜歡的旅遊地點
            };

            _userRepository.ForgetPwd(Arg.Any<string>(), model.PwdQ.Value, Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void ForgetPwdSuccessful()
        {
            // Arrange
            ForgetPwdReqDTO model = new ForgetPwdReqDTO
            {
                Email = "test@example.com",
                NewPwd = "newpassword",
                PwdA = "wronganswer",
                PwdQ = EnumUserPwdQ.最喜歡的旅遊地點
            };

            _userRepository.ForgetPwd(model.Email, model.PwdQ.Value, Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));

            // Act
            IHttpActionResult actionResult = _userController.ForgetPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;
            
            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);
        }

        // 修改密碼
        [TestMethod]
        public void EditPwdJwtTryGetValueFalse()
        {
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = "oldpassword",
                NewPwd = "newpassword"
            };

            _userController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditPwdJwtObjectIsNotDictionary()
        {
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = "oldpassword",
                NewPwd = "newpassword"
            };

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _userController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [TestMethod]
        public void EditPwdModelIsNull()
        {
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;
            // Act
            IHttpActionResult actionResult = _userController.EditPwd(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [DataTestMethod]
        [DataRow(null, "newpassword")]
        [DataRow("oldpassword", null)]
        [DataRow(" ", "newpassword")]
        [DataRow("oldpassword", " ")]
        public void EditPwdIsNullOrWhiteSpace(string oldPwd, string newPwd)
        {
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = oldPwd,
                NewPwd = newPwd
            };

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditPwdSQLException()
        {
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = "oldpassword",
                NewPwd = "newpassword"
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.EditPwd(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("Database error"), false));

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditPwdSQLFalse()
        {
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = "oldpassword",
                NewPwd = "newpassword"
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.EditPwd(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditPwdSuccessful()
        {
            // Arrange
            EditPwdReqDTO model = new EditPwdReqDTO
            {
                OldPwd = "oldpassword",
                NewPwd = "newpassword"
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.EditPwd(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));

            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            // Act
            IHttpActionResult actionResult = _userController.EditPwd(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("{\"Status\":true}", response.Content.ReadAsStringAsync().Result);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 會員檢視
        [TestMethod]
        public void GetUserTryGetValueFalse()
        {
            // Arrange
            _userController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _userController.GetUser();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetUserJwtObjectIsNotDictionary()
        {
            // Arrange
            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _userController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _userController.GetUser();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetUserSQLException()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.GetUser(Arg.Any<int>()).Returns((new Exception("Database error"), null));

            // Act
            IHttpActionResult actionResult = _userController.GetUser();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetUserSQLNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.GetUser(Arg.Any<int>()).Returns((null, null));

            // Act
            IHttpActionResult actionResult = _userController.GetUser();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void GetUserSuccessful()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            UserRespReqDTO userRespReqDTO = new UserRespReqDTO { Email = "test@gmail", Nickname = "test", Phone = "0912345678", Birth = new DateTime(2000, 05, 01), Gender = false };
            _userRepository.GetUser(Arg.Any<int>()).Returns((null, userRespReqDTO));

            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");

            // Act
            IHttpActionResult actionResult = _userController.GetUser();
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            // 進一步檢查返回的內容
            string responseContent = response.Content.ReadAsStringAsync().Result;

            // 解析返回的 JSON
            UserRespReqDTO actualUser = JsonConvert.DeserializeObject<UserRespReqDTO>(responseContent);

            // 檢查返回的內容是否正確
            Assert.AreEqual(userRespReqDTO.Email, actualUser.Email);
            Assert.AreEqual(userRespReqDTO.Nickname, actualUser.Nickname);
            Assert.AreEqual(userRespReqDTO.Phone, actualUser.Phone);
            Assert.AreEqual(userRespReqDTO.Birth, actualUser.Birth);
            Assert.AreEqual(userRespReqDTO.Gender, actualUser.Gender);

            // Cookie
            if (response.Headers.TryGetValues("jwtToken", out IEnumerable<string> values)) Assert.AreEqual("ExpRefreshToken", values.FirstOrDefault());
        }

        // 會員修改
        [TestMethod]
        public void EditUserTryGetValueFalse()
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Email = "test@example.com",
                Nickname = "nickname",
                Phone = "0912345678",
                Gender = true,
                Birth = new DateTime(1990, 1, 1)
            };

            _userController.Request.Properties.Clear();

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditUserJwtObjectIsNotDictionary()
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Email = "test@example.com",
                Nickname = "nickname",
                Phone = "0912345678",
                Gender = true,
                Birth = new DateTime(1990, 1, 1)
            };

            // 模擬一個不是 Dictionary<string, object> 的 jwtObject，userToken會是null
            _userController.Request.Properties["jwtObject"] = "JwtObject";

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditUserModelIsNull()
        {
            // Arrange
            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _userController.EditUser(null);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow(null, " ", "validPhone")]
        [DataRow(null, "validNickname", " ")]
        [DataRow(null, null, "validPhone")]
        [DataRow(null, "validNickname", null)]
        public void EditUserIsNullOrEmpty(string email, string nickname, string phone)
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Email = email,
                Nickname = nickname,
                Phone = phone
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [DataTestMethod]
        [DataRow("091234567")]     // Too short
        [DataRow("09123456789")]   // Too long
        [DataRow("09123a5678")]    // 格式錯誤
        [DataRow("1234567890")]    // 開頭非 09
        public void EditUserPhoneFormat(string phone)
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Email = null,
                Nickname = "Nickname",
                Phone = phone
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);

        }


        [DataTestMethod]
        [DataRow("超出20字數的nickname0000000000000000000000000000000000000000000000000", "1990-01-01")]
        [DataRow("Nickname", "2099-01-01")]
        public void EditUserIsNicknameOrBirth(string nickname, string birth)
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Email = null,
                Phone = "0912345678",
                Nickname = nickname,
                Birth = DateTime.Parse(birth)
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }


        [TestMethod]
        public void EditUserSQLException()
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Nickname = "Nickname",
                Phone = "0912345678",
                Gender = true,
                Birth = new DateTime(1990, 1, 1)
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;

            _userRepository.EditUser(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>()).Returns((new Exception("Database error"), false));

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditUserSQLFalse()
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Nickname = "Nickname",
                Phone = "0912345678",
                Gender = true,
                Birth = new DateTime(1990, 1, 1)
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;
            _userRepository.EditUser(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>()).Returns((null, false));

            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
            HttpResponseMessage response = actionResult.ExecuteAsync(CancellationToken.None).Result;

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("\"0\"", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void EditUserSuccessful()
        {
            // Arrange
            UserRespReqDTO model = new UserRespReqDTO
            {
                Nickname = "Nickname",
                Phone = "0912345678",
                Gender = true,
                Birth = new DateTime(1990, 1, 1)
            };

            Dictionary<string, object> jwtObject = new Dictionary<string, object> { { "id", 1 } };
            _userController.Request.Properties["jwtObject"] = jwtObject;
            _userRepository.EditUser(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<DateTime>())
                           .Returns((null, true));

            _jwtAuthUtil.ExpRefreshToken(jwtObject).Returns("ExpRefreshToken");
            // Act
            IHttpActionResult actionResult = _userController.EditUser(model);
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