using BookManagementAPI.Models;
using BookManagementAPI.Repositories;

namespace BookManagementAPI.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Book>> GetBooksSortedByPublisherAsync()
        {
            return _repository.GetBooksSortedByPublisherAsync();
        }
        public Task<List<Book>> GetBooksSortedByAuthorAsync()
        {
            return _repository.GetBooksSortedByAuthorAsync();
        }
        public Task<List<Book>> GetBooksSortedByPublisherFromProcAsync()
        {
            return _repository.GetBooksSortedByPublisherFromProcAsync();
        }
        public Task<List<Book>> GetBooksSortedByAuthorFromProcAsync()
        {
            return _repository.GetBooksSortedByAuthorFromProcAsync();
        }
        public Task<decimal> GetTotalPriceAsync()
        {
            return _repository.GetTotalPriceAsync();
        }
        public Task BulkInsertAsync(List<Book> books)
        {
            return _repository.BulkInsertAsync(books);
        }
    }
}
