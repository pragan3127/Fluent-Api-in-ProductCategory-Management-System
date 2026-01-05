using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCategoryManagementSystem.Data;
using ProductCategoryManagementSystem.Dto;
using ProductCategoryManagementSystem.Helper;
using ProductCategoryManagementSystem.Models;
using ProductCategoryManagementSystem.Repository.ProductRepository;

namespace ProductCategoryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepo repo;
        public ProductController(ProductRepo repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]

        public async Task<IActionResult> AddProduct([FromForm] ProductDto dto)
        {
            string name = ImageHelper.SaveImage(dto.Image);

            Product product = new Product()
            {
                Prod_Name = dto.Prod_Name,
                Prod_Price = dto.Prod_Price,
                Cat_ID = dto.Cat_ID,
                ImagePath = name

            };

            var res = await this.repo.AddProductAsync(product);
            return res != null ? Ok(ApiResponse<Product>.Success("Product Successfully Added", res)) :
                BadRequest(ApiResponse<string>.Failure("Product is already exist"));
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductDto dto)
        {
            string name = ImageHelper.SaveImage(dto.Image);
            Product pro = new Product()
            {
                Prod_Name = dto.Prod_Name,
                Prod_Price = dto.Prod_Price,
                Cat_ID = dto.Cat_ID,
                ImagePath = name
            };
            var res = await this.repo.UpdateProductAsync(id, pro);
            return (res != null)? Ok(ApiResponse<Product>.Success("Product Successfully Updated ", res)) :
                 NotFound("Unable To Update Product..");

        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            bool isDeleted = await this.repo.DeleteProductAsync(id);

            return isDeleted ? Ok(ApiResponse<int>.Success("Product Deleted Successfully.", id))
                : BadRequest(ApiResponse<string>.Failure("Product Failed to Deleted"));
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            IEnumerable<Product> product = await repo.GetAllProductsAsync();

            if (product != null && product.Count() > 0)
            {
                return Ok(ApiResponse<IEnumerable<Product>>.Success("All Products Successfully Fetched...", product));
            }
            return NotFound(ApiResponse<string>.Failure("Unable to Fetch All Products..."));
        }


        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var res = await this.repo.GetProductById(id);
            if (res != null)
            {
                return Ok(ApiResponse<Product>.Success("Product Found ",res));
            }
            return NotFound(ApiResponse<string>.Failure("Product not Found!!!"));
        }
    }
}
