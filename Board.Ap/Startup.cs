using Autofac;
using Autofac.Integration.WebApi;
using Board.Ap.Applibs;
using Board.Ap.IApplibs;
using Microsoft.Owin;
using Owin;
using System.Web.Http;

[assembly: OwinStartup(typeof(Board.Ap.Startup))]

namespace Board.Ap
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // 如需如何設定應用程式的詳細資訊，請瀏覽 https:// go.microsoft.com/fwlink/?LinkID=316888
            // Configure Web API for self-host. 
            HttpConfiguration httpConfig = new HttpConfiguration();

            // Web API 路由
            httpConfig.MapHttpAttributeRoutes();

            httpConfig.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // API DI設定
            IContainer container = AutofacConfig.Register(httpConfig);
            httpConfig.DependencyResolver = new AutofacWebApiDependencyResolver(container);

            // 啟用BulkRequestHandler計時器
            if (container.TryResolve(out IBulkRequestHandler bulkRequestHandler)) bulkRequestHandler.StartProcessing();

            // 啟用AutoJudgmentHandler計時器
            if (container.TryResolve(out IAutoJudgmentHandler autoJudgmentHandler)) autoJudgmentHandler.StartProcessing();

            app.UseWebApi(httpConfig);
        }
    }
}
