using Autofac.Features.Indexed;
using Board.Ap.Applibs;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using NSubstitute;
using System;

namespace Tests.Board.Ap.Applibs
{
    [TestClass()]
    public class AutoJudgmentHandlerTests
    {
        private AutoJudgmentHandler _autoJudgmentHandler;
        private IManagerRepository _managerRepository;
        private ITxtRepository _txtRepository;
        private Logger _log;
        private IIndex<string, Logger> _loggerIndex;

        [TestInitialize]
        public void Init()
        {
            _managerRepository = Substitute.For<IManagerRepository>();
            _txtRepository = Substitute.For<ITxtRepository>();
            _log = Substitute.For<Logger>();
            _loggerIndex = Substitute.For<IIndex<string, Logger>>();
            _loggerIndex["Managers"].Returns(_log);
            _autoJudgmentHandler = new AutoJudgmentHandler(_managerRepository, _loggerIndex, _txtRepository);

            _autoJudgmentHandler.Dispose();            
        }       

        [TestMethod()]
        public void ProcessDelArtMsgTest()
        {
            // DelArtMsgSQLException
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((new Exception("Database null"), new int[0], new (int, int)[0]));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgSQLArtIdsNull
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, null, new (int, int)[0]));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgSQLArtAndMsgIdsNull
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], null));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgSQLArtIdsAndArtMsgIdsLengthWrong
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], new (int, int)[0]));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtIdsDelFolderException
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[10], new (int, int)[0]));
            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("DelFolder null"), true));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtIdsDelFolderFalse
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[10], new (int, int)[0]));
            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((null, false));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtIdsDelFolderExceptionAndFalse
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[10], new (int, int)[0]));
            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((new Exception("DelFolder null"), false));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtIdsDelFolderSuccessful
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[10], new (int, int)[0]));
            _txtRepository.DelFolder(Arg.Any<string>(), Arg.Any<bool>()).Returns((null, true));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtAndMsgIdsDelTxtException
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], new (int, int)[10]));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("DelTxt null"), true));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtAndMsgIdsDelTxtFalse
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], new (int, int)[10]));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((null, false));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtAndMsgIdsDelTxtExceptionAndFalse
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], new (int, int)[10]));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((new Exception("DelTxt null"), false));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();

            // DelArtMsgArtAndMsgIdsDelTxtSuccessful
            // Arrange
            _managerRepository.DelArtMsgByLockDate(Arg.Any<DateTime>()).Returns((null, new int[0], new (int, int)[10]));
            _txtRepository.DelTxt(Arg.Any<string>(), Arg.Any<string>()).Returns((null, true));
            // Art
            _autoJudgmentHandler.ProcessDelArtMsg();
        }
    }
}