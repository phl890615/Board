using Autofac.Features.Indexed;
using Board.Ap.Applibs;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Models.Enum;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;

namespace Board.Ap.Controllers
{
    [RoutePrefix("api/Manager")]
    public class ManagerController : ApiController
    {
        // SuperUser
        private readonly SuperUserHelper _superUserHelper;
        // SessionAuthUtil
        private readonly ISessionAuthUtil _sessionAuthUtil;
        // ManagerRepository
        private readonly IManagerRepository _managerRepository;
        // RepTxt存儲路徑
        private readonly ITxtRepository _txtRepository;
        // 日誌紀錄
        private readonly Logger _log;

        public ManagerController(SuperUserHelper superUserHelper, ITxtRepository txtRepository, IIndex<string, Logger> loggerIndex, ISessionAuthUtil sessionAuthUtil, IManagerRepository managerRepository)
        {
            _superUserHelper = superUserHelper;
            _txtRepository = txtRepository;
            _sessionAuthUtil = sessionAuthUtil;
            _managerRepository = managerRepository;
            _log = loggerIndex["Managers"];
        }

        // 加密的方法
        private string Hash(string hashValue)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(hashValue));

                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Cookie回傳語句
        private HttpResponseMessage CreateSessionResponse(string sessionId, object content)
        {
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
            CookieHeaderValue cookie = new CookieHeaderValue("SessionId", sessionId)
            {
                Expires = DateTimeOffset.UtcNow.AddMinutes(30),  // 設置cookie有效期限
                HttpOnly = true,  // 增加安全性，前端JS無法讀取此Cookie
                Secure = Request.RequestUri.Scheme == Uri.UriSchemeHttps
            };
            response.Headers.AddCookies(new CookieHeaderValue[] { cookie });
            string jsonContent = JsonConvert.SerializeObject(content);
            response.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            return response;
        }

        // 管者員登入
        [HttpPost]
        [Route("Login")]
        public IHttpActionResult Login([FromBody] LoginReqDTO loginInfo)
        {
            if (loginInfo == null) return Ok("0");

            // 檢查帳號及密碼是否有值且不能全空格
            if (string.IsNullOrWhiteSpace(loginInfo.Account) || string.IsNullOrWhiteSpace(loginInfo.Password)) return Ok("0");

            // 檢查帳號是否大於20個字
            if (loginInfo.Account.Length > 20) return Ok("0");

            // 檢查是否為SuperUser
            (bool result, EnumPermissions superUserPermissions) = _superUserHelper.IsSuperUser(Hash(loginInfo.Account), Hash(loginInfo.Password));

            if (result)
            {
                _log.Info($"Super User Login");
                // 產生sessionData
                SessionData sessionData = _sessionAuthUtil.GenerateSessionData(-1, superUserPermissions);
                return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
            }
            else
            {
                // 執行SQL
                (Exception ex, int id, EnumPermissions? level) = _managerRepository.LoginInfo(loginInfo.Account, Hash(loginInfo.Password));

                if (ex != null || id == 0 || level == null)
                {
                    _log.Warn($"Login error: {ex}");
                    return Ok("0");
                }

                _log.Info($"Manager ID: {id} Login");
                // 產生sessionData
                SessionData sessionData = _sessionAuthUtil.GenerateSessionData(id, level);
                return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
            }
        }

        // 管者員登出
        [HttpGet]
        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            _log.Info($"Manager ID:{sessionData.Id} Logout");

            // 移除字典中key為SessionId的資料
            _sessionAuthUtil.DelSessionData(sessionData.SessionId);

            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
            CookieHeaderValue cookie = new CookieHeaderValue("SessionId", "") // value設為空值
            {
                Expires = DateTimeOffset.UtcNow.AddDays(-1),  // 把過期時間設為過去的時間
                HttpOnly = true,  // 增加安全性，前端JS無法讀取此Cookie
                Secure = Request.RequestUri.Scheme == Uri.UriSchemeHttps
            };

