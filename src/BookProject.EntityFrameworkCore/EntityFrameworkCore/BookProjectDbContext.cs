using Abp.Domain.Entities;
using Abp.EntityFrameworkCore;
using BookProject.Model;
 
using Microsoft.EntityFrameworkCore;

namespace BookProject.EntityFrameworkCore
{

    public class BookProjectDbContext : AbpDbContext
    {
        //Add DbSet properties for your entities...
        public virtual DbSet<Book> books { get; set; }
        public virtual DbSet<Category> categories { get; set; }
        public virtual DbSet<Author> authors { get; set; }
        public virtual DbSet<Loan> loans { get; set; }
        public virtual DbSet<Member> members { get; set; }
        public virtual DbSet<MemberRole> memberRoles { get; set; }
        public virtual DbSet<Publisher> publishers { get; set; }
        public virtual DbSet<LogActionBook> LogActionBooks { get; set; }

        public BookProjectDbContext(DbContextOptions<BookProjectDbContext> options) 
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasKey(e => e.BookID); 

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorID);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryID);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Publisher)
                .WithMany(p => p.Books)
                .HasForeignKey(b => b.PublisherID);
 
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookID);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberID);

            modelBuilder.Entity<Member>()
                .HasOne(m => m.MemberRole)
                .WithMany(mr => mr.Members)
                .HasForeignKey(m => m.MemberRoleID);

        }
    }
}
