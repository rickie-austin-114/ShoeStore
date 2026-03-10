namespace ShoeStore.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ShoeId { get; set; }
    public Shoe? Shoe { get; set; }

    public double Size { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
