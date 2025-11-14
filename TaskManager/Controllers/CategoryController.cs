using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/category
        [HttpGet]
        public ActionResult<List<Category>> GetCategories()
        {
            var categories = _categoryService.GetCategories();
            return Ok(categories);
        }

        // GET: api/category/5
        [HttpGet("{id}")]
        public ActionResult<Category> GetCategoryById(int id)
        {
            var category = _categoryService.GetCategoryById(id);

            if (category == null)
                return NotFound($"Category with ID {id} not found");

            return Ok(category);
        }

        // POST: api/category
        [HttpPost]
        public ActionResult AddCategory([FromBody] Category category)
        {
            _categoryService.AddCategory(category);
            return Ok($"Category '{category.Name}' added");
        }

        // PUT: api/category
        [HttpPut]
        public ActionResult UpdateCategory([FromBody] Category category)
        {
            var existing = _categoryService.GetCategoryById(category.Id);

            if (existing == null)
                return NotFound($"Category with ID {category.Id} not found");

            _categoryService.UpdateCategory(category);
            return Ok($"Category '{category.Name}' updated");
        }

        // DELETE: api/category/5
        [HttpDelete("{id}")]
        public ActionResult DeleteCategory(int id)
        {
            var existing = _categoryService.GetCategoryById(id);

            if (existing == null)
                return NotFound($"Category with ID {id} not found");

            _categoryService.DeleteCategory(id);
            return Ok($"Category with ID {id} deleted");
        }
    }
}
