var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/product-reviews/{id}", (string id) =>
{
    return Results.Ok(new
    {
        ProductId = id,
        Reviews = new[]
        {
            new { User = "Anna", Rating = 5, Text = "Супер!" },
            new { User = "Ivan", Rating = 4, Text = "Норм" }
        }
    });
});

app.Run();