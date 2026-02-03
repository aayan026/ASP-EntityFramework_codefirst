using Lesson9_Online_Store_DataAccess.Repositories.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;

namespace WebApplication5.Repositories.Concretes
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext appDbContext) : base(appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<List<Product>> GetAllWithCategoryAsync()
        {
            return await _context.Products
                .Include(p => p.Category) 
                .ToListAsync(); 
        }
        public async Task<Product> GetProductByIdWithCategoryAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}