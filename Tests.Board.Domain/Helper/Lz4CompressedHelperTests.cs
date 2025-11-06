using Board.Domain.Helper;
using Board.Domain.Models.DTO;
using K4os.Compression.LZ4.Streams;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Tests.Board.Domain.Helper
{
    [TestClass()]
    public class Lz4CompressedHelperTests
    {
        private Lz4CompressedHelper _lz4CompressedHelper;
        private List<MessageRespDTO> _messages;

        [TestInitialize]
        public void Init()
        {
            _lz4CompressedHelper = new Lz4CompressedHelper();
            _messages = GenerateTestMessages(100);
        }

        [TestMethod()]
        public void CompressTest()
        {
            // Act
            string base64StringMessages = Convert.ToBase64String(_lz4CompressedHelper.Compress(_messages));

            // 將字串轉回byte Array
            byte[] byteArrayMessages = Convert.FromBase64String(base64StringMessages);

            // 解壓縮並反序列化
            List<MessageRespDTO> decompressedMessages = Decompress<MessageRespDTO>(byteArrayMessages);

            // Assert
            Assert.IsNotNull(decompressedMessages);
            Assert.AreEqual(_messages.Count, decompressedMessages.Count);

            int i = 0;
            foreach (MessageRespDTO message in _messages)
            {
                Assert.AreEqual(message.Id, decompressedMessages[i].Id);
                Assert.AreEqual(message.MemNickname, decompressedMessages[i].MemNickname);
                Assert.AreEqual(message.Content, decompressedMessages[i].Content);
                Assert.AreEqual(message.CreateDate, decompressedMessages[i].CreateDate);
                i++;
            }
        }


        /// <summary>
        /// 解壓縮 byte 數組並還原為 List<T> 物件的方法
        /// </summary>
        private List<T> Decompress<T>(byte[] compressedData)
        {
            using (MemoryStream input = new MemoryStream(compressedData))// 創建一個內存流來保存解壓縮後的數據
            using (LZ4DecoderStream lz4Stream = LZ4Stream.Decode(input))// 創建一個 LZ4 解碼流，並將其連接到內存流
            using (MemoryStream output = new MemoryStream())// 創建一個內存流來保存解壓縮後的數據
            {
                // 將解壓縮後的數據寫入內存流
                lz4Stream.CopyTo(output);

                // 將內存流中的數據轉換為 byte 數組
                byte[] data = output.ToArray();

                // 創建一個內存流來讀取解壓縮後的數據
                using (MemoryStream memoryStream = new MemoryStream(data))
                {
                    // 創建一個二進制格式化器，用於反序列化
                    BinaryFormatter binaryFormatter = new BinaryFormatter();

                    // 將 byte 數組反序列化為 List<T> 並返回
                    return (List<T>)binaryFormatter.Deserialize(memoryStream);
                }
            }
        }

        private List<MessageRespDTO> GenerateTestMessages(int count)
        {
            List<MessageRespDTO> messages = new List<MessageRespDTO>();
            for (int i = 1; i <= count; i++)
            {
                messages.Add(new MessageRespDTO
                {
                    Id = i,
                    MemNickname = $"Nickname{i}",
                    Content = $"testContent{i}",
                    CreateDate = DateTime.Now.AddMinutes(-i)
                });
            }
            return messages;
        }
    }
}