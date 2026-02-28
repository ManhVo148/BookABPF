using Abp.AspNetCore.Mvc.Views;

namespace BookProject.Web.Views
{
    public abstract class BookProjectRazorPage<TModel> : AbpRazorPage<TModel>
    {
        protected BookProjectRazorPage()
        {
            LocalizationSourceName = BookProjectConsts.LocalizationSourceName;
        }
    }
}
