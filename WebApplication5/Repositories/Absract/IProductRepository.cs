using WebApplication5.Entities;

namespace WebApplication5.Repositories.Absract
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> GetAllWithCategoryAsync();
        Task<Product> GetProductByIdWithCategoryAsync(int id);
    }
}
