using K4os.Compression.LZ4;
using K4os.Compression.LZ4.Streams;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Board.Domain.Helper
{
    public class Lz4CompressedHelper
    {
        /// <summary>
        /// 壓縮 List<T> 物件的方法
        /// </summary>
        public byte[] Compress<T>(List<T> list)
        {
            // 將 List<T> 序列化為 byte 數組
            byte[] data;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // 創建一個二進制格式化器，用於序列化
                BinaryFormatter binaryFormatter = new BinaryFormatter();

                // 將物件序列化並寫入內存流
                binaryFormatter.Serialize(memoryStream, list);

                // 返回內存流中的 byte 數組
                data = memoryStream.ToArray();
            }

            // 創建一個內存流來保存壓縮後的數據
            using (MemoryStream output = new MemoryStream())
            {
                // 創建一個 LZ4 編碼流，並將其連接到內存流
                using (LZ4EncoderStream lz4Stream = LZ4Stream.Encode(output, LZ4Level.L00_FAST))
                {
                    // 將序列化後的數據寫入 LZ4 編碼流，進行壓縮
                    lz4Stream.Write(data, 0, data.Length);
                }

                // 確保數據被完全寫入，並返回壓縮後的 byte 數組
                return output.ToArray();
            }
        }

    }
}
