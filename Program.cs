using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ShoeStoreContext>(opt =>
    opt.UseInMemoryDatabase("ShoeStoreDb"));

builder.Services.AddScoped<OrderService>();
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Shoe Store API", Version = "v1" });
});

var app = builder.Build();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoeStoreContext>();
    SeedData.Initialize(db);
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();

app.MapControllers();

app.Run("http://localhost:5002");
