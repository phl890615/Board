using Autofac.Features.Indexed;
using Board.Ap.Applibs;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Board.Ap.Applibs
{
    [TestClass()]
    public class BulkRequestHandlerTests
    {
        private BulkRequestHandler _bulkRequestHandler;
        private IArticleRepository _articleRepository;
        private ITxtRepository _txtRepository;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;
        private List<(int memId, int artId)> _likes;
        private List<(string guidString, string content, int memId, int artId, DateTime createDate, DateTime lockDate)> _messages;
        private (string key, int msgId)[] _keyMsgIds;

        [TestInitialize]
        public void Init()
        {
            _articleRepository = Substitute.For<IArticleRepository>();
            _txtRepository = Substitute.For<ITxtRepository>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Members"].Returns(_log);
            _bulkRequestHandler = new BulkRequestHandler(_articleRepository, _loggerIndex, _txtRepository);

            _bulkRequestHandler.Dispose();

            _likes = RandomLikes(100);
            foreach ((int memId, int artId) in _likes)
            {
                _bulkRequestHandler.AddLikesCache(artId, memId);
                Assert.IsTrue(_bulkRequestHandler.CheckLikesCache(artId, memId));
            }

            _messages = RandomMessages(100);
            foreach ((string guidString, string content, int memId, int artId, DateTime createDate, DateTime lockDate) in _messages)
            {
                _bulkRequestHandler.AddMsgsCache(memId, artId, createDate, content, lockDate, guidString);
                Assert.IsTrue(_bulkRequestHandler.CheckMsgsCache(artId, memId, guidString));
            }

            _keyMsgIds = _messages.Select((message, index) => (
                         key: $"{message.artId}-{message.memId}-{message.guidString}",
                         msgId: index + 1
                         )).ToArray();
        }


        [TestMethod()]
        public void DelLikesCacheTests()
        {
            // Arrange
            foreach ((int memId, int artId) in _likes)
            {
                // Art
                _bulkRequestHandler.DelLikesCache(artId, memId);
                // Assert
                Assert.IsFalse(_bulkRequestHandler.CheckLikesCache(artId, memId));
            }
        }

        [TestMethod()]
        public void ProcessLikesCachesTests()
        {
            // !_likesCaches.Any
            foreach ((int memId, int artId) in _likes)
            {
                // Art
                _bulkRequestHandler.DelLikesCache(artId, memId);
                // Assert
                Assert.IsFalse(_bulkRequestHandler.CheckLikesCache(artId, memId));
            }

            // Art
            _bulkRequestHandler.ProcessLikesCaches();

            // ProcessLikesCachesSQLException
            Init();
            _articleRepository.AddLikes(Arg.Any<List<(int, int)>>()).Returns((new Exception("Database null"), true));

            // Art
            _bulkRequestHandler.ProcessLikesCaches();

            // Assert
            

            // ProcessLikesCachesSQLFalse
            Init();
            _articleRepository.AddLikes(Arg.Any<List<(int, int)>>()).Returns((null, false));

            // Art
            _bulkRequestHandler.ProcessLikesCaches();            

            // ProcessLikesCachesSQLExceptionAndFalse
            Init();
            _articleRepository.AddLikes(Arg.Any<List<(int, int)>>()).Returns((new Exception("Database null"), false));

            // Art
            _bulkRequestHandler.ProcessLikesCaches();          

            // ProcessLikesCachesSuccessful
            Init();
            _articleRepository.AddLikes(Arg.Any<List<(int, int)>>()).Returns((null, true));

            // Art
            _bulkRequestHandler.ProcessLikesCaches();
        }


        [TestMethod()]
        public void DelMsgsCacheAndEditMsgsCacheTests()
        {
            // DelMsgsCacheTests
            foreach ((string guidString, string content, int memId, int artId, DateTime createDate, DateTime lockDate) in _messages)
            {
                // Art
                _bulkRequestHandler.DelMsgsCache(artId, memId, guidString);
                // Assert
                Assert.IsFalse(_bulkRequestHandler.CheckMsgsCache(artId, memId, guidString));
            }

            // EditMsgsCacheTests
            int artId1 = 1;
            int memId1 = 1;
            string content1 = "testNewContent";
            string guidString1 = Guid.NewGuid().ToString("N");
            Assert.IsFalse(_bulkRequestHandler.CheckMsgsCache(artId1, memId1, guidString1));
            // Art
            _bulkRequestHandler.AddMsgsCache(memId1, artId1, DateTime.Now, content1, new DateTime(1980, 1, 1), guidString1);
            // Assert
            Assert.IsTrue(_bulkRequestHandler.CheckMsgsCache(artId1, memId1, guidString1));

            // Arrange
            string newContent = "testNewContent";
            // Art
            _bulkRequestHandler.EditMsgsCache(artId1, memId1, newContent, guidString1);
            // Assert
            Assert.IsTrue(_bulkRequestHandler.CheckMsgsCache(artId1, memId1, guidString1));
        }

        [TestMethod()]
        public void ProcessMsgsCachesTests()
        {
            // !_msgsCaches.Any
            foreach ((string guidString, string content, int memId, int artId, DateTime createDate, DateTime lockDate) in _messages)
            {
                _bulkRequestHandler.DelMsgsCache(artId, memId, guidString);
                Assert.IsFalse(_bulkRequestHandler.CheckMsgsCache(artId, memId, guidString));
            }

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();

            // ProcessMsgsCachesSQLException
            Init();
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((new Exception("Database null"), new (string, int)[1]));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();

            // ProcessMsgsCachesSQLNull
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, null));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();            

            // ProcessMsgsCachesSQLExceptionAndNull
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((new Exception("Database null"), null));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();            

            // ProcessMsgsCachesSQLWrongLength
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, new (string, int)[0]));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();

            // ProcessMsgsCachesMsgDefault
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, new (string, int)[1]));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();

            // ProcessMsgsCachesAddTxtException
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, _keyMsgIds));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt null"), true));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();            

            // ProcessMsgsCachesAddTxtFalse
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, _keyMsgIds));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, false));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();            

            // ProcessMsgsCachesAddTxtExceptionAndFalse
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, _keyMsgIds));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("AddTxt null"), false));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();           

            // ProcessMsgsCachesSuccessful
            Init();
            // Arrange
            _articleRepository.AddMsgs(Arg.Any<List<(string Key, int MemId, int ArtId, DateTime CreateDate, DateTime _LockDate)>>()).Returns((null, _keyMsgIds));
            _txtRepository.AddTxt(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((null, true));

            // Art
            _bulkRequestHandler.ProcessMsgsCaches();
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

        // 亂數產生新增Messages
        private List<(string guidString, string content, int memId, int artId, DateTime createDate, DateTime lockDate)> RandomMessages(int count)
        {
            Random random = new Random();
            List<(string guidKey, string content, int memId, int artId, DateTime createDate, DateTime lockDate)> messages = new List<(string guidKey, string content, int memId, int artId, DateTime createDate, DateTime lockDate)>();
            DateTime dateNow = DateTime.Now;
            DateTime lockDate = new DateTime(1980, 1, 1);
            HashSet<string> guidStrings = new HashSet<string>();

            for (int i = 1; i <= count; i++)
            {
                int memId = random.Next(1, 6);
                int artId = random.Next(1, 126);
                string guidString;
                string content = Guid.NewGuid().ToString();

                do
                {
                    guidString = Guid.NewGuid().ToString("N");
                } while (!guidStrings.Add(guidString)); // 保證GUID唯一

                messages.Add((guidString, content, memId, artId, dateNow, lockDate));
            }

            return messages;
        }
    }
}