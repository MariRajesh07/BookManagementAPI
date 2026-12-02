using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BookManagementAPI.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;
        public BookRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Book>> GetBooksSortedByPublisherAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(x => x.Publisher)
                .ThenBy(x => x.AuthorLastName)
                .ThenBy(x => x.AuthorFirstName)
                .ThenBy(x => x.Title)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksSortedByAuthorAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(x => x.AuthorLastName)
                .ThenBy(x => x.AuthorFirstName)
                .ThenBy(x => x.Title)
                .ToListAsync();
        }
        public async Task<List<Book>> GetBooksSortedByPublisherFromProcAsync()
        {
            return await _context.Books
                .FromSqlRaw("EXEC dbo.sp_GetBooksByPublisher")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksSortedByAuthorFromProcAsync()
        {
            return await _context.Books
                .FromSqlRaw("EXEC dbo.sp_GetBooksByAuthor")
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<decimal> GetTotalPriceAsync()
        {
            return await _context.Books
                .Select(x => (decimal?)x.Price)
                .SumAsync() ?? 0m;
        }
        public async Task BulkInsertAsync(List<Book> books)
        {
            if (books == null || books.Count == 0)
                return;

            await _context.Books.AddRangeAsync(books);

            await _context.SaveChangesAsync();

            //Or We can also use SqlBulkCopy method for better performance with large datasets.
        }
        public async Task BulkInsertAsyncUsingSqlBulkCopy(List<Book> books)
        {
            if (books == null || books.Count == 0)
                return;

            var dataTable = new DataTable();

            dataTable.Columns.Add("Publisher", typeof(string));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("AuthorFirstName", typeof(string));
            dataTable.Columns.Add("AuthorLastName", typeof(string));
            dataTable.Columns.Add("Price", typeof(decimal));
            dataTable.Columns.Add("PublicationYear", typeof(int));
            dataTable.Columns.Add("PublisherLocation", typeof(string));
            dataTable.Columns.Add("Edition", typeof(string));

            foreach (var book in books)
            {
                dataTable.Rows.Add(
                    book.Publisher,
                    book.Title,
                    book.AuthorFirstName,
                    book.AuthorLastName,
                    book.Price,
                    book.PublicationYear,
                    (object?)book.PublisherLocation ?? DBNull.Value,
                    (object?)book.Edition ?? DBNull.Value
                );
            }

            var connection = (SqlConnection)_context.Database.GetDbConnection();

            var shouldCloseConnection = connection.State != ConnectionState.Open;

            try
            {
                if (shouldCloseConnection)
                    await connection.OpenAsync();

                using var transaction = connection.BeginTransaction();

                try
                {
                    using var bulkCopy = new SqlBulkCopy(
                        connection, SqlBulkCopyOptions.Default, transaction)
                    {
                        DestinationTableName = "dbo.Books",
                        BatchSize = dataTable.Rows.Count,
                        BulkCopyTimeout = 120
                    };

                    bulkCopy.ColumnMappings.Add("Publisher", "Publisher");
                    bulkCopy.ColumnMappings.Add("Title", "Title");
                    bulkCopy.ColumnMappings.Add("AuthorFirstName", "AuthorFirstName");
                    bulkCopy.ColumnMappings.Add("AuthorLastName", "AuthorLastName");
                    bulkCopy.ColumnMappings.Add("Price", "Price");
                    bulkCopy.ColumnMappings.Add("PublicationYear", "PublicationYear");
                    bulkCopy.ColumnMappings.Add("PublisherLocation", "PublisherLocation");
                    bulkCopy.ColumnMappings.Add("Edition", "Edition");

                    await bulkCopy.WriteToServerAsync(dataTable);

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            finally
            {
                if (shouldCloseConnection)
                    await connection.CloseAsync();
            }
        }
    }
}
