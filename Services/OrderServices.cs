using Fullstack_Devs.Models;

namespace Fullstack_Devs.Services
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        List<Order> GetAll();
    }

    public interface ICacheService
    {
        void RecordLog(string message);
        int GetTotalRequests();
    }

    public class OrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();
        public void AddOrder(Order order) => _orders.Add(order);
        public List<Order> GetAll() => _orders;
    }

    public class CacheService : ICacheService
    {
        private int _requestCount = 0;
        public void RecordLog(string message) => Console.WriteLine(message);
        public int GetTotalRequests() => ++_requestCount;
    }
}