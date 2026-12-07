using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookShop.Models;
using OnlineBookShop.Models.Dtos;
using OnlineBookShop.Services;

namespace OnlineBookShop.Controllers.Api
{
    /// <summary>REST API за категории: /api/categories</summary>
    [ApiController]
    [Route("api/categories")]
    [Produces("application/json")]
    public class CategoriesApiController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesApiController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/categories
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories.Select(c => c.ToDto()).ToList());
        }

        // GET: api/categories/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category.ToDto());
        }

        // POST: api/categories
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CategoryRequestDto dto)
        {
            var category = new Category { CategoryName = dto.CategoryName };
            if (!await _categoryService.CreateAsync(category))
                return Conflict(new { error = "A category with this name already exists." });

            return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, category.ToDto());
        }

        // PUT: api/categories/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryRequestDto dto)
        {
            if (!await _categoryService.ExistsAsync(id)) return NotFound();

            var updated = await _categoryService.UpdateAsync(new Category { CategoryId = id, CategoryName = dto.CategoryName });
            if (!updated) return Conflict(new { error = "A category with this name already exists." });

            return NoContent();
        }

        // DELETE: api/categories/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!await _categoryService.ExistsAsync(id)) return NotFound();

            if (!await _categoryService.DeleteAsync(id))
                return Conflict(new { error = "The category still contains books and cannot be deleted." });

            return NoContent();
        }
    }
}
