var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/cards", () => 
    Results.Ok(new {CardNumber = "**** 4567", Type = "Mastercard", Pod = Environment.MachineName}));

app.Run();
