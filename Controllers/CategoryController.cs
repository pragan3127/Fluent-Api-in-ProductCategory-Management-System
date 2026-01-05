using Microsoft.AspNetCore.Mvc;
using ProductCategoryManagementSystem.Helper;
using ProductCategoryManagementSystem.Models;
using ProductCategoryManagementSystem.Repository.CategoryRepository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductCategoryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryRepo repo;
        public CategoryController(CategoryRepo repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]
        public async Task <IActionResult> AddCategory(string catName)
        {
            Category cat = new Category()
            {
                Cat_Name= catName
            };
          Category res = await repo.AddCategoryAsync(cat);
           if(res != null)
            {
                return Ok(ApiResponse<Category>.Success("Category Successfully Added.", res));
            }
            return BadRequest(ApiResponse<string>.Failure("Failed to Add Category"));

        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories()
        {
            IEnumerable<Category> categories = await repo.GetAllCategoriesAsync();

            if (categories != null && categories.Count()>0)
            {
                return Ok(ApiResponse<IEnumerable<Category>>.Success("All Categories Successfully Fetched...", categories));
            }
            return NotFound(ApiResponse<string>.Failure("Unable to Fetch All Categories..."));
        }

        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var res = await this.repo.GetCategoryByIdAsync(id);
            if(res != null  )
            {
                return Ok(ApiResponse<Category>.Success("Category Fetched By Id Successfully..", res));
            }
            return NotFound(ApiResponse<string>.Failure("Unable to fetch Category By Id "));
            
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            bool isDeleted = await this.repo.RemoveCategoryAsync(id);

            return isDeleted ? Ok(ApiResponse<int>.Success("Category Deleted Successfully.", id))
                : BadRequest(ApiResponse<string>.Failure("Category Failed to Deleted"));
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateCategory(int id,string catName)
        {
            Category update = new Category()
            {
                Cat_Id= id,
                Cat_Name= catName
            };
            var res = await  this.repo.UpdateCategoryAsync(id, update);
             return res != null ? Ok(ApiResponse<Category>.Success("Category Successfully Updated..", res)) :
                NotFound("Category Not Updated..");
        }
    }
}
