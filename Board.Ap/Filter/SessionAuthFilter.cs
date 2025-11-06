using Autofac.Features.Indexed;
using Autofac.Integration.WebApi;
using Board.Ap.IApplibs;
using Board.Domain.Models;
using NLog;
using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Board.Ap.Filter
{
    /// <summary>
    /// SessionAuthFilter 繼承 IAutofacActionFilter 供DI注入使用
    /// </summary>
    public class SessionAuthFilter : IAutofacActionFilter
    {
        // SessionAuthUtil
        private readonly ISessionAuthUtil _sessionAuthUtil;
        // 日誌紀錄
        private readonly Logger _log;

        public SessionAuthFilter(ISessionAuthUtil sessionAuthUtil, IIndex<string, Logger> loggerIndex)
        {
            _sessionAuthUtil = sessionAuthUtil;
            _log = loggerIndex["Managers"];
        }

        /// <summary>
        /// 接收到Request，但還未進入Action的操作
        /// </summary>
        /// <param name="actionContext"></param>
        public Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {

            HttpRequestMessage request = actionContext.Request;

            if (request.Headers.Authorization == null)
            {
                actionContext.Response = CreateErrorResponse("false", "SessionId 不存在.");
                return Task.CompletedTask;
            }

            try
            {
                string sessionId = request.Headers.Authorization.Parameter;

                if (!_sessionAuthUtil.IsValidSession(sessionId))
                {
                    // 如果SessionId無效或已過期
                    actionContext.Response = CreateErrorResponse("false", "Invalid or Expired SessionId");
                    return Task.CompletedTask;
                }

                SessionData sessionData = _sessionAuthUtil.GetSessionData(sessionId);

                // 將SessionData存儲在Request.Properties中讓Controller使用
                actionContext.Request.Properties["SessionData"] = sessionData;
            }
            catch (Exception ex)
            {
                actionContext.Response = CreateErrorResponse("SessionId NotMatch", $"Session processing failed: {ex.Message}. Request URI: {request.RequestUri}");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Action結束，但在Response之前的操作
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// 集中管理錯誤訊息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="logErrorMessage"></param>
        private HttpResponseMessage CreateErrorResponse(string message, string logErrorMessage)
        {
            _log.Debug(logErrorMessage);  // 日誌紀錄

            // 不修改 StatusCode 預設 200，將請求失敗搭配 Status: false 供前端判斷
            return new HttpResponseMessage()
            {
                ReasonPhrase = message,
                Content = new StringContent("{\"Status\":false}", Encoding.UTF8, "application/json")
            };
        }
    }
}
