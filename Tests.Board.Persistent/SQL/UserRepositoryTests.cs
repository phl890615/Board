using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Persistent.SQL;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace Tests.Board.Persistent.SQL
{
    [TestClass]
    public class UserRepositoryTests
    {
        private UserRepository _userRepository;
        private UserRepository _userRepositoryExt;
        private UserAndQA[] _userAndQAs;

        [TestInitialize]
        public void Init()
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = new SqlConnection(ConfigHelper.DbConnString);
                    cmd.Connection.Open();
                    cmd.CommandText = @"TRUNCATE TABLE t_members";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = @"TRUNCATE TABLE t_question";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.ToString());
            }

            _userRepository = new UserRepository(ConfigHelper.DbConnString);
            _userRepositoryExt = new UserRepository("");

            // Insert into t_members And t_question
            _userAndQAs = user();
            int id = 1;
            foreach (UserAndQA userAndQA in _userAndQAs)
            {
                // Act
                (Exception ex1, bool result1) = _userRepository.AddUserAndAddQA(userAndQA.User.Email, Hash(userAndQA.User.Password), userAndQA.User.Nickname, userAndQA.User.Phone, userAndQA.User.Gender, userAndQA.User.Birth, userAndQA.QA.PwdQ1.Value, Hash(userAndQA.QA.PwdA1), userAndQA.QA.PwdQ2.Value, Hash(userAndQA.QA.PwdA2), userAndQA.QA.PwdQ3.Value, Hash(userAndQA.QA.PwdA3));
                // Assert Return true
                Assert.IsNull(ex1);
                Assert.IsTrue(result1);

                // Act 
                (Exception ex2, UserRespReqDTO result2) = _userRepository.GetUser(id);

                // Assert 
                Assert.IsNull(ex2);
                Assert.IsNotNull(result2);
                Assert.AreEqual(userAndQA.User.Email, result2.Email);
                Assert.AreEqual(userAndQA.User.Nickname, result2.Nickname);
                Assert.AreEqual(userAndQA.User.Phone, result2.Phone);
                Assert.AreEqual(userAndQA.User.Gender, result2.Gender);
                Assert.AreEqual(userAndQA.User.Birth, result2.Birth);

                id++;
            }
        }

        [TestMethod]
        public void AddUserAndAddQATest()
        {
            // Arrange
            string email = "test1@example.com";
            string password = "password123";
            string nickname = "TestUser";
            string phone = "0912345678";
            bool gender = true;
            DateTime birth = new DateTime(2000, 1, 1);
            EnumUserPwdQ pwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點;
            string pwdA1 = "Answer1";
            EnumUserPwdQ pwdQ2 = EnumUserPwdQ.最喜歡的球隊;
            string pwdA2 = "Answer2";
            EnumUserPwdQ pwdQ3 = EnumUserPwdQ.最喜歡的電影;
            string pwdA3 = "Answer3";

            // Act - 第一次成功新增
            (Exception ex1, bool result1) = _userRepository.AddUserAndAddQA(email, Hash(password), nickname, phone, gender, birth, pwdQ1, Hash(pwdA1), pwdQ2, Hash(pwdA2), pwdQ3, Hash(pwdA3));
            // Assert Return true
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // Act - 重複新增剛剛的資料會造成Email重複
            (Exception ex2, bool result2) = _userRepository.AddUserAndAddQA(email, Hash(password), nickname, phone, gender, birth, pwdQ1, Hash(pwdA1), pwdQ2, Hash(pwdA2), pwdQ3, Hash(pwdA3));

            // Assert Return false
            Assert.IsNull(ex2);
            Assert.IsFalse(result2);

            // Act - 故意拋出Exception
            (Exception ex3, bool result3) = _userRepositoryExt.AddUserAndAddQA(email, Hash(password), nickname, phone, gender, birth, pwdQ1, Hash(pwdA1), pwdQ2, Hash(pwdA2), pwdQ3, Hash(pwdA3));

            // Assert Exception NotNull, Return false
            Assert.IsNotNull(ex3);
            Assert.IsFalse(result3);
        }

        [TestMethod]
        public void LoginInfoTests()
        {
            //LoginSuccessful
            string email1 = "user1@example.com";
            string password1 = "password1";

            // Act
            (Exception ex1, LoginJwtDTO result1) = _userRepository.LoginInfo(email1, Hash(password1));

            // Assert 
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            Assert.AreEqual(1, result1.Id);
            Assert.AreEqual(email1, result1.Email);
            Assert.AreEqual("Nickname1", result1.Nickname);
            Assert.AreEqual(new DateTime(1980, 1, 1), result1.UnbanDate);

            //LoginException
            (Exception ex2, LoginJwtDTO result2) = _userRepositoryExt.LoginInfo(email1, Hash(password1));

            // Assert
            Assert.IsNotNull(ex2);
            Assert.IsNull(result2);

            //LoginWrongPassword
            string email3 = "user1@example.com";
            string wrongPassword = "wrongpassword"; // 錯誤密碼

            // Act
            (Exception ex3, LoginJwtDTO result3) = _userRepository.LoginInfo(email3, Hash(wrongPassword));

            // Assert
            Assert.IsNull(ex3);
            Assert.IsNull(result3);

            //LoginWrongEmail
            string wrongEmail = "wrong@example.com"; // 錯誤的email
            string password4 = "password1";

            // Act
            (Exception ex4, LoginJwtDTO result4) = _userRepository.LoginInfo(wrongEmail, Hash(password4));

            // Assert
            Assert.IsNull(ex4);
            Assert.IsNull(result4);
        }

        [TestMethod]
        public void ForgetPwdTests()
        {
            // ForgetPwdSuccessful
            string email1 = "user1@example.com";
            string newPwd = "newPwd";

            QuestionQA[] questions = new[]
            {
            new QuestionQA { Question = EnumUserPwdQ.最喜歡的旅遊地點, Answer = "Answer1" },
            new QuestionQA { Question = EnumUserPwdQ.最喜歡的球隊, Answer = "Answer2" },
            new QuestionQA { Question = EnumUserPwdQ.最喜歡的電影, Answer = "Answer3" }
             };

            foreach (QuestionQA question in questions)
            {
                // Act
                (Exception ex1, bool result1) = _userRepository.ForgetPwd(email1, question.Question, Hash(question.Answer), Hash(newPwd));

                // Assert
                Assert.IsNull(ex1);
                Assert.IsTrue(result1);

                //用登入來確認密碼修改符合預期
                (Exception ex, LoginJwtDTO result) = _userRepository.LoginInfo(email1, Hash(newPwd));

                // Assert 
                Assert.IsNull(ex);
                Assert.IsNotNull(result);
                Assert.AreEqual(1, result.Id);
                Assert.AreEqual(email1, result.Email);
                Assert.AreEqual("Nickname1", result.Nickname);
                Assert.AreEqual(new DateTime(1980, 1, 1), result.UnbanDate);
            }

            //初始化
            Init();

            //ForgetPwdException
            (Exception ex2, bool result2) = _userRepositoryExt.ForgetPwd(email1, EnumUserPwdQ.最喜歡的旅遊地點, Hash("Answer1"), Hash(newPwd));

            // Assert
            Assert.IsNotNull(ex2);
            Assert.IsFalse(result2);

            //ForgetPwdWrongEmail
            string wrongEmail = "wrong@example.com";
            // Act
            (Exception ex3, bool result3) = _userRepository.ForgetPwd(wrongEmail, EnumUserPwdQ.最喜歡的旅遊地點, Hash("Answer1"), Hash(newPwd));

            // Assert
            Assert.IsNull(ex3);
            Assert.IsFalse(result3);

            // ForgetPwdWrongAnswer
            string wrongAnswer = "wrongAnswer";

            foreach (QuestionQA question in questions)
            {
                // Act
                (Exception ex4, bool result4) = _userRepository.ForgetPwd(email1, question.Question, Hash(wrongAnswer), Hash(newPwd));

                // Assert
                Assert.IsNull(ex4);
                Assert.IsFalse(result4);
            }
        }

        [TestMethod]
        public void EditPwdTests()
        {
            // EditPwdWorngSuccessful
            int id = 1;
            string oldPwd = "password1";
            string newPwd = "newPwd";

            // Act
            (Exception ex1, bool result1) = _userRepository.EditPwd(id, Hash(oldPwd), Hash(newPwd));

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            //用登入來確認密碼修改符合預期
            string email1 = "user1@example.com";

            // Act
            (Exception ex, LoginJwtDTO result) = _userRepository.LoginInfo(email1, Hash(newPwd));

            // Assert 
            Assert.IsNull(ex);
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual(email1, result.Email);
            Assert.AreEqual("Nickname1", result.Nickname);
            Assert.AreEqual(new DateTime(1980, 1, 1), result.UnbanDate);

            //初始化
            Init();

            //EditPwdException
            (Exception ex2, bool result2) = _userRepositoryExt.EditPwd(id, Hash(oldPwd), Hash(newPwd));

            // Assert
            Assert.IsNotNull(ex2);
            Assert.IsFalse(result2);

            //EditPwdWrongID
            int wrongId = -1;
            // Act
            (Exception ex3, bool result3) = _userRepository.EditPwd(wrongId, Hash(oldPwd), Hash(newPwd));

            // Assert
            Assert.IsNull(ex3);
            Assert.IsFalse(result3);

            //EditPwd_WrongOldPwd
            string wrongOldPwd = "wrongOldPwd";
            // Act
            (Exception ex4, bool result4) = _userRepository.EditPwd(id, Hash(wrongOldPwd), Hash(newPwd));

            // Assert
            Assert.IsNull(ex4);
            Assert.IsFalse(result4);

            //EditPwd_OldPwd=NewPwd
            string wrongNewPwd = "password1";
            // Act
            (Exception ex5, bool result5) = _userRepository.EditPwd(id, Hash(oldPwd), Hash(wrongNewPwd));

            // Assert
            Assert.IsNull(ex5);
            Assert.IsFalse(result5);
        }


        [TestMethod]
        public void GetUserTests()
        {
            //GetUserSuccessful;
            int id = 1;

            // Act
            (Exception ex1, UserRespReqDTO result1) = _userRepository.GetUser(id);

            // Assert 
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            Assert.AreEqual("user1@example.com", result1.Email);
            Assert.AreEqual("Nickname1", result1.Nickname);
            Assert.AreEqual("0911111111", result1.Phone);
            Assert.AreEqual(true, result1.Gender);
            Assert.AreEqual(new DateTime(2000, 1, 1), result1.Birth);

            //GetUserException
            (Exception ex2, UserRespReqDTO result2) = _userRepositoryExt.GetUser(id);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.IsNull(result2);

            //GetUserWrongID
            int wrongId = -1;

            // Act
            (Exception ex3, UserRespReqDTO result3) = _userRepository.GetUser(wrongId);

            // Assert
            Assert.IsNull(ex3);
            Assert.IsNull(result3);           
        }

        [TestMethod]
        public void EditUserTests()
        {
            //EditUserSuccessful;
            int id = 1;
            string nickname = "TestNewUser";
            string phone = "0987654321";
            bool gender = false;
            DateTime birth = new DateTime(2024, 1, 1);
            // Act
            (Exception ex1, bool result1) = _userRepository.EditUser(id, nickname, phone, gender, birth);

            // Assert 
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // 確認資料庫資料修改符合預期
            (Exception ex, UserRespReqDTO result) = _userRepository.GetUser(id);

            // Assert 
            Assert.IsNull(ex);
            Assert.IsNotNull(result1);
            Assert.AreEqual("user1@example.com", result.Email);
            Assert.AreEqual("TestNewUser", result.Nickname);
            Assert.AreEqual("0987654321", result.Phone);
            Assert.AreEqual(false, result.Gender);
            Assert.AreEqual(new DateTime(2024, 1, 1), result.Birth);

            //初始化
            Init();

            //EditUserException
            (Exception ex2, bool result2) = _userRepositoryExt.EditUser(id, nickname, phone, gender, birth);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.IsFalse(result2);

            //EditUserWrongID
            int wrongId = -1;

            // Act
            (Exception ex3, bool result3) = _userRepository.EditUser(wrongId, nickname, phone, gender, birth);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("EditUser: 會員不存在.", ex3.Message);
            Assert.IsFalse(result3);
        }

        // 問題
        public class QuestionQA
        {
            public EnumUserPwdQ Question { get; set; }
            public string Answer { get; set; }
        }

        // 建立五個使用者
        private UserAndQA[] user()
        {
            UserAndQA[] userAndQAs = new[]
            {
                // 正常使用者
                new UserAndQA
                {
                    User = new Members
                    {
                        Id = 1,
                        Email = "user1@example.com",
                        Password = "password1",
                        Nickname = "Nickname1",
                        Phone = "0911111111",
                        Gender = true,
                        Birth = new DateTime(2000, 1, 1),
                        ReportNum = 0,
                        BanNum = 0,
                        UnbanDate = new DateTime(1980, 1, 1)
                    },
                    QA = new Question
                    {
                        PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                        PwdA1 = "Answer1",
                        PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                        PwdA2 = "Answer2",
                        PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                        PwdA3 = "Answer3"
                    }
                },
                new UserAndQA // 正常使用者
                {
                    User = new Members
                    {
                        Id = 2,
                        Email = "user2@example.com",
                        Password = "password2",
                        Nickname = "Nickname2",
                        Phone = "0922222222",
                        Gender = false,
                        Birth = new DateTime(1990, 2, 2),
                        ReportNum = 0,
                        BanNum = 0,
                        UnbanDate = new DateTime(1980, 1, 1)
                    },
                    QA = new Question
                    {
                        PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                        PwdA1 = "Answer1",
                        PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                        PwdA2 = "Answer2",
                        PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                        PwdA3 = "Answer3"
                    }
                },
                new UserAndQA // 正常使用者
                {
                    User = new Members
                    {
                        Id = 3,
                        Email = "user3@example.com",
                        Password = "password3",
                        Nickname = "Nickname3",
                        Phone = "0933333333",
                        Gender = true,
                        Birth = new DateTime(2013, 3, 3),
                        ReportNum = 0,
                        BanNum = 0,
                        UnbanDate = new DateTime(1980, 1, 1)
                    },
                    QA = new Question
                    {
                        PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                        PwdA1 = "Answer1",
                        PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                        PwdA2 = "Answer2",
                        PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                        PwdA3 = "Answer3"
                    }
                },
                new UserAndQA // 被鎖定使用者
                {
                    User = new Members
                    {
                        Id = 4,
                        Email = "user4@example.com",
                        Password = "password4",
                        Nickname = "Nickname4",
                        Phone = "0944444444",
                        Gender = false,
                        Birth = new DateTime(1999, 2, 2),
                        ReportNum = 1,
                        BanNum = 1,
                        UnbanDate = DateTime.Now.AddMonths(1)
                    },
                    QA = new Question
                    {
                        PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                        PwdA1 = "Answer1",
                        PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                        PwdA2 = "Answer2",
                        PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                        PwdA3 = "Answer3"
                    }
                },
                new UserAndQA //被鎖定使用者
                {
                    User = new Members
                    {
                        Id = 5,
                        Email = "user5@example.com",
                        Password = "password5",
                        Nickname = "Nickname5",
                        Phone = "0955555555",
                        Gender = true,
                        Birth = new DateTime(2014, 3, 3),
                        ReportNum = 0,
                        BanNum = 2,
                        UnbanDate = DateTime.Now.AddMonths(3)
                    },
                    QA = new Question
                    {
                        PwdQ1 = EnumUserPwdQ.最喜歡的旅遊地點,
                        PwdA1 = "Answer1",
                        PwdQ2 = EnumUserPwdQ.最喜歡的球隊,
                        PwdA2 = "Answer2",
                        PwdQ3 = EnumUserPwdQ.最喜歡的電影,
                        PwdA3 = "Answer3"
                    }
                }
            };
            return userAndQAs;
        }

        // 加密的方法
        private string Hash(string hashValue)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(hashValue));

                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
