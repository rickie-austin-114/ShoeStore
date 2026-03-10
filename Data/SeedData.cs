using ShoeStore.Models;

namespace ShoeStore.Data;

public static class SeedData
{
    public static void Initialize(ShoeStoreContext context)
    {
        if (context.Categories.Any()) return;

        var categories = new List<Category>
        {
            new() { Name = "Running",    Description = "High-performance running shoes" },
            new() { Name = "Casual",     Description = "Everyday lifestyle shoes" },
            new() { Name = "Basketball", Description = "Court-ready basketball shoes" },
            new() { Name = "Hiking",     Description = "Trail and outdoor footwear" },
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();

        var shoes = new List<Shoe>
        {
            new()
            {
                Name = "AirStride Pro",     Brand = "SwiftFoot",  Price = 129.99m, Stock = 50,
                Description = "Lightweight carbon-plate running shoe with responsive foam.",
                CategoryId = categories[0].Id,
                Sizes = Sizes(new[] { 7.0, 8.0, 9.0, 10.0, 11.0, 12.0 })
            },
            new()
            {
                Name = "CloudWalk X",       Brand = "SwiftFoot",  Price = 89.99m,  Stock = 80,
                Description = "All-day comfort with cloud-cushion technology.",
                CategoryId = categories[1].Id,
                Sizes = Sizes(new[] { 6.0, 7.0, 8.0, 9.0, 10.0, 11.0 })
            },
            new()
            {
                Name = "Court Dominator",   Brand = "SlamDunk",   Price = 149.99m, Stock = 30,
                Description = "Ankle-support basketball shoe with grip outsole.",
                CategoryId = categories[2].Id,
                Sizes = Sizes(new[] { 8.0, 9.0, 10.0, 11.0, 12.0, 13.0 })
            },
            new()
            {
                Name = "TrailBlaze GTX",    Brand = "PeakGear",   Price = 169.99m, Stock = 25,
                Description = "Waterproof GORE-TEX hiking boot with Vibram outsole.",
                CategoryId = categories[3].Id,
                Sizes = Sizes(new[] { 7.0, 8.0, 9.0, 10.0, 11.0 })
            },
            new()
            {
                Name = "SpeedRunner Elite", Brand = "SwiftFoot",  Price = 199.99m, Stock = 20,
                Description = "Race-day shoe with ultra-lightweight upper.",
                CategoryId = categories[0].Id,
                Sizes = Sizes(new[] { 7.5, 8.5, 9.5, 10.5, 11.5 })
            },
            new()
            {
                Name = "Urban Canvas",      Brand = "StreetStep", Price = 59.99m,  Stock = 100,
                Description = "Classic canvas sneaker for casual everyday wear.",
                CategoryId = categories[1].Id,
                Sizes = Sizes(new[] { 5.0, 6.0, 7.0, 8.0, 9.0, 10.0, 11.0 })
            },
        };

        context.Shoes.AddRange(shoes);
        context.SaveChanges();
    }

    private static List<ShoeSize> Sizes(double[] sizes) =>
        sizes.Select(s => new ShoeSize { Size = s, Quantity = 10 }).ToList();
}
