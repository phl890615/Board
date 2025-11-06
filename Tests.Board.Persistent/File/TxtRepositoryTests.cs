using Board.Persistent.TxtFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;

namespace Tests.Board.Persistent.File
{
    [TestClass]
    public class TxtRepositoryTests
    {
        private TxtRepository _txtRepository;
        private TxtRepository _txtRepositoryExt;

        [TestInitialize]
        public void Init()
        {
            try
            {
                if (Directory.Exists(ConfigHelper.TxtFilePath)) Directory.Delete(ConfigHelper.TxtFilePath, true);
                if (Directory.Exists(ConfigHelper.ReportTxtFilePath)) Directory.Delete(ConfigHelper.ReportTxtFilePath, true);

                // Create the directories and files for TxtFilePath
                for (int i = 1; i <= 100; i++)
                {
                    string dirPath = Path.Combine(ConfigHelper.TxtFilePath, i.ToString());
                    Directory.CreateDirectory(dirPath);

                    string filePath = Path.Combine(dirPath, $"{i}.txt");

                    using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                    {
                        writer.Write($"test{i}");
                    }

                    string onePath = Path.Combine(ConfigHelper.TxtFilePath, "1");
                    string msgPath = Path.Combine(onePath, $"1-{i}.txt");

                    using (StreamWriter writer = new StreamWriter(msgPath, false, Encoding.UTF8))
                    {
                        writer.Write($"test1-{i}");
                    }
                }

                // Create the directories and files for ReportTxtFilePath
                for (int i = 1; i <= 100; i++)
                {
                    string dirPath = Path.Combine(ConfigHelper.ReportTxtFilePath, i.ToString());
                    Directory.CreateDirectory(dirPath);

                    string filePath = Path.Combine(dirPath, $"{i}.txt");
                    using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                    {
                        writer.Write($"test{i}");
                    }
                }
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.ToString());
            }

            _txtRepository = new TxtRepository(ConfigHelper.TxtFilePath, ConfigHelper.ReportTxtFilePath);
            _txtRepositoryExt = new TxtRepository(ConfigHelper.ExceptionFilePath, ConfigHelper.ExceptionFilePath);
        }

        [TestMethod]
        public void AddTxtTests()
        {
            // AddTxtSuccessful
            string folderName = "101";
            string txtName = "101";
            string content = "test101";
            bool isReport = false;

            // Act
            (Exception ex1, bool result1) = _txtRepository.AddTxt(folderName, txtName, content, isReport);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsTrue(result1);

            // 重複AddTxt造成錯誤
            (Exception ex2, bool result2) = _txtRepository.AddTxt(folderName, txtName, content, isReport);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("AddTxtError: File already exists - " + Path.Combine(ConfigHelper.TxtFilePath, folderName, txtName + ".txt"), ex2.Message);
            Assert.IsFalse(result2);

            // AddTxtReportSuccessful
            string content2 = "testReport";
            bool isReport2 = true;

            // Act
            (Exception ex3, bool result3) = _txtRepository.AddTxt(folderName, txtName, content2, isReport2);

            // Assert
            Assert.IsNull(ex3);
            Assert.IsTrue(result3);

            // 重複AddTxtReport造成錯誤
            (Exception ex4, bool result4) = _txtRepository.AddTxt(folderName, txtName, content, isReport2);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.AreEqual("AddTxtError: File already exists - " + Path.Combine(ConfigHelper.ReportTxtFilePath, folderName, txtName + ".txt"), ex4.Message);
            Assert.IsFalse(result4);


            //AddTxtException
            (Exception ex5, bool result5) = _txtRepositoryExt.AddTxt("Locked", "", content, isReport);

            // Assert
            Assert.IsNotNull(ex5);
            Assert.IsFalse(result5);
        }

