using Lesson9_Online_Store_DataAccess.Repositories.Concrete;
using Microsoft.EntityFrameworkCore;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;

namespace WebApplication5.Repositories.Concretes
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        private readonly AppDbContext dbContext;
        public OrderRepository(AppDbContext appDbContext) : base(appDbContext)
        {
        }
        public async Task<List<Order>> GetAllOrdersWithProduct() => await dbContext.Orders.Include(x => x.Products).ToListAsync();

        public async Task<Order> GetOrderByIdWithProducts(int id)=>await dbContext.Orders.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id==id);
    }
}