using laundrymanagement.Dto;
using laundrymanagement.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace laundrymanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public OrdersController(AppDbContext appDbContext)
        {

            _appDbContext = appDbContext;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateDto dto)
        {
            var customer = await _appDbContext.Customers.FindAsync(dto.CustomerId);
            if (customer == null) 
                return NotFound("customer not found ");
            var orderItems = new List<OrderItem>();
            decimal totalAamount = 0;
            foreach (var item in dto.Items)
            {
                var service = await _appDbContext.Services.FindAsync(item.ServiceId);
                if (service == null) return BadRequest("badrequest ");
                var orderItem = new OrderItem
                {

                    ServiceId = service.Id,
                    Quantity=item.Quantity
                };
                orderItems.Add(orderItem);
                totalAamount += service.Price * item.Quantity;

            }
            var order = new Order
            {
                CustomerId=customer.Id,
                OrderDate=DateTime.Now,
                OrderItems=orderItems,
            };
            _appDbContext.Orders.Add(order);
            await _appDbContext.SaveChangesAsync();
            var bill = new Bill
            {
                OrderId=order.Id,
                BillDate=DateTime.Now,
                TotalAmount=totalAamount
            };
            _appDbContext.Bills.Add(bill);
            await _appDbContext.SaveChangesAsync();
            var response = new BillDto
            {

                Orderid = order.Id,
                CustomerId = customer.Id,
                CustomerName = customer.Name,
                OrderDate = order.OrderDate,
                TotalAmount = totalAamount,
                Items = orderItems.Select(oi =>
                {
                    var service = _appDbContext.Services.Find(oi.ServiceId);
                    return new BillDto.OrderItemDetail
                    {
                        Servicename = service.ServiceName,
                        Quanity = oi.Quantity,
                        Price = service.Price,
                        SubTotal = service.Price * oi.Quantity
                    };
                }).ToList()
            };
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {

            var orders= await _appDbContext.Orders
                .Include(o=> o.Customer)
                .Include(o=>o.OrderItems)
                .ThenInclude(i=>i.Service)
                .ToListAsync();
            return Ok(orders);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {

            var order= await _appDbContext.Orders
                .Include(o=>o.Customer)
                .Include(o=>o.OrderItems)
                .ThenInclude(i=>i.Service)
                .FirstOrDefaultAsync(o=>o.Id == id);
            if (order == null)
                return NotFound("customer not found ");
            return Ok(order);
        }
        //update code 
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderDto dto)
        {
            var existingOrder=await _appDbContext.Orders.Include(o=>o.OrderItems).FirstOrDefaultAsync(o=>o.Id == id);
            if (existingOrder == null) return NotFound("order not found");
            existingOrder.OrderItems.Clear();
            decimal total = 0;
            foreach(var item in dto.OrderItems)
            {
                var service= await _appDbContext.Services.FindAsync(item.ServiceId);
                if (service == null) continue;
                var amount = service.Price * (decimal)item.Quantity;
                total += amount;
                existingOrder.OrderItems.Add(new OrderItem
                { 
                    ServiceId =service.Id,
                    Quantity=item.Quantity,
                    Amount=amount
                });
                total += amount;
                Order.to
                {
                    
                }

            }
        }


    }
}
