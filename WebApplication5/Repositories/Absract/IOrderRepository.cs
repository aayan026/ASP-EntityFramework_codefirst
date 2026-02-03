using WebApplication5.Entities;

namespace WebApplication5.Repositories.Absract
{
    public interface IOrderRepository : IRepository<Order> 
    {
        Task<List<Order>> GetAllOrdersWithProduct();
        Task<Order> GetOrderByIdWithProducts(int id);
    }
}
