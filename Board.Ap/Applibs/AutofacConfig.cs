using Autofac;
using Autofac.Integration.WebApi;
using Board.Ap.Controllers;
using Board.Ap.Filter;
using Board.Ap.IApplibs;
using Board.Domain.Helper;
using Board.Domain.Models;
using Board.Domain.Models.DTO;
using Board.Domain.Repository.SQL;
using Board.Domain.Repository.TxtFile;
using Board.Persistent.SQL;
using Board.Persistent.TxtFile;
using NLog;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace Board.Ap.Applibs
{
    internal class AutofacConfig
    {
        public static IContainer Register(HttpConfiguration httpConfig)
        {
            ConfigHelper _config = new ConfigHelper();
            ContainerBuilder builder = new ContainerBuilder();
            Assembly asm = Assembly.GetExecutingAssembly();

            // NLog
            builder.RegisterInstance(LogManager.GetLogger("NLogMembers")).Keyed<Logger>("Members");
            builder.RegisterInstance(LogManager.GetLogger("NLogManagers")).Keyed<Logger>("Managers");
            builder.RegisterInstance(LogManager.GetLogger("NLogException")).Keyed<Logger>("Exception");

            // API 控制器
            builder.RegisterApiControllers(asm);

            // ConfigHelper
            builder.RegisterInstance(_config).SingleInstance();

            // Lz4CompressedHelper
            builder.RegisterType<Lz4CompressedHelper>().SingleInstance();

            // SessionAuthUtil
            builder.RegisterType<SessionAuthUtil>()
                   .As<ISessionAuthUtil>()   
                   .SingleInstance();

            // JwtAuthUtil
            builder.RegisterType<JwtAuthUtil>()
                   .WithParameter("secrekey", _config.Secrekey)
                   .As<IJwtAuthUtil>()
                   .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                   .SingleInstance();

            // SuperUserHelper
            builder.RegisterType<SuperUserHelper>()
               .WithParameter("account", _config.SuperUserAccount)
               .WithParameter("password", _config.SuperUserPassword)
               .SingleInstance();

            // JwtAuthFilter
            builder.RegisterType<JwtAuthFilter>()
                   .AsWebApiActionFilterFor<UserController>(c => c.Logout())
                   .AsWebApiActionFilterFor<UserController>(c => c.EditPwd(default(EditPwdReqDTO)))
                   .AsWebApiActionFilterFor<UserController>(c => c.GetUser())
                   .AsWebApiActionFilterFor<UserController>(c => c.EditUser(default(UserRespReqDTO)))
                   .AsWebApiActionFilterFor<ArticleController>();

            // SessionAuthFilter
            builder.RegisterType<SessionAuthFilter>()
                   .AsWebApiActionFilterFor<ManagerController>(c => c.Logout())
                   .AsWebApiActionFilterFor<ManagerController>(c => c.ViewManager(default(int)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.GetManager(default(int)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.AddManager(default(Manager)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.EditManager(default(Manager)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.DelManager(default(int)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.ViewMember(default(int), default(bool)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.GetMember(default(int)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.EditMemberStatus(default(int), default(bool)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.DelReport(default(int), default(bool)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.ViewReport(default(int), default(bool)))
                   .AsWebApiActionFilterFor<ManagerController>(c => c.GetReport(default(int)));

            // 將HttpConfiguration參數餵給AutofacFilter
            builder.RegisterWebApiFilterProvider(httpConfig);

            // UserRepository. SQL連線字串
            builder.RegisterType<UserRepository>()
                .WithParameter("connectionString", _config.DbConnString)
                .As<IUserRepository>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .SingleInstance();

            // ArticleRepository.SQL連線字串
            builder.RegisterType<ArticleRepository>()
                .WithParameter("connectionString", _config.DbConnString)
                .As<IArticleRepository>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .SingleInstance();

            // ManagerRepository.SQL連線字串
            builder.RegisterType<ManagerRepository>()
                .WithParameter("connectionString", _config.DbConnString)
                .As<IManagerRepository>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .SingleInstance();

            // TxtRepository. Txt存儲路徑
            builder.RegisterType<TxtRepository>()
                .WithParameter("filePath", _config.TxtFilePath)
                .WithParameter("reportFilePath", _config.ReportTxtFilePath)
                .As<ITxtRepository>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .SingleInstance();

            // BulkRequestHandler
            builder.RegisterType<BulkRequestHandler>()
                .As<IBulkRequestHandler>()
                .SingleInstance();

            // AutoJudgmentHandler
            builder.RegisterType<AutoJudgmentHandler>()
                .As<IAutoJudgmentHandler>()
                .SingleInstance();

            // BoardExceptionHandler
            builder.RegisterType<BoardExceptionHandler>()
                   .As<IExceptionHandler>()
                   .SingleInstance();
            
            IContainer container = builder.Build();

            return container;
        }
    }
}