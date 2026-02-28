using Abp.EntityFrameworkCore;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace BookProject.EntityFrameworkCore
{
    [DependsOn(
        typeof(BookProjectCoreModule), 
        typeof(AbpEntityFrameworkCoreModule))]
    public class BookProjectEntityFrameworkCoreModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BookProjectEntityFrameworkCoreModule).GetAssembly());
        }
    }
}