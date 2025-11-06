using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Board.Persistent.SQL
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly string _dbconn = string.Empty;

        public ArticleRepository(string connectionString)
        {
            _dbconn = connectionString;
        }

        // 發表文章
        public (Exception, int) AddArticle(int memId, EnumCategory catId, string title, DateTime createDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addArticle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@catId", Convert.ToInt32(catId));
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@createDate", createDate);

                    // 開啟連線
                    conn.Open();
                    // 抓到第一行第一列的資料
                    int result = Convert.ToInt32(cmd.ExecuteScalar());

                    // 判斷result是否有抓到回傳值
                    if (result != 0)
                    {
                        return (null, result);
                    }
                    else
                    {
                        return (new Exception("AddArticle: No result returned"), 0); // 操作未成功，返回異常
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, 0);
            }
        }

        // 單一文章頁面
        public (Exception, ArticleDataDTO) GetArticleAndGetMsgs(int id, DateTime dateNow, int offset, int fetch)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getArticleAndGetMessages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@dateNow", dateNow);
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@fetch", fetch);


                    // 開啟連線
                    conn.Open();
                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(ds); // 執行Fill命令將結果存到 DataSet
                    }

                    // 至少有文章資料
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count == 1)
                    {
                        // 文章Table
                        DataTable dtArt = ds.Tables[0];
                        DataRow dtArtRow = dtArt.Rows[0];

                        ArticleDataDTO article = new ArticleDataDTO
                        {
                            MemNickname = Convert.ToString(dtArtRow["memNickname"]),
                            CatId = (EnumCategory?)Convert.ToInt32(dtArtRow["catId"]),
                            Title = Convert.ToString(dtArtRow["title"]),
                            LikeCount = Convert.ToInt32(dtArtRow["likeCount"]),
                            CreateDate = Convert.ToDateTime(dtArtRow["createDate"]),
                            Messages = new List<MessageDataDTO>()
                        };

                        // 檢查此文章是否有留言資料
                        if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        {
                            // 留言Table
                            DataTable dtMegs = ds.Tables[1];

                            foreach (DataRow row in dtMegs.Rows)
                            {
                                MessageDataDTO message = new MessageDataDTO
                                {
                                    Id = Convert.ToInt32(row["msgId"]),
                                    MemNickname = Convert.ToString(row["memNickname"]),
                                    CreateDate = Convert.ToDateTime(row["createDate"])
                                };
                                article.Messages.Add(message);
                            }
                        }
                        return (null, article);
                    }
                    else
                    {
                        return (null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 編輯文章
        public (Exception, bool) EditArticle(int id, int memId, EnumCategory catId, string title)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_editArticle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@catId", Convert.ToInt32(catId));
                    cmd.Parameters.AddWithValue("@title", title);

                    // 開啟連線
                    conn.Open();
                    int result = cmd.ExecuteNonQuery(); // 返回影響行數

                    if (result == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (null, false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 刪除文章
        public (Exception, bool) DelArticle(int id, int memId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delArticle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@memId", memId);

                    // 抓取返回值的參數
                    SqlParameter returnParameter = new SqlParameter
                    {
                        ParameterName = "@ReturnVal",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnParameter);

                    // 開啟連線
                    conn.Open();

                    // 執行SP
                    cmd.ExecuteNonQuery();
                    int returnValue = Convert.ToInt32(returnParameter.Value);

                    // 判斷返回值是否正確
                    if (returnValue == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("DelArticle: 沒權限."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 文章總覽
        public (Exception, List<Article>) ViewArticle(int memId, EnumCategory catId, string titleKeyword, int pageIndex, int pageSize, DateTime dateNow)
        {
            DataTable dt = new DataTable();
            List<Article> articles = new List<Article>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getArticles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@catId", Convert.ToInt32(catId));
                    cmd.Parameters.AddWithValue("@titleKeyword", titleKeyword);
                    cmd.Parameters.AddWithValue("@pageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    cmd.Parameters.AddWithValue("@dateNow", dateNow);

                    // 開啟連線
                    conn.Open();
                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否有資料
                    if (dt.Rows.Count < 1) return (null, articles);

                    // 處理每一行數據
                    foreach (DataRow row in dt.Rows)
                    {
                        Article article = new Article
                        {
                            Id = Convert.ToInt32(row["artId"]),
                            MemNickname = Convert.ToString(row["memNickname"]),
                            CatId = (EnumCategory?)Convert.ToInt32(row["catId"]),
                            Title = Convert.ToString(row["title"]),
                            Like = Convert.ToInt32(row["likeCount"]),
                            CreateDate = Convert.ToDateTime(row["createDate"])
                        };
                        articles.Add(article);
                    }

                    return (null, articles);
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 批量新增按讚
        public (Exception, bool) AddLikes(List<(int memId, int artId)> likeRequests)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("memId", typeof(int));
            dt.Columns.Add("artId", typeof(int));

            foreach ((int memId, int artId) request in likeRequests)
            {
                dt.Rows.Add(request.memId, request.artId);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addLikes", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter parameter = cmd.Parameters.AddWithValue("@likesData", dt);
                    parameter.SqlDbType = SqlDbType.Structured;
                    parameter.TypeName = "dbo.type_Board_addLikesData";

                    // 開啟連線
                    conn.Open();

                    // 執行SP
                    int returnValue = Convert.ToInt32(cmd.ExecuteNonQuery());

                    if (returnValue >= 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("AddLikes: 文章已按讚 or 文章ID不存在."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 刪除按讚
        public (Exception, bool) DelLike(int memId, int artId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delLike", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@artId", artId);

                    // 開啟連線
                    conn.Open();

                    int result = cmd.ExecuteNonQuery(); // 返回影響行數

                    if (result == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("DelLike: No likes were removed."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 批量新增留言
        public (Exception ex, (string guidKey, int msgId)[]) AddMsgs(List<(string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate)> msgRequests)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("guidKey", typeof(string));
            dt.Columns.Add("memId", typeof(int));
            dt.Columns.Add("artId", typeof(int));
            dt.Columns.Add("createDate", typeof(DateTime));
            dt.Columns.Add("lockDate", typeof(DateTime));
            (string guidKey, int msgId)[] keyMsgIds = new (string, int)[0];
            foreach ((string guidKey, int memId, int artId, DateTime createDate, DateTime lockDate) request in msgRequests)
            {
                dt.Rows.Add(request.guidKey, request.memId, request.artId, request.createDate, request.lockDate);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addMessages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter parameter = cmd.Parameters.AddWithValue("@msgData", dt);
                    parameter.SqlDbType = SqlDbType.Structured;
                    parameter.TypeName = "dbo.type_Board_addMessagesData";

                    // 開啟連線
                    conn.Open();

                    DataTable resultTable = new DataTable();
                    // 使用SqlDataAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(resultTable); // 執行Fill命令將結果存到 DataTable
                    }

                    if (resultTable.Rows.Count > 0)
                    {
                        keyMsgIds = resultTable.Rows.Cast<DataRow>()
                            .Select(o => (o.Field<string>("guidKey"), o.Field<int>("msgId")))
                            .ToArray();

                        return (null, keyMsgIds);
                    }
                    else
                    {
                        return (null, keyMsgIds);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 修改留言
        public (Exception, bool) EditMsg(int id, int memId, int artId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_checkEditMessage", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@artId", artId);


                    // 抓取返回值的參數
                    SqlParameter returnParameter = new SqlParameter
                    {
                        ParameterName = "@ReturnVal",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnParameter);

                    // 開啟連線
                    conn.Open();

                    // 執行SP
                    cmd.ExecuteNonQuery();
                    int returnValue = Convert.ToInt32(returnParameter.Value);

                    // 判斷返回值是否正確
                    if (returnValue == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("EditMsg: 權限不足OR無此留言"), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 刪除留言
        public (Exception, bool) DelMsg(int id, int memId, int artId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delMessage", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@artId", artId);

                    // 抓取返回值的參數
                    SqlParameter returnParameter = new SqlParameter
                    {
                        ParameterName = "@ReturnVal",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnParameter);

                    // 開啟連線
                    conn.Open();

                    // 執行SP
                    cmd.ExecuteNonQuery();

                    int returnValue = Convert.ToInt32(returnParameter.Value);

                    // 判斷返回值是否正確
                    if (returnValue == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("DelMsg: 權限不足OR無此留言. "), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 文章及留言檢舉功能
        public (Exception, int) AddReport(int memId, int artMsgId, bool decide, string subject)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addReport", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@memId", memId);
                    cmd.Parameters.AddWithValue("@artMsgId", artMsgId);
                    cmd.Parameters.AddWithValue("@decide", decide);
                    cmd.Parameters.AddWithValue("@subject", subject);

                    // 抓取返回值的參數
                    SqlParameter returnParameter = new SqlParameter
                    {
                        ParameterName = "@ReturnVal",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnParameter);

                    // 開啟連線
                    conn.Open();

                    // 抓到第一行第一列的資料
                    int repId = Convert.ToInt32(cmd.ExecuteScalar());

                    int returnValue = Convert.ToInt32(returnParameter.Value);

                    // 判斷返回值是否正確
                    if (returnValue == 1)
                    {
                        return (null, repId);
                    }
                    else if (returnValue == -1)
                    {
                        return (new Exception("AddReport: Message does not exist."), 0);
                    }
                    else
                    {
                        return (new Exception("AddReport: Article does not exist."), 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, 0);
            }
        }
    }
}
