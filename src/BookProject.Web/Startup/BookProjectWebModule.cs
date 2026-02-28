using Abp.AspNetCore;
using Abp.AspNetCore.Configuration;
using Abp.Dependency;
using Abp.Modules;
using Abp.Reflection.Extensions;
using BookProject.Configuration;
using BookProject.EntityFrameworkCore;
using BookProject.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.Configuration;

namespace BookProject.Web.Startup
{
    [DependsOn(
        typeof(BookProjectApplicationModule), 
        typeof(BookProjectEntityFrameworkCoreModule), 
        typeof(AbpAspNetCoreModule))]
    public class BookProjectWebModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public BookProjectWebModule(IWebHostEnvironment env)
        {
            _appConfiguration = AppConfigurations.Get(env.ContentRootPath, env.EnvironmentName);
        }



        public override void PreInitialize()
        {
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(BookProjectConsts.ConnectionStringName);

            Configuration.Navigation.Providers.Add<BookProjectNavigationProvider>();

            Configuration.Modules.AbpAspNetCore()
                .CreateControllersForAppServices(
                    typeof(BookProjectApplicationModule).GetAssembly()
                );
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BookProjectWebModule).GetAssembly());

        }

        



        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(BookProjectWebModule).Assembly);
        }
    }
}
