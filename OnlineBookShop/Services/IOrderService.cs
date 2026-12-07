using OnlineBookShop.Models;

namespace OnlineBookShop.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(int id);
        Task<bool> CreateOrderAsync(string firstName, string lastName, string email, string phone, List<OrderItem> items);
        Task<bool> ApproveOrderAsync(int orderId);
        Task<bool> RejectOrderAsync(int orderId);
    }
}
