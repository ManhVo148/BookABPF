using System;
using System.Threading.Tasks;
using Abp.TestBase;
using BookProject.EntityFrameworkCore;
using BookProject.Tests.TestDatas;

namespace BookProject.Tests
{
    public class BookProjectTestBase : AbpIntegratedTestBase<BookProjectTestModule>
    {
        public BookProjectTestBase()
        {
            UsingDbContext(context => new TestDataBuilder(context).Build());
        }

        protected virtual void UsingDbContext(Action<BookProjectDbContext> action)
        {
            using (var context = LocalIocManager.Resolve<BookProjectDbContext>())
            {
                action(context);
                context.SaveChanges();
            }
        }

        protected virtual T UsingDbContext<T>(Func<BookProjectDbContext, T> func)
        {
            T result;

            using (var context = LocalIocManager.Resolve<BookProjectDbContext>())
            {
                result = func(context);
                context.SaveChanges();
            }

            return result;
        }

        protected virtual async Task UsingDbContextAsync(Func<BookProjectDbContext, Task> action)
        {
            using (var context = LocalIocManager.Resolve<BookProjectDbContext>())
            {
                await action(context);
                await context.SaveChangesAsync(true);
            }
        }

        protected virtual async Task<T> UsingDbContextAsync<T>(Func<BookProjectDbContext, Task<T>> func)
        {
            T result;

            using (var context = LocalIocManager.Resolve<BookProjectDbContext>())
            {
                result = await func(context);
                context.SaveChanges();
            }

            return result;
        }
    }
}
