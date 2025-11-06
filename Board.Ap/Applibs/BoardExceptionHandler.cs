using Autofac.Features.Indexed;
using NLog;
using System.Net.Http;
using System.Text;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;

namespace Board.Ap.Applibs
{
    public class BoardExceptionHandler : ExceptionHandler
    {
        // 日誌紀錄
        private readonly Logger _log;
        public BoardExceptionHandler(IIndex<string, Logger> loggerIndex)
        {
            _log = loggerIndex["Exception"];
        }

        public override void Handle(ExceptionHandlerContext context)
        {
            // 獲取發生異常的請求URI
            string requestUri = context.Request?.RequestUri.ToString() ?? "No URI available";
            // 獲取具體訊息
            string message = context.Exception.Message;
            // 獲取異常的StackTrace
            string stackTrace = context.Exception.StackTrace;

            // 構建包含錯誤訊息、StackTrace和請求URI的錯誤消息
            string errorMessage = $"An error occurred in the web application. ErrorMessage: {message}, StackTrace: {stackTrace}, URI: {requestUri}";

            // 記錄錯誤
            _log.Error(context.Exception, errorMessage);

            // 將請求失敗搭配 Status: "Error" 供前端判斷
            HttpResponseMessage response = new HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.InternalServerError,
                Content = new StringContent("{\"Status\": \"Error\"}", Encoding.UTF8, "application/json")
            };

            // 設置返回結果
            context.Result = new ResponseMessageResult(response);
        }
    }
}