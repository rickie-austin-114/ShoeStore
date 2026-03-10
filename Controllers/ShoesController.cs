using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;

namespace ShoeStore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShoesController(ShoeStoreContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shoe>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] string? brand,
        [FromQuery] decimal? maxPrice,
        [FromQuery] double? size)
    {
        var query = context.Shoes
            .Include(s => s.Category)
            .Include(s => s.Sizes)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(s => s.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(s => s.Brand.ToLower() == brand.ToLower());

        if (maxPrice.HasValue)
            query = query.Where(s => s.Price <= maxPrice.Value);

        if (size.HasValue)
            query = query.Where(s => s.Sizes.Any(sz => sz.Size == size.Value && sz.Quantity > 0));

        return await query.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Shoe>> Get(int id)
    {
        var shoe = await context.Shoes
            .Include(s => s.Category)
            .Include(s => s.Sizes)
            .FirstOrDefaultAsync(s => s.Id == id);

        return shoe is null ? NotFound() : Ok(shoe);
    }

    [HttpPost]
    public async Task<ActionResult<Shoe>> Create(Shoe shoe)
    {
        context.Shoes.Add(shoe);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = shoe.Id }, shoe);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Shoe shoe)
    {
        if (id != shoe.Id) return BadRequest();
        context.Entry(shoe).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] int stock)
    {
        var shoe = await context.Shoes.FindAsync(id);
        if (shoe is null) return NotFound();
        shoe.Stock = stock;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var shoe = await context.Shoes.FindAsync(id);
        if (shoe is null) return NotFound();
        context.Shoes.Remove(shoe);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
