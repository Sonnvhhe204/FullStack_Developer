using Fullstack_Devs.Models;
using Microsoft.AspNetCore.Mvc;
using Fullstack_Devs.Services;

namespace Fullstack_Devs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _repository;
        private readonly ICacheService _cache;

        public OrderController(IOrderRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        [HttpPost]
        public IActionResult CreateOrder(string name, decimal price)
        {
            var count = _cache.GetTotalRequests(); // Singleton tăng lên mỗi lần gọi
            _repository.AddOrder(new Order { Id = count, ProductName = name, Price = price });

            return Ok(new
            {
                Message = "Đã tạo đơn hàng thành công!",
                TotalSystemRequests = count,
                CurrentOrderCountInRequest = _repository.GetAll().Count
            });
        }
    }
}