        [TestMethod]
        public void GetTxtTests()
        {
            // GetTxtSuccessful
            for (int i = 1; i <= 100; i++)
            {
                // Act
                (Exception ex1, string result1) = _txtRepository.GetTxt(i.ToString(), i.ToString(), false);

                // Assert
                Assert.IsNull(ex1);
                Assert.IsNotNull(result1);
                Assert.AreEqual($"test{i}", result1);
            }

            // GetTxtReportSuccessful
            for (int i = 1; i <= 100; i++)
            {
                // Act
                (Exception ex2, string result2) = _txtRepository.GetTxt(i.ToString(), i.ToString(), true);

                // Assert
                Assert.IsNull(ex2);
                Assert.IsNotNull(result2);
                Assert.AreEqual($"test{i}", result2);
            }

            // GetTxt資料夾不存在
            string folderName = "-1";

            // Act
            (Exception ex3, string result3) = _txtRepository.GetTxt(folderName, "1", false);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("GetTxtError: Folder does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, folderName), ex3.Message);
            Assert.IsNull(result3);

            // GetTxtReport資料夾不存在
            (Exception ex4, string result4) = _txtRepository.GetTxt(folderName, "1", true);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.AreEqual("GetTxtError: Folder does not exist - " + Path.Combine(ConfigHelper.ReportTxtFilePath, folderName), ex4.Message);
            Assert.IsNull(result4);

            // GetTxt檔案不存在
            string txtName = "-1";

            // Act
            (Exception ex5, string result5) = _txtRepository.GetTxt("1", txtName, false);

            // Assert
            Assert.IsNotNull(ex5);
            Assert.AreEqual("GetTxtError: File does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, "1", txtName + ".txt"), ex5.Message);
            Assert.IsNull(result5);

            // GetTxtReport檔案不存在
            (Exception ex6, string result6) = _txtRepository.GetTxt("1", txtName, true);

            // Assert
            Assert.IsNotNull(ex6);
            Assert.AreEqual("GetTxtError: File does not exist - " + Path.Combine(ConfigHelper.ReportTxtFilePath, "1", txtName + ".txt"), ex6.Message);
            Assert.IsNull(result6);

            // GetTxtException
            (Exception ex7, string result7) = _txtRepositoryExt.GetTxt("Lock", "Locked", true);

            // Assert
            Assert.IsNotNull(ex7);
            Assert.IsNull(result7);
        }

        [TestMethod]
        public void EditTxtTests()
        {
            // EditTxtSuccessful
            for (int i = 1; i <= 100; i++)
            {
                // Act
                (Exception ex1, bool result1) = _txtRepository.EditTxt(i.ToString(), i.ToString(), $"new test{i}");

                // Assert
                Assert.IsNull(ex1);
                Assert.IsTrue(result1);
            }

            // EditTxt資料夾不存在
            string folderName = "-1";

            // Act
            (Exception ex2, bool result2) = _txtRepository.EditTxt(folderName, "1", "1");

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("EditTxtError: Folder does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, folderName), ex2.Message);
            Assert.IsFalse(result2);

            // EditTxt檔案不存在
            string txtName = "-1";

            // Act
            (Exception ex3, bool result3) = _txtRepository.EditTxt("1", txtName, "1");

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("EditTxtError: File does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, "1", txtName + ".txt"), ex3.Message);
            Assert.IsFalse(result3);

            // EditTxtException
            (Exception ex4, bool result4) = _txtRepositoryExt.EditTxt("Lock", "Locked", "1");

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void DelTxtTests()
        {
            // DelTxtSuccessful
            for (int i = 1; i <= 100; i++)
            {
                // Act
                (Exception ex1, bool result1) = _txtRepository.DelTxt(i.ToString(), i.ToString());

                // Assert
                Assert.IsNull(ex1);
                Assert.IsTrue(result1);
            }

            // DelTxt資料夾不存在
            string folderName = "-1";

            // Act
            (Exception ex2, bool result2) = _txtRepository.DelTxt(folderName, "1");

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("DelTxtError: Folder does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, folderName), ex2.Message);
            Assert.IsFalse(result2);

            // DelTxt檔案不存在
            string txtName = "-1";

            // Act
            (Exception ex3, bool result3) = _txtRepository.DelTxt("1", txtName);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("DelTxtError: File does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, "1", txtName + ".txt"), ex3.Message);
            Assert.IsFalse(result3);

            // DelTxtException
            (Exception ex4, bool result4) = _txtRepositoryExt.DelTxt("Lock", "DelLocked");

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }

        [TestMethod]
        public void GetMsgTxtsTests()
        {
            // GetMsgTxtsSuccessful
            string[] txtName = new string[100];
            for (int i = 0; i < 100; i++)
            {
                txtName[i] = $"1-{i + 1}";
            }

            // Act
            (Exception ex1, string[] result1) = _txtRepository.GetMsgTxts("1", txtName);

            // Assert
            Assert.IsNull(ex1);
            Assert.IsNotNull(result1);
            Assert.AreEqual(txtName.Length, result1.Length);

            for (int i = 0; i < result1.Length; i++)
            {
                Assert.AreEqual($"test1-{i + 1}", result1[i]);
            }

            // GetMsgTxts資料夾不存在
            string folderName = "-1";

            // Act
            (Exception ex2, string[] result2) = _txtRepository.GetMsgTxts(folderName, txtName);

            // Assert
            Assert.IsNotNull(ex2);
            Assert.AreEqual("GetMsgTxtsError: Folder does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, folderName), ex2.Message);
            Assert.IsNull(result2);

            // GetMsgTxts txtName空陣列
            string[] txtName1 = new string[0];

            // Act
            (Exception ex3, string[] result3) = _txtRepository.GetMsgTxts("1", txtName1);

            // Assert
            Assert.IsNull(ex3);
            Assert.IsNotNull(result3);
            Assert.IsTrue(result3.Length == 0);

            // GetMsgTxts檔案不存在
            string[] txtName2 = new string[50];
            for (int i = 0; i < 50; i++)
            {
                txtName2[i] = $"1-{i + 101}";
            }

            // Act
            (Exception ex4, string[] result4) = _txtRepository.GetMsgTxts("1", txtName2);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.AreEqual("GetMsgTxtsError: File does not exist: 1-101.txt", ex4.Message);
            Assert.IsNull(result4);

            // GetMsgTxtsException
            string[] txtName3 = new string[1];
            txtName3[0] = "Locked";

            (Exception ex5, string[] result5) = _txtRepositoryExt.GetMsgTxts("Lock", txtName3);

            // Assert
            Assert.IsNotNull(ex5);
            Assert.IsNull(result5);
        }

        [TestMethod]
        public void DelFolderTests()
        {
            // DelFolderSuccessful
            for (int i = 1; i <= 100; i++)
            {
                // Act
                (Exception ex1, bool result1) = _txtRepository.DelFolder(i.ToString(), false);

                // Assert
                Assert.IsNull(ex1);
                Assert.IsTrue(result1);

                // DelReportFolderSuccessful
                (Exception ex2, bool result2) = _txtRepository.DelFolder(i.ToString(), true);

                // Assert
                Assert.IsNull(ex2);
                Assert.IsTrue(result2);
            }

            // DelFolder資料夾不存在
            string folderName = "-1";

            // Act
            (Exception ex3, bool result3) = _txtRepository.DelFolder(folderName, false);

            // Assert
            Assert.IsNotNull(ex3);
            Assert.AreEqual("DelTxtError: Folder does not exist - " + Path.Combine(ConfigHelper.TxtFilePath, folderName), ex3.Message);
            Assert.IsFalse(result3);

            // DelFolderException
            (Exception ex4, bool result4) = _txtRepositoryExt.DelFolder("Locked", true);

            // Assert
            Assert.IsNotNull(ex4);
            Assert.IsFalse(result4);
        }
    }
}
