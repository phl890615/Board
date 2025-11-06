using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Board.Persistent.SQL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _dbconn = string.Empty;

        public UserRepository(string connectionString)
        {
            _dbconn = connectionString;
        }

        // 登入(新)
        public (Exception, LoginJwtDTO) LoginInfo(string email, string password)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getLoginJwt", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@email", email);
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
                        LoginJwtDTO loginJwtDTO = new LoginJwtDTO
                        {
                            Id = Convert.ToInt32(row["f_id"]),
                            Email = Convert.ToString(row["f_email"]),
                            Nickname = Convert.ToString(row["f_nickname"]),
                            UnbanDate = Convert.ToDateTime(row["f_unbanDate"]),
                        };
                        return (null, loginJwtDTO);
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

        //會員註冊(新)
        public (Exception, bool) AddUserAndAddQA(string email, string password, string nickname, string phone, bool gender, DateTime birth, EnumUserPwdQ pwdQ1, string pwdA1, EnumUserPwdQ pwdQ2, string pwdA2, EnumUserPwdQ pwdQ3, string pwdA3)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_addUserAndAddQA", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@nickname", nickname);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@birth", birth);
                    cmd.Parameters.AddWithValue("@pwdQ1", Convert.ToByte(pwdQ1));
                    cmd.Parameters.AddWithValue("@pwdA1", pwdA1);
                    cmd.Parameters.AddWithValue("@pwdQ2", Convert.ToByte(pwdQ2));
                    cmd.Parameters.AddWithValue("@pwdA2", pwdA2);
                    cmd.Parameters.AddWithValue("@pwdQ3", Convert.ToByte(pwdQ3));
                    cmd.Parameters.AddWithValue("@pwdA3", pwdA3);

                    // 開啟連線
                    conn.Open();

                    int result = cmd.ExecuteNonQuery(); // 返回影響行數

                    if (result == 2)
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

        // 忘記密碼表單
        public (Exception, bool) ForgetPwd(string email, EnumUserPwdQ pwdQ, string pwdA, string newPwd)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getQAAndEditPwd", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pwdQ", Convert.ToByte(pwdQ));
                    cmd.Parameters.AddWithValue("@pwdA", pwdA);
                    cmd.Parameters.AddWithValue("@newPwd", newPwd);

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

        //修改密碼表單
        public (Exception, bool) EditPwd(int id, string oldPwd, string newPwd)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_editPwd", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@oldPwd", oldPwd);
                    cmd.Parameters.AddWithValue("@newPwd", newPwd);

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

        // 會員檢視
        public (Exception, UserRespReqDTO) GetUser(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_getUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);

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
                        UserRespReqDTO userRespReqDTO =  new UserRespReqDTO
                        {
                            Email = Convert.ToString(row["f_email"]),
                            Nickname = Convert.ToString(row["f_nickname"]),
                            Phone = Convert.ToString(row["f_phone"]),
                            Gender = Convert.ToBoolean(row["f_gender"]),
                            Birth = Convert.ToDateTime(row["f_birth"])
                        };
                        return (null, userRespReqDTO);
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

        //會員修改
        public (Exception, bool) EditUser(int id, string nickname, string phone, bool gender, DateTime birth)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbconn))
                using (SqlCommand cmd = new SqlCommand("pro_Board_editUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nickname", nickname);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@birth", birth);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery(); // 返回影響行數

                    if (result == 1)
                    {
                        return (null, true);
                    }
                    else
                    {
                        return (new Exception("EditUser: 會員不存在."), false);
                    }
                }

            }
            catch (Exception ex)
            {
                return (ex, false);
            }
        }
    }
}
