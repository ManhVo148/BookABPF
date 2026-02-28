using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using BookProject.Web.Startup;
namespace BookProject.Web.Tests
{
    [DependsOn(
        typeof(BookProjectWebModule),
        typeof(AbpAspNetCoreTestBaseModule)
        )]
    public class BookProjectWebTestModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BookProjectWebTestModule).GetAssembly());
        }
    }
}