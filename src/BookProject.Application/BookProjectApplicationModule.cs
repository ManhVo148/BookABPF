using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace BookProject
{
    [DependsOn(
        typeof(BookProjectCoreModule), 
        typeof(AbpAutoMapperModule))]
    public class BookProjectApplicationModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BookProjectApplicationModule).GetAssembly());
        }
    }
}