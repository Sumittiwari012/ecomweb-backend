using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ DTOs to avoid circular references
        public class PlaceOrderDto
        {
            public string Address { get; set; }
            public List<OrderItemDto> Items { get; set; }
        }

        public class OrderItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        // ✅ Response DTO (no circular references)
        public class OrderResponseDto
        {
            public int Id { get; set; }
            public DateTime OrderDate { get; set; }
            public string Status { get; set; }
            public string Address { get; set; }
            public List<OrderItemResponseDto> Items { get; set; }
        }

        public class OrderItemResponseDto
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductImage { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto orderDto)
        {
            try
            {
                if (orderDto == null || orderDto.Items == null || !orderDto.Items.Any())
                    return BadRequest("Invalid order data");

                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                // ✅ Step 1: Create the Order first
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    Status = "Placed",
                    Address = orderDto.Address
                };

                _context.Order.Add(order);
                await _context.SaveChangesAsync();

                // ✅ Step 2: Create OrderItems
                foreach (var item in orderDto.Items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };

                    _context.OrderItem.Add(orderItem);
                }

                await _context.SaveChangesAsync();

                // ✅ Step 3: Return DTO instead of entity (avoids circular reference)
                var createdOrder = await _context.Order
                    .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.Id == order.Id);

                var response = new OrderResponseDto
                {
                    Id = createdOrder.Id,
                    OrderDate = createdOrder.OrderDate,
                    Status = createdOrder.Status,
                    Address = createdOrder.Address,
                    Items = createdOrder.Items.Select(i => new OrderItemResponseDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.Name,
                        ProductImage = i.Product?.Image,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                };

                return Ok(response);
            }
            catch 
            {
                throw;
            }
        }

        [HttpGet("GetMyOrders")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var orders = await _context.Order
                    .Where(o => o.UserId == userId)
                    .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                // ✅ Convert to DTO to avoid circular references
                var response = orders.Select(o => new OrderResponseDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    Address = o.Address,
                    Items = o.Items.Select(i => new OrderItemResponseDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.Name,
                        ProductImage = i.Product?.Image,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Failed to fetch orders", error = ex.Message });
            }
        }
    }
}