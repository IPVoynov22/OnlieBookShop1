using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Controllers.Api;
using OnlineBookShop.Models.Dtos;
using OnlineBookShop.Services;
using Xunit;

namespace OnlineBookShop.Tests
{
    public class BooksApiControllerTests
    {
        [Fact]
        public async Task GetBook_WithNonExistingId_ReturnsNotFound()
        {
            using var context = TestHelpers.CreateContext();
            var controller = new BooksApiController(new BookService(context), new CategoryService(context));

            var response = await controller.GetBook(999);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task CreateBook_WithNonExistingCategory_ReturnsBadRequestAndDoesNotSave()
        {
            using var context = TestHelpers.CreateContext();
            var controller = new BooksApiController(new BookService(context), new CategoryService(context));
            var dto = new BookRequestDto
            {
                Title = "Clean Code",
                Author = "Robert Martin",
                Price = 30m,
                StockQuantity = 5,
                CategoryId = 42
            };

            var response = await controller.CreateBook(dto);

            Assert.IsType<BadRequestObjectResult>(response.Result);
            Assert.Empty(await context.Books.ToListAsync());
        }
    }
}
