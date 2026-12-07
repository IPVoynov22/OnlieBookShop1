using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookShop.Models;
using OnlineBookShop.Models.Dtos;
using OnlineBookShop.Services;

namespace OnlineBookShop.Controllers.Api
{
    /// <summary>REST API за книги: /api/books</summary>
    [ApiController]
    [Route("api/books")]
    [Produces("application/json")]
    public class BooksApiController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;

        public BooksApiController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        // GET: api/books?search=c%23&category=Fiction&page=1&pageSize=8
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<BookDto>>> GetBooks(
            [FromQuery] string? search,
            [FromQuery] string? category,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 8)
        {
            if (page < 1) page = 1;
            pageSize = Math.Clamp(pageSize, 1, 50);

            var (books, totalPages) = await _bookService.GetBooksPagedAsync(search, category, page, pageSize);
            return Ok(new PagedResultDto<BookDto>(books.Select(b => b.ToDto()).ToList(), page, pageSize, totalPages));
        }

        // GET: api/books/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book.ToDto());
        }

        // POST: api/books
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BookDto>> CreateBook([FromBody] BookRequestDto dto)
        {
            if (!await _categoryService.ExistsAsync(dto.CategoryId))
                return BadRequest(new { error = "Category does not exist." });

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            await _bookService.CreateAsync(book);
            var created = await _bookService.GetByIdAsync(book.BookId);
            return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, (created ?? book).ToDto());
        }

        // PUT: api/books/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookRequestDto dto)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            if (!await _categoryService.ExistsAsync(dto.CategoryId))
                return BadRequest(new { error = "Category does not exist." });

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Price = dto.Price;
            book.StockQuantity = dto.StockQuantity;
            book.CategoryId = dto.CategoryId;

            await _bookService.UpdateAsync(book);
            return NoContent();
        }

        // DELETE: api/books/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            await _bookService.DeleteAsync(id);
            return NoContent();
        }
    }
}
