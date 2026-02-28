using Abp.Modules;
using Abp.Reflection.Extensions;
using BookProject.Localization;

namespace BookProject
{
    public class BookProjectCoreModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Auditing.IsEnabledForAnonymousUsers = true;

            BookProjectLocalizationConfigurer.Configure(Configuration.Localization);
            
            Configuration.Settings.SettingEncryptionConfiguration.DefaultPassPhrase = BookProjectConsts.DefaultPassPhrase;
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BookProjectCoreModule).GetAssembly());
        }
    }
}