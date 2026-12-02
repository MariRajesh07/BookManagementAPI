using BookManagementAPI.Models;

namespace BookManagementAPI.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetBooksSortedByPublisherAsync();
        Task<List<Book>> GetBooksSortedByAuthorAsync();
        Task<List<Book>> GetBooksSortedByPublisherFromProcAsync();
        Task<List<Book>> GetBooksSortedByAuthorFromProcAsync();
        Task<decimal> GetTotalPriceAsync();
        Task BulkInsertAsync(List<Book> books);
    }
}
