using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Persistent.SQL;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Tests.Board.Persistent.SQL
{
    [TestClass]
    public class ArticleRepositoryTests
    {
        private ArticleRepository _articleRepository;
        private ArticleRepository _articleRepositoryExt;
        private UserRepository _userRepository;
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
                    cmd.CommandText = @"TRUNCATE TABLE t_article";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = @"TRUNCATE TABLE t_likes";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = @"TRUNCATE TABLE t_message";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = @"TRUNCATE TABLE t_report";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.ToString());
            }

            _userRepository = new UserRepository(ConfigHelper.DbConnString);
            _articleRepository = new ArticleRepository(ConfigHelper.DbConnString);
            _articleRepositoryExt = new ArticleRepository("");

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

            // Insert into t_article
            DateTime createDate = DateTime.Now;
            int artId = 0;
            for (int memId = 1; memId <= 5; memId++)
            {
                for (int catId = 1; catId <= 5; catId++)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        artId++;
                        // Act
                        (Exception ex2, int result2) = _articleRepository.AddArticle(memId, (EnumCategory)catId, $"Title {memId}-{catId}-{i}", createDate);

                        // Assert
                        Assert.IsNull(ex2);
                        Assert.IsTrue(result2 == artId);
                    }
                }
            }

            // Insert into t_message
            Random random = new Random();
            List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> messages = new List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)>();
            DateTime dateNow = DateTime.Now;
            DateTime lockDate = new DateTime(1980, 1, 1);
            HashSet<string> guidKeys = new HashSet<string>();

            for (int i = 1; i <= 1550; i++)
            {
                int memId = random.Next(1, 6);
                string guidKey;

                do
                {
                    guidKey = $"{1}-{memId}-{Guid.NewGuid().ToString("N")}";
                } while (!guidKeys.Add(guidKey)); // 保證GUID唯一

                messages.Add((guidKey, memId, 1, dateNow, lockDate));
            }

            // Act
            (Exception ex3, (string guidKey, int msgId)[] result3) = _articleRepository.AddMsgs(messages);

            // Assert
            Assert.IsNull(ex3);
            Assert.IsNotNull(result3);
            // 長度預期要一致
            Assert.AreEqual(messages.Count, result3.Length);
            // 檢查 result1的guidKey是否與messages的guidKey完全匹配
            foreach ((string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate) request in messages)
            {
                Assert.IsTrue(result3.Any(r => r.guidKey == request.guidKey));
            }
        }

        [TestMethod]
        public void AddArticleTests()
        {
            // AddArticleSuccessful
            int memId = 1;
            EnumCategory catId = EnumCategory.愛情;
            string title = "TestTitle";
            DateTime createDate = DateTime.Now;

            // Act
            (Exception ex1, int result1) = _articleRepository.AddArticle(memId, catId, title, createDate);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1 != 0);
            Assert.AreEqual(126, result1);

            // AddArticleWrongMemId
            int wrongMemId = -1;
            // Act
            (Exception ex2, int result2) = _articleRepository.AddArticle(wrongMemId, catId, title, createDate);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("AddArticle: No result returned", ex2.Message);
            Assert.IsTrue(result2 == 0);


            // AddArticleException
            (Exception ex3, int result3) = _articleRepositoryExt.AddArticle(memId, catId, title, createDate);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsTrue(result3 == 0);
        }

        [TestMethod]
        public void GetArticleAndGetMsgsTests()
        {
            // GetArticleAndGetMsgsSuccessful(都有資料)
            int id = 1;
            DateTime dateNow = DateTime.Now;
            int offset = 0;
            int fetch = 500;

            // Act
            (Exception ex1, ArticleDataDTO result1) = _articleRepository.GetArticleAndGetMsgs(id, dateNow, offset, fetch);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            Assert.AreEqual("Nickname1", result1.MemNickname);
            Assert.AreEqual(EnumCategory.美食, result1.CatId);
            Assert.AreEqual("Title 1-1-0", result1.Title);
            Assert.IsNotNull(result1.CreateDate);
            Assert.IsNotNull(result1.Messages);
            Assert.AreEqual(500, result1.Messages.Count);

            // GetArticleAndGetMsgsSuccessful(無留言資料)
            int noMsgId = 2;

            // Act
            (Exception ex2, ArticleDataDTO result2) = _articleRepository.GetArticleAndGetMsgs(noMsgId, dateNow, offset, fetch);

            // Assert
            Assert.IsNull(ex2);
            Assert.IsNotNull(result2);
            Assert.AreEqual("Nickname1", result2.MemNickname);
            Assert.AreEqual(EnumCategory.美食, result2.CatId);
            Assert.AreEqual("Title 1-1-1", result2.Title);
            Assert.IsNotNull(result2.CreateDate);
            Assert.IsNotNull(result2.Messages);
            Assert.AreEqual(0, result2.Messages.Count);

            // AddArticleException
            (Exception ex3, ArticleDataDTO result3) = _articleRepositoryExt.GetArticleAndGetMsgs(id, dateNow, offset, fetch);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsNull(result3);


            // AddArticleWrongID
            int wrongId = -1;
            // Act
            (Exception ex4, ArticleDataDTO result4) = _articleRepository.GetArticleAndGetMsgs(wrongId, dateNow, offset, fetch);

            // Assert
            Assert.IsNull(ex4);
            Assert.IsNull(result4);
        }

        [TestMethod]
        public void EditArticleTests()
        {
            // EditArticleSuccessful
            int artId = 1;
            int memId = 1;
            EnumCategory catId = EnumCategory.愛情;
            string title = "TestNewTitle";

            // Act
            (Exception ex1, bool result1) = _articleRepository.EditArticle(artId, memId, catId, title);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // 查看資料庫的更改是否符合預期
            DateTime dateNow = DateTime.Now;
            int offset = 0;
            int fetch = 500;

            // Act
            (Exception ex, ArticleDataDTO result) = _articleRepository.GetArticleAndGetMsgs(artId, dateNow, offset, fetch);

            // Assert
            Assert.IsNull(ex);
            Assert.IsNotNull(result);
            Assert.AreEqual(EnumCategory.愛情, result.CatId);
            Assert.AreEqual("TestNewTitle", result.Title);


            // AddArticleWrongMemIdOrArtId
            int wrongMemId = -1;
            int wrongArtId = -1;
            // Act
            (Exception ex2, bool result2) = _articleRepository.EditArticle(wrongArtId, wrongMemId, catId, title);

            // Assert
            Assert.IsNull(ex2);
            Assert.IsFalse(result2);

            // AddArticleException
            (Exception ex3, bool result3) = _articleRepositoryExt.EditArticle(artId, memId, catId, title);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsFalse(result3);
        }

        [TestMethod]
        public void DelArticleTests()
        {
            // DelArticleSuccessful
            int artId = 1;
            int memId = 1;

            // Act
            (Exception ex1, bool result1) = _articleRepository.DelArticle(artId, memId);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // DelArticleWrongMemIdOrArtId
            int wrongMemId = -1;
            int wrongArtId = -1;
            // Act
            (Exception ex2, bool result2) = _articleRepository.DelArticle(wrongArtId, wrongMemId);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("DelArticle: 沒權限.", ex2.Message);
            Assert.IsFalse(result2);

            // DelArticleException
            (Exception ex3, bool result3) = _articleRepositoryExt.DelArticle(artId, memId);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsFalse(result3);
        }

        [TestMethod]
        public void ViewArticleTests()
        {
            // ViewArticleSuccessful(搜尋全都有值)
            int memId = 1;
            EnumCategory catId = EnumCategory.愛情;
            string titleKeyword = "Title 1";
            int pageIndex = 1;
            int pageSize = 30;
            DateTime dateNow = DateTime.Now;

            // Act
            (Exception ex1, List<Article> result1) = _articleRepository.ViewArticle(memId, catId, titleKeyword, pageIndex, pageSize, dateNow);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            Assert.IsTrue(result1.Count == 5);

            // 確認是否查詢出來的都符合預期
            foreach (Article article in result1)
            {
                Assert.AreEqual("Nickname1", article.MemNickname);
                Assert.AreEqual(EnumCategory.愛情, article.CatId);
                StringAssert.Contains(article.Title, "Title 1"); // 檢查Title是否包含"Title 1-1"字串
            }

            // ViewArticleSuccessful(搜尋全都為預設值)
            int memId2 = 0;
            EnumCategory catId2 = EnumCategory.全選;
            string titleKeyword2 = "TitleKeyword";

            // Act
            (Exception ex2, List<Article> result2) = _articleRepository.ViewArticle(memId2, catId2, titleKeyword2, pageIndex, pageSize, dateNow);

            // Assert
            Assert.IsNull(ex2);
            Assert.IsNotNull(result2);
            Assert.AreEqual(pageSize, result2.Count);

            // AddArticleException
            (Exception ex3, List<Article> result3) = _articleRepositoryExt.ViewArticle(memId, catId, titleKeyword, pageIndex, pageSize, dateNow);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsNull(result3);

            // ViewArticlet無資料
            int memId3 = -1;

            // Act
            (Exception ex4, List<Article> result4) = _articleRepository.ViewArticle(memId3, catId2, titleKeyword2, pageIndex, pageSize, dateNow);

            // Assert
            Assert.IsNull(ex4);
            Assert.IsNotNull(result4);
            Assert.AreEqual(0, result4.Count);
        }

        [TestMethod]
        public void AddLikesTests()
        {
            // AddLikesSuccessful
            List<(int memId, int artId)> likeRequests = RandomLikes(10);

            // Act
            (Exception ex1, bool result1) = _articleRepository.AddLikes(likeRequests);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // AddLikes重複新增剛剛的likeRequests 全部都會是已經按讚
            (Exception ex2, bool result2) = _articleRepository.AddLikes(likeRequests);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("AddLikes: 文章已按讚 or 文章ID不存在.", ex2.Message);
            Assert.IsFalse(result2);

            // AddLikes新增都為無效文章ID
            List<(int memId, int artId)> wrongArtId = new List<(int memId, int artId)>
            {(1, -1), (2, 126), (3, -1), (4, 130), (5, -1)};

            // Art
            (Exception ex3, bool result3) = _articleRepository.AddLikes(wrongArtId);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("AddLikes: 文章已按讚 or 文章ID不存在.", ex3.Message);
            Assert.IsFalse(result3);

            // AddLikesException
            (Exception ex4, bool result4) = _articleRepositoryExt.AddLikes(likeRequests);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void DelLikesTests()
        {
            // 新增5個正確的資料，供後續測試刪除使用
            List<(int memId, int artId)> likeRequests = new List<(int memId, int artId)>
            {(1, 1), (2, 6), (3, 8), (4, 15), (4, 1)};

            // Act
            (Exception ex1, bool result1) = _articleRepository.AddLikes(likeRequests);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // DelLikesSuccessful
            int memId = 1;
            int artId = 1;

            // Art
            (Exception ex2, bool result2) = _articleRepository.DelLike(memId, artId);

            // Assert
            Assert.IsNull(ex2);
            Assert.IsTrue(result2);

            // DelLikes無效的memId及artId
            int wrongMemId = 1;
            int wrongArtId = 3;

            // Art
            (Exception ex3, bool result3) = _articleRepository.DelLike(wrongMemId, wrongArtId);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("DelLike: No likes were removed.", ex3.Message);
            Assert.IsFalse(result3);

            // DelLikesException
            (Exception ex4, bool result4) = _articleRepositoryExt.DelLike(memId, artId);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void AddMsgsTests()
        {
            // AddMsgsSuccessful
            List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> msgRequests = RandomMessages(500);

            // Act
            (Exception ex1, (string guidKey, int msgId)[] result1) = _articleRepository.AddMsgs(msgRequests);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            // 長度預期要一致
            Assert.AreEqual(msgRequests.Count, result1.Length);
            // 檢查 result1的guidKey是否與msgRequests的guidKey完全匹配
            foreach ((string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate) request in msgRequests)
            {
                Assert.IsTrue(result1.Any(r => r.guidKey == request.guidKey));
            }

            // AddMsgs無效文章ID及會員ID
            // 將memId及artId轉換為無效值，index == 0 第一筆 memId = -1 ，index == 1 第二筆 artId = -1
            msgRequests = msgRequests.Select((message, index) => (
                message.guidKey,
                memId: message.memId >= 1 && message.memId <= 5 ? (index == 0 ? -1 : 6) : message.memId,
                artId: message.artId >= 1 && message.artId <= 125 ? (index == 1 ? -1 : 126) : message.artId,
                message.createDate,
                message.lockDate
            )).ToList();

            // Art
            (Exception ex2, (string guidKey, int msgId)[] result2) = _articleRepository.AddMsgs(msgRequests);

            // Assert
            Assert.IsNull(ex2);
            Assert.IsNotNull(result2);
            Assert.IsTrue(result2.Length == 0);

            // AddMsgsException
            (Exception ex3, (string guidKey, int msgId)[] result3) = _articleRepositoryExt.AddMsgs(msgRequests);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.IsNull(result3);
        }

        [TestMethod]
        public void EditMsgTests()
        {
            // 新增資料為修改做準備
            List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> msgRequests = RandomMessages(20);
            // 將資料改為可預期的方便測試
            msgRequests = msgRequests.Select(message => (
                message.guidKey,
                memId: message.memId != 1 ? 1 : message.memId,
                artId: message.artId != 1 ? 1 : message.artId,
                message.createDate,
                message.lockDate
            )).ToList();

            // Act
            (Exception ex1, (string guidKey, int msgId)[] result1) = _articleRepository.AddMsgs(msgRequests);

            // EditMsgsSuccessful
            // 由於init已經新增1550筆資料，所以這邊新增20筆ID為1551-1570
            // 創建20筆資料，id 從 1551 到 1570，memId 和 artId 都設為1
            List<(int id, int memId, int artId)> editMsgs = Enumerable.Range(1551, 20)
                .Select(id => (id, memId: 1, artId: 1))
                .ToList();

            foreach ((int id, int memId, int artId) in editMsgs)
            {
                // Art
                (Exception ex2, bool result2) = _articleRepository.EditMsg(id, memId, artId);

                // Assert
                Assert.IsNull(ex2);
                Assert.IsTrue(result2);
            }

            // EditMsgWrongIdOrMemIdOrArtId
            Random random = new Random();
            // 修改 memId 和 artId
            editMsgs = editMsgs.Select((o, index) => (
                id: index == 0 ? -1 : random.Next(1, 2000),
                memId: index == 1 ? -1 : random.Next(2, 11),
                artId: index == 2 ? -1 : random.Next(2, 151)
            )).ToList();

            foreach ((int id, int memId, int artId) in editMsgs)
            {
                // Art
                (Exception ex2, bool result2) = _articleRepository.EditMsg(id, memId, artId);

                // Assert
                Assert.IsNotNull(ex2);
                Assert.AreEqual("EditMsg: 權限不足OR無此留言", ex2.Message);
                Assert.IsFalse(result2);
            }

            // EditMsgException
            (Exception ex4, bool result4) = _articleRepositoryExt.EditMsg(1, 1, 1);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void DelMsgTests()
        {
            // 新增資料為刪除做準備
            List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> msgRequests = RandomMessages(20);
            // 將資料改為可預期的方便測試
            msgRequests = msgRequests.Select(message => (
                message.guidKey,
                memId: message.memId != 1 ? 1 : message.memId,
                artId: message.artId != 1 ? 1 : message.artId,
                message.createDate,
                message.lockDate
            )).ToList();

            // Act
            (Exception ex1, (string guidKey, int msgId)[] result1) = _articleRepository.AddMsgs(msgRequests);

            // DelMsgsSuccessful
            // 由於init已經新增1550筆資料，所以這邊新增20筆ID為1551-1570
            // 創建20筆資料，id 從 1551 到 1570，memId 和 artId 都設為1
            List<(int id, int memId, int artId)> delMsgs = Enumerable.Range(1551, 20)
                .Select(id => (id, memId: 1, artId: 1))
                .ToList();

            foreach ((int id, int memId, int artId) in delMsgs)
            {
                // Art
                (Exception ex2, bool result2) = _articleRepository.DelMsg(id, memId, artId);

                // Assert
                Assert.IsNull(ex2);
                Assert.IsTrue(result2);
            }

            // DelMsgWrongIdOrMemIdOrArtId
            Random random = new Random();
            // 修改 memId 和 artId
            delMsgs = delMsgs.Select((o, index) => (
                id: index == 0 ? -1 : random.Next(1, 2000),
                memId: index == 1 ? -1 : random.Next(2, 11),
                artId: index == 2 ? -1 : random.Next(2, 151)
            )).ToList();

            foreach ((int id, int memId, int artId) in delMsgs)
            {
                // Art
                (Exception ex2, bool result2) = _articleRepository.DelMsg(id, memId, artId);

                // Assert
                Assert.IsNotNull(ex2);
                Assert.AreEqual("DelMsg: 權限不足OR無此留言. ", ex2.Message);
                Assert.IsFalse(result2);
            }

            // DelMsgException
            (Exception ex4, bool result4) = _articleRepositoryExt.DelMsg(1, 1, 1);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void AddReportTests()
        {
            // AddReportsSuccessful
            List<(int memId, int artMsgId, bool decide, string subject)> reports = RandomReports(20);

            foreach ((int memId, int artMsgId, bool decide, string subject) report in reports)
            {
                // Act
                (Exception ex1, int result1) = _articleRepository.AddReport(report.memId, report.artMsgId, report.decide, report.subject);

                // Assert
                Assert.IsNull(ex1);
                Assert.IsNotNull(result1);
                Assert.IsTrue(result1 != 0);
            }

            // AddReports無效文章ID
            // 將decide都轉為false，artMsgId都轉為無效文章ID
            reports = reports.Select((report, index) => (
                report.memId,
                artMsgId: report.artMsgId >= 1 && report.artMsgId <= 125 ? (index == 0 ? -1 : 126) : report.artMsgId,
                decide: false,
                report.subject
            )).ToList();

            foreach ((int memId, int artMsgId, bool decide, string subject) report in reports)
            {
                // Art
                (Exception ex2, int result2) = _articleRepository.AddReport(report.memId, report.artMsgId, report.decide, report.subject);

                // Assert
                Assert.IsNotNull(ex2);
                Assert.AreEqual("AddReport: Article does not exist.", ex2.Message);
                Assert.IsTrue(result2 == 0);
            }

            // AddReports無效留言ID
            // 將decide都轉為true，artMsgId都轉為無效留言ID
            reports = reports.Select((report, index) => (
                 report.memId,
                 artMsgId: report.artMsgId >= 1 && report.artMsgId <= 1550 ? (index == 0 ? -1 : 1555) : report.artMsgId,
                 decide: true,
                 report.subject
             )).ToList();

            foreach ((int memId, int artMsgId, bool decide, string subject) report in reports)
            {
                // Art
                (Exception ex3, int result3) = _articleRepository.AddReport(report.memId, report.artMsgId, report.decide, report.subject);

                // Assert
                Assert.IsNotNull(ex3);
                Assert.AreEqual("AddReport: Message does not exist.", ex3.Message);
                Assert.IsTrue(result3 == 0);
            }

            // AddReportsException
            (Exception ex4, int result4) = _articleRepositoryExt.AddReport(1, 1, true, "Exception");

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsTrue(result4 == 0);
        }

        // 亂數產生新增Reports
        private List<(int memId, int artMsgId, bool decide, string subject)> RandomReports(int count)
        {
            Random random = new Random();
            List<(int memId, int artMsgId, bool decide, string subject)> reports = new List<(int memId, int artMsgId, bool decide, string subject)>();

            for (int i = 1; i <= count; i++)
            {
                int memId = random.Next(1, 6);
                bool decide = random.Next(2) == 0; // 隨機生成 true 或 false
                int artMsgId;
                string subject = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

                if (!decide)
                {
                    artMsgId = random.Next(1, 126);
                }
                else
                {
                    artMsgId = random.Next(126, 1551);
                }

                (int memId, int artMsgId, bool decide, string subject) report = (memId, artMsgId, decide, subject);
                reports.Add(report);
            }

            return reports;
        }

        // 亂數產生新增Messages
        private List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> RandomMessages(int count)
        {
            Random random = new Random();
            List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> messages = new List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)>();
            DateTime dateNow = DateTime.Now;
            DateTime lockDate = new DateTime(1980, 1, 1);
            HashSet<string> guidKeys = new HashSet<string>();

            for (int i = 1; i <= count; i++)
            {
                int memId = random.Next(1, 6);
                int artId = random.Next(1, 126);
                string guidKey;

                do
                {
                    guidKey = $"{artId}-{memId}-{Guid.NewGuid().ToString("N")}";
                } while (!guidKeys.Add(guidKey)); // 保證GUID唯一

                messages.Add((guidKey, memId, artId, dateNow, lockDate));
            }

            return messages;
        }


        // 亂數產生新增Like
        private List<(int memId, int artId)> RandomLikes(int count)
        {
            Random random = new Random();
            // HashSet值不重複
            HashSet<(int memId, int artId)> Likes = new HashSet<(int memId, int artId)>();

            for (int memId = 1; memId <= 5; memId++)
            {
                for (int i = 1; i <= count; i++)
                {
                    int artId;
                    (int, int) like;

                    do
                    {
                        artId = random.Next(1, 126);
                        like = (memId, artId);
                    }
                    while (!Likes.Add(like));
                }
            }

            return Likes.ToList();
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
