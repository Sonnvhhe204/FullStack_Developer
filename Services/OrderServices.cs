using Fullstack_Devs.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fullstack_Devs.Services
{
    public class OrderServices : Controller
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
    }
}
