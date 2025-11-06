using Board.Domain.Models;
using Board.Domain.Models.Enum;

namespace Board.Ap.IApplibs
{
    public interface ISessionAuthUtil
    {
        /// <summary>
        /// 創建sessionData 並存儲進sessionDictionary中
        /// </summary>
        SessionData GenerateSessionData(int id, EnumPermissions? level);
        /// <summary>
        /// 檢查SessionId是否在sessionDictionary中且未過期
        /// </summary>
        bool IsValidSession(string sessionId);
        /// <summary>
        /// 獲取SessionData
        /// </summary>
        SessionData GetSessionData(string sessionId);
        /// <summary>
        /// 生成刷新效期的 Session
        /// </summary>
        void ExpRefreshSessionData(string sessionId);
        /// <summary>
        /// 移除字典中的SessionData
        /// </summary>
        bool DelSessionData(string sessionId);       
    }
}
