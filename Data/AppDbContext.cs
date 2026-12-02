using BookManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Publisher = "Mari Rajesh",
                    Title = "Clean Code",
                    AuthorFirstName = "Murugan",
                    AuthorLastName = "S",
                    Price = 550.00m,
                    PublicationYear = 2008,
                    PublisherLocation = "Upper Saddle River",
                    Edition = "1st"
                },
                new Book
                {
                    Id = 2,
                    Publisher = "Addison-Wesley",
                    Title = "The Clean Coder",
                    AuthorFirstName = "Robert",
                    AuthorLastName = "Martin",
                    Price = 450.00m,
                    PublicationYear = 2011,
                    PublisherLocation = "Boston",
                    Edition = "1st"
                },
                new Book
                {
                    Id = 3,
                    Publisher = "Pearson",
                    Title = "Introduction to Algorithms",
                    AuthorFirstName = "Thomas",
                    AuthorLastName = "Cormen",
                    Price = 750.00m,
                    PublicationYear = 2009,
                    PublisherLocation = "Cambridge",
                    Edition = "3rd"
                },
                new Book
                {
                    Id = 4,
                    Publisher = "Microsoft Press",
                    Title = "Code Complete",
                    AuthorFirstName = "Steve",
                    AuthorLastName = "McConnell",
                    Price = 650.00m,
                    PublicationYear = 2004,
                    PublisherLocation = "Redmond",
                    Edition = "2nd"
                },
                new Book
                {
                    Id = 5,
                    Publisher = "O'Reilly Media",
                    Title = "Design Patterns",
                    AuthorFirstName = "Erich",
                    AuthorLastName = "Gamma",
                    Price = 600.00m,
                    PublicationYear = 1994,
                    PublisherLocation = "Sebastopol",
                    Edition = "1st"
                }
            );
        }
    }
}
