using Abp.AspNetCore.Mvc.Controllers;

namespace BookProject.Web.Controllers
{
    public abstract class BookProjectControllerBase: AbpController
    {
        protected BookProjectControllerBase()
        {
            LocalizationSourceName = BookProjectConsts.LocalizationSourceName;
        }
    }
}