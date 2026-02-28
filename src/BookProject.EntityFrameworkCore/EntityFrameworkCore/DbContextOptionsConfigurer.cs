using Microsoft.EntityFrameworkCore;

namespace BookProject.EntityFrameworkCore
{
    public static class DbContextOptionsConfigurer
    {
        public static void Configure(
            DbContextOptionsBuilder<BookProjectDbContext> dbContextOptions, 
            string connectionString
            )
        {
            /* This is the single point to configure DbContextOptions for BookProjectDbContext */
            dbContextOptions.UseSqlServer(connectionString);
        }
    }
}
