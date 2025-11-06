using Autofac.Features.Indexed;
using Autofac.Integration.WebApi;
using Board.Ap.IApplibs;
using NLog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Board.Ap.Filter
{
    /// <summary>
    /// JwtAuthFilter 繼承 IAutofacActionFilter 供DI注入使用
    /// </summary>
    public class JwtAuthFilter : IAutofacActionFilter
    {
        // jwt
        private readonly IJwtAuthUtil _jwtAuthUtil;
        // 日誌紀錄
        private readonly Logger _log;

        public JwtAuthFilter(IJwtAuthUtil jwtAuthUtil, IIndex<string, Logger> loggerIndex)
        {
            _jwtAuthUtil = jwtAuthUtil;
            _log = loggerIndex["Members"];
        }

        /// <summary>
        /// 接收到Request，但還未進入Action的操作
        /// </summary>
        /// <param name="actionContext"></param>
        public Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            HttpRequestMessage request = actionContext.Request;

            // 有取到 JwtToken 後，判斷授權格式是否存在且正確
            if (request.Headers.Authorization == null || request.Headers.Authorization.Scheme != "Bearer")
            {
                actionContext.Response = CreateErrorResponse("false", "jwtToken 不存在 or scheme 不正確.");
                return Task.CompletedTask;
            }

            try
            {
                // 有 JwtToken 且授權格式正確時執行，用 try 包住，因為如果有篡改可能解密失敗
                // 解密後會回傳 Json 格式的物件 (即加密前的資料)
                Dictionary<string, object> jwtObject = _jwtAuthUtil.GetToken(request.Headers.Authorization.Parameter);
                DateTime dateTime = Convert.ToDateTime(jwtObject["exp"].ToString());

                // 檢查有效期限是否過期，如 JwtToken 過期，需導引重新登入
                if (dateTime < DateTime.Now)
                {
                    actionContext.Response = CreateErrorResponse("false", "JwtToken Expired");
                    return Task.CompletedTask;
                }

                // 將解密後的資料存放在 Request.Properties 中
                actionContext.Request.Properties["jwtObject"] = jwtObject;
            }
            catch (Exception ex)
            {
                actionContext.Response = CreateErrorResponse("JwtToken NotMatch", $"Token processing failed: {ex.Message}. Request URI: {request.RequestUri}");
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
        /// <returns></returns>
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