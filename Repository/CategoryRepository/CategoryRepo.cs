using Microsoft.EntityFrameworkCore;
using ProductCategoryManagementSystem.Data;
using ProductCategoryManagementSystem.Models;

namespace ProductCategoryManagementSystem.Repository.CategoryRepository
{
    
    public class CategoryRepo
    {

        private readonly ProductCategoryDbContext db;
        public CategoryRepo(ProductCategoryDbContext db)
        {
            this.db = db;
        }

        public async Task<Category> AddCategoryAsync(Category cat)
        {
            var exist = await this.db.TblCategory.FirstOrDefaultAsync(c => c.Cat_Name == cat.Cat_Name);
            if (exist == null)
            {
                var result = await this.db.TblCategory.AddAsync(cat);
                await this.db.SaveChangesAsync();
                return result.Entity;
            }
            return null;
        }

        public async Task<bool> RemoveCategoryAsync(int id)
        {
           var exist= await this.db.TblCategory.FirstOrDefaultAsync(c => c.Cat_Id.Equals(id));
            if(exist != null)
            {
                this.db.TblCategory.Remove(exist);
                await this.db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
           return await this.db.TblCategory.ToListAsync();
            
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            return await this.db.TblCategory.FirstOrDefaultAsync(ob => ob.Cat_Id == id);
        }

        public async Task<Category> UpdateCategoryAsync(int id, Category cat)
        {
          var exist= await this.db.TblCategory.FirstOrDefaultAsync(e => e.Cat_Id == cat.Cat_Id);
            if(exist != null)
            {
                exist.Cat_Name=cat.Cat_Name;
                this.db.TblCategory.Update(exist);
                await this.db.SaveChangesAsync();
                return exist;
            }
            return null;
        }


    }
}
