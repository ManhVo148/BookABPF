using BookProject.Configuration;
using BookProject.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BookProject.EntityFrameworkCore
{
    /* This class is needed to run EF Core PMC commands. Not used anywhere else */
    public class BookProjectDbContextFactory : IDesignTimeDbContextFactory<BookProjectDbContext>
    {
        public BookProjectDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<BookProjectDbContext>();
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

            DbContextOptionsConfigurer.Configure(
                builder,
                configuration.GetConnectionString(BookProjectConsts.ConnectionStringName)
            );

            return new BookProjectDbContext(builder.Options);
        }
    }
}