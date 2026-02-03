using Lesson9_Online_Store_DataAccess.Repositories.Concrete;
using Microsoft.EntityFrameworkCore;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;

namespace WebApplication5.Repositories.Concretes
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository 
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<List<Category>> GetAllWithProductsAsync()
        {
            return await _context.Categories
                .Include(p => p.Products)
                .ToListAsync();
        }
    }
}