            response.Headers.AddCookies(new CookieHeaderValue[] { cookie });
            response.Content = new StringContent("{ \"Status\": true }", Encoding.UTF8, "application/json");
            return ResponseMessage(response);
        }

        // 管理者列表
        [HttpGet]
        [Route("ViewManager")]
        public IHttpActionResult ViewManager([FromUri] int pageIndex)
        {
            if (pageIndex < 1) return Ok("0");

            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 執行SQL
            (Exception ex, List<ViewManagerRespDTO> managers) = _managerRepository.ViewManager(pageIndex, 30);

            if (ex == null && managers == null)
            {
                _log.Info($"ViewManager: 目前沒資料.");
                return Ok("0");
            }

            if (ex != null && managers == null)
            {
                _log.Warn($"ViewManager error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);

            if (managers.Any())
            {
                // 返回SessionId
                return ResponseMessage(CreateSessionResponse(sessionData.SessionId, managers));
            }
            else
            {
                // 返回SessionId
                return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
            }
        }

        // 檢視管理者
        [HttpGet]
        [Route("GetManager")]
        public IHttpActionResult GetManager([FromUri] int id)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有檢視管理員的權限
            if ((sessionData.Level & EnumPermissions.GetManager) != EnumPermissions.GetManager)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無檢視管理者權限");
                return Ok("0");
            }

            // 執行SQL
            (Exception ex, Manager manager) = _managerRepository.GetManager(id);

            if (ex != null || manager == null)
            {
                _log.Warn($"GetManager error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, manager));
        }

        // 新增管理者帳戶
        [HttpPost]
        [Route("AddManager")]
        public IHttpActionResult AddManager([FromBody] Manager model)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有新增帳號的權限
            if ((sessionData.Level & EnumPermissions.AddManager) != EnumPermissions.AddManager)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無新增管理者權限");
                return Ok("0");
            }

            if (model == null) return Ok("0");

            // 檢查帳號是否有值且不超過20個字符
            if (string.IsNullOrWhiteSpace(model.Account) || model.Account.Length > 20) return Ok("0");

            // 檢查密碼是否有值且不是全部為空
            if (string.IsNullOrWhiteSpace(model.Password)) return Ok("0");

            // 檢查名稱是否有值且不是全部為空，不超過10個字符
            if (string.IsNullOrWhiteSpace(model.Nickname) || model.Nickname.Length > 10) return Ok("0");

            // 將所有權限組合在一起
            EnumPermissions allEnumPermissions = Enum.GetValues(typeof(EnumPermissions)).Cast<EnumPermissions>().Aggregate((a, b) => a | b);

            // 檢查等級權限是否為有效的EnumPermissions值
            if ((model.Level & allEnumPermissions) != model.Level) return Ok("0");

            (Exception ex, bool result) = _managerRepository.AddManager(model.Account, Hash(model.Password), model.Nickname, model.Level);

            if (ex == null && !result)
            {
                _log.Info($"AddMaganer 帳號已經存在: {model.Account}");
                return Ok("0");
            }

            if (ex != null && !result)
            {
                _log.Warn($"AddMaganer SQL error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
        }

        // 修改管理者帳戶
        [HttpPut]
        [Route("EditManager")]
        public IHttpActionResult EditManager([FromBody] Manager model)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有修改管理者的權限
            if ((sessionData.Level & EnumPermissions.EditManager) != EnumPermissions.EditManager)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無修改管理者權限");
                return Ok("0");
            }
            if (model == null || model.Id == 0) return Ok("0");

            // 檢查帳號是否有值且不超過20個字符
            if (string.IsNullOrWhiteSpace(model.Account) || model.Account.Length > 20) return Ok("0");

            // 檢查密碼是否有值且不是全部為空
            if (string.IsNullOrWhiteSpace(model.Password)) return Ok("0");

            // 檢查名稱是否有值且不是全部為空，不超過10個字符
            if (string.IsNullOrWhiteSpace(model.Nickname) || model.Nickname.Length > 10) return Ok("0");

            // 將所有權限組合在一起
            EnumPermissions allEnumPermissions = Enum.GetValues(typeof(EnumPermissions)).Cast<EnumPermissions>().Aggregate((a, b) => a | b);

            // 檢查等級權限是否為有效的EnumPermissions值
            if ((model.Level & allEnumPermissions) != model.Level) return Ok("0");

            // 執行SQL
            (Exception ex, bool result) = _managerRepository.EditManager(model.Id, model.Account, Hash(model.Password), model.Nickname, model.Level);

            if (ex != null || !result)
            {
                _log.Warn($"EditMaganer SQL error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
        }

        // 刪除管者員
        [HttpDelete]
        [Route("DelManager")]
        public IHttpActionResult DelManager([FromUri] int id)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有刪除管理員的權限
            if ((sessionData.Level & EnumPermissions.DelManager) != EnumPermissions.DelManager)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無刪除管理者權限");
                return Ok("0");
            }

            if (id == 0) return Ok("0");

            // 執行SQL
            (Exception ex, bool result) = _managerRepository.DelManager(id);

            if (ex != null || !result)
            {
                _log.Warn($"DelReport error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
        }

        // 會員列表
        [HttpGet]
        [Route("ViewMember")]
        public IHttpActionResult ViewMember([FromUri] int pageIndex, [FromUri] bool isLock)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            if (pageIndex < 1) return Ok("0");

            // 執行SQL檢視所有會員
            (Exception ex, List<ViewMemberRespDTO> members) = _managerRepository.ViewMember(pageIndex, 30, isLock, DateTime.Now);

            if (ex == null && members == null)
            {
                _log.Info($"ViewMember: 目前沒有資料.");
                return Ok("0");
            }

            if (ex != null && members == null)
            {
                _log.Warn($"ViewMember error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, members));
        }

        // 檢視會員
        [HttpGet]
        [Route("GetMember")]
        public IHttpActionResult GetMember([FromUri] int id)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 執行SQL
            (Exception ex, Members member) = _managerRepository.GetMember(id);

            if (ex != null || member == null)
            {
                _log.Warn($"GetMember error: {ex}, memId: {id}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, member));
        }

        // 修改會員封鎖狀態
        [HttpPut]
        [Route("EditMemberStatus")]
        public IHttpActionResult EditMemberStatus([FromUri] int id, [FromUri] bool isUnLock)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有修改會員封鎖狀態的權限
            if ((sessionData.Level & EnumPermissions.EditMemberStatus) != EnumPermissions.EditMemberStatus)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無修改會員狀態權限");
                return Ok("0");
            }

            if (id == 0) return Ok("0");

            if (isUnLock)
            {
                // 執行SQL
                (Exception ex, bool result) = _managerRepository.EditMemberUnbanData(id, DateTime.Now);

                if (ex != null || !result)
                {
                    _log.Warn($"EditMaganer SQL error: {ex}, memId: {id}, isUnLock: {isUnLock}");
                    return Ok("0");
                }
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
        }

        // 刪除檢舉
        [HttpDelete]
        [Route("DelReport")]
        public IHttpActionResult DelReport([FromUri] int id, [FromUri] bool isDel)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 檢查是否有刪除檢舉的權限
            if ((sessionData.Level & EnumPermissions.DelReport) != EnumPermissions.DelReport)
            {
                _log.Info($"Manager ID:{sessionData.Id} 無刪除檢舉功能權限");
                return Ok("0");
            }
            if (id == 0) return Ok("0");

            // 新增現在日期
            DateTime dateTimeNow = DateTime.Now;
            // 執行SQL
            (Exception ex, int result) = _managerRepository.DelReport(id, isDel, dateTimeNow);

            if (ex != null && result == 0)
            {
                _log.Warn($"DelReport error: {ex}, id: {id}, isDel: {isDel}");
                return Ok("0");
            }

            if (result == -1)
            {
                _log.Info($"DelReport: 已經處理 ID：{id}");
                return Ok("0");
            }

            if (result == 1) // 回傳1，刪除檢舉內容檔案
            {
                // 執行刪除整個資料夾
                (Exception exDelFolder, bool folderResult) = _txtRepository.DelFolder(Convert.ToString(id), true);

                if (exDelFolder != null || !folderResult)
                {
                    _log.Warn($"DelFolder error: {exDelFolder}, folderName: {id}");
                    return Ok("0");
                }
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, new { Status = true }));
        }

        // 檢舉列表
        [HttpGet]
        [Route("ViewReport")]
        public IHttpActionResult ViewReport([FromUri] int pageIndex, [FromUri] bool isProcessed)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            if (pageIndex < 1) return Ok("0");

            // 執行SQL
            (Exception ex, List<ViewReportRespDTO> viewReports) = _managerRepository.ViewReport(pageIndex, 30, isProcessed);

            if (ex != null || viewReports == null)
            {
                _log.Warn($"ViewReports error: {ex}");
                return Ok("0");
            }

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, viewReports));
        }

        // 單一檢舉頁面
        [HttpGet]
        [Route("GetReport")]
        public IHttpActionResult GetReport([FromUri] int id)
        {
            // 從HttpRequest中取得SessionData
            if (!Request.Properties.TryGetValue("SessionData", out object sessionDataObj)) return Ok("0");

            SessionData sessionData = sessionDataObj as SessionData;

            // 執行SQL
            (Exception ex, Report report) = _managerRepository.GetReport(id);

            if (ex != null || report == null)
            {
                _log.Warn($"GetReport error: {ex}, id: {id}");
                return Ok("0");
            }

            // 執行檢視.txt檔
            (Exception txtEx, string content) = _txtRepository.GetTxt(Convert.ToString(id), Convert.ToString(id), true);

            if (txtEx != null || string.IsNullOrWhiteSpace(content))
            {
                _log.Warn($"GetTxt error: {txtEx}, folderName: {id}, txtName: {id}");
                return Ok("0");
            }

            Report getReport = new Report
            {
                Id = report.Id,
                ArtMsgId = report.ArtMsgId,
                Decide = report.Decide,
                Subject = report.Subject,
                IsProcessed = report.IsProcessed,
                Content = content
            };

            // 刷新Session的過期時間
            _sessionAuthUtil.ExpRefreshSessionData(sessionData.SessionId);
            // 返回SessionId
            return ResponseMessage(CreateSessionResponse(sessionData.SessionId, getReport));
        }
    }
}