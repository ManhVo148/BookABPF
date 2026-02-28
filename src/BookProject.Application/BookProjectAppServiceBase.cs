using Abp.Application.Services;

namespace BookProject
{
    /// <summary>
    /// Derive your application services from this class.
    /// </summary>
    public abstract class BookProjectAppServiceBase : ApplicationService
    {
        protected BookProjectAppServiceBase()
        {
            LocalizationSourceName = BookProjectConsts.LocalizationSourceName;
        }
    }
}