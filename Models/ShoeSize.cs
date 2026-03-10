namespace ShoeStore.Models;

public class ShoeSize
{
    public int Id { get; set; }
    public int ShoeId { get; set; }
    public Shoe? Shoe { get; set; }
    public double Size { get; set; }      // e.g. 9, 9.5, 10
    public int Quantity { get; set; }
}
