using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProductCategoryManagementSystem.Data;
using ProductCategoryManagementSystem.Helper;
using ProductCategoryManagementSystem.Models;

namespace ProductCategoryManagementSystem.Repository.ProductRepository
{
    public class ProductRepo
    {
        private readonly ProductCategoryDbContext db;

        public ProductRepo(ProductCategoryDbContext db)
        {
            this.db = db;
        }


        public async Task<Product> AddProductAsync(Product product)
        {
          Product pro = await this.db.Products.FirstOrDefaultAsync(ob => ob.Prod_Name == product.Prod_Name);
            if(pro != null)
            {
                return null;
            }

           EntityEntry<Product> res  = await this.db.Products.AddAsync(product);
            await this.db.SaveChangesAsync();
            return res.Entity;
        }


        public async Task<Product> UpdateProductAsync(int id, Product product)
        {
            Product exist =await this.db.Products.FirstOrDefaultAsync(ob => ob.Prod_Id == id);
            if (exist != null) 
            {
                exist.Prod_Name = product.Prod_Name;
                exist.Prod_Price = product.Prod_Price;
                exist.ImagePath = product.ImagePath;
                exist.Cat_ID = product.Cat_ID;
                await this.db.SaveChangesAsync();
                return exist;
            }
            return null;

        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
          return  await this.db.Products.Include(p => p.Category).ToListAsync();
           
        }

        public async Task<Product?> GetProductById(int id) 
        {
           Product p=  await this.db.Products.Include(p => p.Category).FirstOrDefaultAsync(ob=>ob.Prod_Id== id);
            return p;

        }

        public async Task<bool> DeleteProductAsync(int id)
        {
           Product? p =await this.db.Products.FirstOrDefaultAsync(ob => ob.Prod_Id == id);

            if(p != null)
            {
                ImageHelper.DeleteImage(p.ImagePath);
                this.db.Products.Remove(p);
                await this.db.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
