using BookManagementAPI.Models;
using BookManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet("get-books-sorted-by-publisher")]
        public async Task<IActionResult> GetBooksSortedByPublisherAsync()
        {
            var books = await _service.GetBooksSortedByPublisherAsync();

            return Ok(books);
        }
        [HttpGet("get-books-sorted-by-author")]
        public async Task<IActionResult> GetBooksSortedByAuthorAsync()
        {
            var books = await _service.GetBooksSortedByAuthorAsync();
            return Ok(books);
        }

        [HttpGet("publisher")]
        public async Task<IActionResult> GetBooksSortedByPublisherFromProcAsync()
        {
            var books = await _service.GetBooksSortedByPublisherFromProcAsync();

            return Ok(books);
        }
        [HttpGet("author")]
        public async Task<IActionResult> GetBooksSortedByAuthorFromProcAsync()
        {
            var books = await _service.GetBooksSortedByAuthorFromProcAsync();
            return Ok(books);
        }
        [HttpGet("total-price")]
        public async Task<IActionResult> GetTotalPrice()
        {
            var totalPrice = await _service.GetTotalPriceAsync();

            return Ok(new
            {
                TotalPrice = totalPrice
            });
        }
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkInsert(List<Book> books)
        {
            if (books == null || books.Count == 0)
                return BadRequest("Please provide at least one book.");

            await _service.BulkInsertAsync(books);

            return Ok(new
            {
                Message = "Books inserted successfully.",
                TotalInserted = books.Count
            });
        }
    }
}
