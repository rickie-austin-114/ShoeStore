using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;

namespace ShoeStore.Services;

public record PlaceOrderRequest(
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    List<OrderLineRequest> Lines
);

public record OrderLineRequest(int ShoeId, double Size, int Quantity);

public record OrderResult(bool Success, Order? Order = null, string? Error = null);

public class OrderService(ShoeStoreContext context)
{
    public async Task<OrderResult> PlaceOrderAsync(PlaceOrderRequest request)
    {
        var order = new Order
        {
            CustomerName    = request.CustomerName,
            CustomerEmail   = request.CustomerEmail,
            ShippingAddress = request.ShippingAddress,
        };

        foreach (var line in request.Lines)
        {
            var shoe = await context.Shoes
                .Include(s => s.Sizes)
                .FirstOrDefaultAsync(s => s.Id == line.ShoeId);

            if (shoe is null)
                return new OrderResult(false, Error: $"Shoe {line.ShoeId} not found.");

            var sizeRecord = shoe.Sizes.FirstOrDefault(s => s.Size == line.Size);
            if (sizeRecord is null || sizeRecord.Quantity < line.Quantity)
                return new OrderResult(false, Error:
                    $"Insufficient stock for shoe '{shoe.Name}' in size {line.Size}.");

            sizeRecord.Quantity -= line.Quantity;
            shoe.Stock          -= line.Quantity;

            order.Items.Add(new OrderItem
            {
                ShoeId    = line.ShoeId,
                Size      = line.Size,
                Quantity  = line.Quantity,
                UnitPrice = shoe.Price,
            });
        }

        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return new OrderResult(true, Order: order);
    }
}
