using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;
using ShoeStore.Services;

namespace ShoeStore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(ShoeStoreContext context, OrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll() =>
        await context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Shoe)
            .ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> Get(int id)
    {
        var order = await context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Shoe)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> PlaceOrder(PlaceOrderRequest request)
    {
        var result = await orderService.PlaceOrderAsync(request);
        if (!result.Success)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(Get), new { id = result.Order!.Id }, result.Order);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status)
    {
        var order = await context.Orders.FindAsync(id);
        if (order is null) return NotFound();
        order.Status = status;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await context.Orders.FindAsync(id);
        if (order is null) return NotFound();
        if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
            return BadRequest("Cannot cancel a shipped or delivered order.");

        order.Status = OrderStatus.Cancelled;
        await context.SaveChangesAsync();
        return NoContent();
    }
}
