using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Models.Enum;
using System;
using System.Collections.Concurrent;

namespace Board.Ap.Applibs
{
    public class SessionAuthUtil : ISessionAuthUtil
    {
        // 使用ConcurrentDictionary來存儲SessionData
        private readonly ConcurrentDictionary<string, SessionData> _sessionDictionary = new ConcurrentDictionary<string, SessionData>();

        /// <summary>
        /// 創建sessionData 並存儲進sessionDictionary中
        /// </summary>
        public SessionData GenerateSessionData(int id, EnumPermissions? level)
        {
            // 生成SessionId
            string sessionId = Guid.NewGuid().ToString("N");

            // 創建新的SessionData
            SessionData sessionData = new SessionData
            {
                Id = id,
                SessionId = sessionId,
                Level = level,
                SessionTimeout = DateTime.Now.AddMinutes(30)
            };
            // 将SessionData存儲在sessionDictionary中
            _sessionDictionary.TryAdd(sessionId, sessionData);

            return sessionData;
        }

        /// <summary>
        /// 檢查SessionId是否在sessionDictionary中且未過期
        /// </summary>
        public bool IsValidSession(string sessionId)
        {
            // 檢查SessionId是否在sessionDictionary中
            if (_sessionDictionary.TryGetValue(sessionId, out SessionData sessionData))
            {
                // 確認SessionData是否過期
                if (sessionData.SessionTimeout > DateTime.Now)
                {
                    return true;
                }
                else
                {
                    // 將過期的Session移除
                    _sessionDictionary.TryRemove(sessionId, out _);
                }
            }

            return false;
        }

        /// <summary>
        /// 獲取SessionData
        /// </summary>
        public SessionData GetSessionData(string sessionId)
        {
            if (_sessionDictionary.TryGetValue(sessionId, out SessionData sessionData))
            {
                return sessionData;
            }

            return null;
        }

        /// <summary>
        /// 生成刷新效期的 Session
        /// </summary>
        public void ExpRefreshSessionData(string sessionId)
        {
            if (_sessionDictionary.TryGetValue(sessionId, out SessionData sessionData))
            {
                // 先準備舊資料
                SessionData originalSessionData = sessionData;
                // 更新時間
                sessionData.SessionTimeout = DateTime.Now.AddMinutes(30);
                // 將資料更新
                _sessionDictionary.TryUpdate(sessionId, sessionData, originalSessionData);
            }
        }

        /// <summary>
        /// 移除字典中的SessionData
        /// </summary>
        public bool DelSessionData(string sessionId)
        {
            return _sessionDictionary.TryRemove(sessionId, out _);
        }
    }
}
