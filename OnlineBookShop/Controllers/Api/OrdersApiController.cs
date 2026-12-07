using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookShop.Models;
using OnlineBookShop.Models.Dtos;
using OnlineBookShop.Services;

namespace OnlineBookShop.Controllers.Api
{
    /// <summary>REST API за поръчки: /api/orders</summary>
    [ApiController]
    [Route("api/orders")]
    [Produces("application/json")]
    public class OrdersApiController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IBookService _bookService;

        public OrdersApiController(IOrderService orderService, IBookService bookService)
        {
            _orderService = orderService;
            _bookService = bookService;
        }

        // GET: api/orders  (само Admin)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders.Select(o => o.ToDto()).ToList());
        }

        // GET: api/orders/5  (само Admin)
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order.ToDto());
        }

        // POST: api/orders
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto)
        {
            // Цената се взима от базата, а НЕ от клиента – така никой не може да подмени цената
            var items = new List<OrderItem>();
            foreach (var group in dto.Items.GroupBy(i => i.BookId))
            {
                var book = await _bookService.GetByIdAsync(group.Key);
                if (book == null)
                    return BadRequest(new { error = $"Book with id {group.Key} does not exist." });

                items.Add(new OrderItem
                {
                    BookId = book.BookId,
                    Quantity = group.Sum(i => i.Quantity),
                    UnitPrice = book.Price
                });
            }

            var success = await _orderService.CreateOrderAsync(dto.FirstName, dto.LastName, dto.Email, dto.Phone, items);
            if (!success)
                return BadRequest(new { error = "Order could not be created. Some books might be out of stock." });

            return StatusCode(StatusCodes.Status201Created, new { message = "Order created and pending approval." });
        }

        // PUT: api/orders/5/approve  (само Admin)
        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            if (!await _orderService.ApproveOrderAsync(id)) return NotFound();
            return NoContent();
        }

        // PUT: api/orders/5/reject  (само Admin)
        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectOrder(int id)
        {
            if (!await _orderService.RejectOrderAsync(id))
                return BadRequest(new { error = "Order not found or already rejected." });
            return NoContent();
        }
    }
}
