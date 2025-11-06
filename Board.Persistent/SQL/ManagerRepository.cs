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
    public class ManagerRepository : IManagerRepository
    {
        private readonly string _dbconn = string.Empty;

        public ManagerRepository(string connectionString)
        {
            _dbconn = connectionString;
        }

        // 登入(新)
        public (Exception ex, int id, EnumPermissions level) LoginInfo(string account, string password)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getLoginManager", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@password", password);

                    // 開啟連線
                    conn.Open();

                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否確定只返回一行資料
                    if (dt.Rows.Count == 1)
                    {
                        DataRow row = dt.Rows[0];
                        int id = Convert.ToInt32(row["f_id"]);
                        EnumPermissions level = (EnumPermissions)Convert.ToInt32(row["f_level"]);
                        return (null, id, level);
                    }
                    else
                    {
                        return (new Exception("LoginInfo: Login failed, wrong account or password."), 0, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, 0, 0);
            }
        }

        // 管理員列表
        public (Exception, List<ViewManagerRespDTO>) ViewManager(int pageIndex, int pageSize)
        {
            DataTable dt = new DataTable();
            List<ViewManagerRespDTO> managers = new List<ViewManagerRespDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getManagers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@pageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    // 開啟連線
                    conn.Open();
                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否有資料
                    if (dt.Rows.Count < 1) return (null, managers);

                    // 處理每一行數據
                    foreach (DataRow row in dt.Rows)
                    {
                        ViewManagerRespDTO manager = new ViewManagerRespDTO
                        {
                            Id = Convert.ToInt32(row["f_id"]),
                            Nickname = Convert.ToString(row["f_nickname"]),
                            Level = (EnumPermissions?)Convert.ToInt32(row["f_level"])
                    };
                        managers.Add(manager);
                    }

                    if (managers.Count > 0)
                    {
                        return (null, managers);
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

        // 檢視管理員
       public (Exception, Manager) GetManager(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getManager", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);

                    // 開啟連線
                    conn.Open();

                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否確定只返回一行資料
                    if (dt.Rows.Count == 1)
                    {
                        DataRow row = dt.Rows[0];
                        Manager manager = new Manager
                        {
                            Id = id,
                            Account = Convert.ToString(row["f_account"]),
                            Password = "********",
                            Nickname = Convert.ToString(row["f_nickname"]),
                            Level = (EnumPermissions)Convert.ToInt32(row["f_level"])
                        };
                        return (null, manager);
                    }
                    else
                    {
                        return (new Exception($"GetManager: 管理員ID不存在 ID: {id}."), null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 新增管理員
        public (Exception, bool) AddManager(string account, string password, string nickname, EnumPermissions level)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addManager", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@nickname", nickname);
                    cmd.Parameters.AddWithValue("@level", Convert.ToInt32(level));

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
                    else if (returnValue == -1)
                    {
                        return (null, false);
                    }
                    else
                    {
                        return (new Exception($"AddManager: 新增錯誤，無成功新增，或新增多筆資料."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 修改管理員
        public (Exception, bool) EditManager(int id, string account, string password, string nickname, EnumPermissions level)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_editManager", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@nickname", nickname);
                    cmd.Parameters.AddWithValue("@level", Convert.ToInt32(level));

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
                        return (new Exception($"EditManager: 管理員ID不存在 ID{id}."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 刪除管理員
        public (Exception, bool) DelManager(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delManager", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);                    

                    // 開啟連線
                    conn.Open();

                    // 執行SP
                    int returnValue = Convert.ToInt32(cmd.ExecuteNonQuery());

                    // 判斷返回值是否正確
                    if (returnValue == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception($"DelManager: 此管理員ID無刪除任何資料或誤刪多筆資料 ID{id}."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 會員列表
        public (Exception, List<ViewMemberRespDTO>) ViewMember(int pageIndex, int pageSize, bool isLock, DateTime dateTimeNow)
        {
            DataTable dt = new DataTable();
            List<ViewMemberRespDTO> members = new List<ViewMemberRespDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getMembers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@pageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    cmd.Parameters.AddWithValue("@isLock", isLock);
                    cmd.Parameters.AddWithValue("@dateTimeNow", dateTimeNow);

                    // 開啟連線
                    conn.Open();
                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否有資料
                    if (dt.Rows.Count < 1) return (null, members);

                    // 處理每一行數據
                    foreach (DataRow row in dt.Rows)
                    {
                        ViewMemberRespDTO member = new ViewMemberRespDTO
                        {
                            Id = Convert.ToInt32(row["f_id"]),
                            Nickname = Convert.ToString(row["f_nickname"]),
                            Email = Convert.ToString(row["f_email"]),
                            Phone = Convert.ToString(row["f_phone"]),
                            UnbanDate = Convert.ToDateTime(row["f_unbanDate"])
                        };
                        members.Add(member);
                    }

                    if (members.Count > 0)
                    {
                        return (null, members);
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

        // 檢視會員
        public (Exception, Members) GetMember(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getMember", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);

                    // 開啟連線
                    conn.Open();

                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否確定只返回一行資料
                    if (dt.Rows.Count == 1)
                    {
                        DataRow row = dt.Rows[0];
                        Members member = new Members
                        {
                            Id = id,
                            Email = Convert.ToString(row["f_email"]),
                            Password = "********",
                            Nickname = Convert.ToString(row["f_nickname"]),
                            Phone = Convert.ToString(row["f_phone"]),
                            Gender = Convert.ToBoolean(row["f_gender"]),
                            Birth = Convert.ToDateTime(row["f_birth"]),
                            ReportNum = Convert.ToByte(row["f_reportNum"]),
                            BanNum = Convert.ToByte(row["f_banNum"]),
                            UnbanDate = Convert.ToDateTime(row["f_unbanDate"])
                        };
                        return (null, member);
                    }
                    else
                    {
                        return (new Exception($"GetMember: 會員ID不存在 ID: {id}."), null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 修改會員封鎖狀態
        public (Exception, bool) EditMemberUnbanData(int id, DateTime dateTimeNow)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_editMemberUnbanDate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@dateTimeNow", dateTimeNow);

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
                        return (new Exception($"EditMember: 會員ID不存在 ID{id}."), false);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }

        // 刪除檢舉
        public (Exception, int) DelReport(int id, bool isDel, DateTime dateTimeNow)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delReport", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@isDel", isDel);
                    cmd.Parameters.AddWithValue("@dateTimeNow", dateTimeNow);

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

                    // 執行SQL
                    cmd.ExecuteNonQuery();

                    int returnValue = Convert.ToInt32(returnParameter.Value);

                    // 判斷返回值是否正確
                    if (returnValue == 0) 
                    {
                        return (new Exception($"DelReport: ID不存在或刪除到多筆資料 ID：{id}."), returnValue);
                    }
                    else
                    {
                        return (null, returnValue);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, 0);
            }
        }

        // 檢舉列表
        public (Exception, List<ViewReportRespDTO>) ViewReport(int pageIndex, int pageSize, bool isProcessed)
        {
            DataTable dt = new DataTable();
            List<ViewReportRespDTO> viewReports = new List<ViewReportRespDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getReports", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@pageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    cmd.Parameters.AddWithValue("@isProcessed", isProcessed);

                    // 開啟連線
                    conn.Open();
                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否有資料
                    if (dt.Rows.Count < 1) return (null, viewReports);

                    // 處理每一行數據
                    foreach (DataRow row in dt.Rows)
                    {
                        ViewReportRespDTO viewReport = new ViewReportRespDTO
                        {
                            Id = Convert.ToInt32(row["f_id"]),
                            ArtMsgId = Convert.ToInt32(row["f_artmsgId"]),
                            Decide = Convert.ToBoolean(row["f_decide"]),
                            Subject = Convert.ToString(row["f_subject"]),
                            IsProcessed = Convert.ToBoolean(row["f_isProcessed"])
                        };
                        viewReports.Add(viewReport);
                    }

                    if (viewReports.Count > 0)
                    {
                        return (null, viewReports);
                    }
                    else
                    {
                        return (new Exception("ViewReport: No reports found."), null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 單一檢舉頁面 
        public (Exception, Report) GetReport(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getReport", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);

                    // 開啟連線
                    conn.Open();

                    // 使用SqlDateAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // 執行Fill命令將結果存到 DataTable
                    }

                    // 檢查是否確定只返回一行資料
                    if (dt.Rows.Count == 1)
                    {
                        DataRow row = dt.Rows[0];
                        Report report = new Report
                        {
                            Id = id,
                            ArtMsgId = Convert.ToInt32(row["f_artmsgId"]),
                            Decide = Convert.ToBoolean(row["f_decide"]),
                            Subject = Convert.ToString(row["f_subject"]),
                            IsProcessed = Convert.ToBoolean(row["f_isProcessed"])
                        };
                        return (null, report);
                    }
                    else
                    {
                        return (new Exception($"GetReport: 檢舉ID不存在 ID: {id}."), null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex, null);
            }
        }

        // 文章留言刪除判斷
        public (Exception ex, int[] artIds, (int artId, int msgId)[] artMsgIds) DelArtMsgByLockDate(DateTime dateNow)
        {
            DataSet ds = new DataSet();
            int[] artIds = new int[0];
            (int, int)[] artAndMsgIds = new (int, int)[0];
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_delArtMsgByLockDate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@dateNow", dateNow);

                    // 開啟連線
                    conn.Open();

                    // 使用SqlDataAdapter從資料庫讀取數據
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(ds); // 執行Fill命令將結果存到 DataSet
                    }

                    // 檢查是否有文章ID
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        artIds = ds.Tables[0].Rows.Cast<DataRow>()
                            .Select(row => row.Field<int>("artId"))
                            .ToArray();
                    }

                    // 檢查是否有留言ID
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        artAndMsgIds = ds.Tables[1].Rows.Cast<DataRow>()
                            .Select(row => (row.Field<int>("artId"), row.Field<int>("msgId")))
                            .ToArray();
                    }

                    return (null, artIds, artAndMsgIds);
                }
            }
            catch (Exception ex)
            {
                return (ex, null, null);
            }
        }
    }
}
