var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/accounts/{id}", (string id) => 
    Results.Ok(new { AccountId = id, Balance = 5400.50, Pod = Environment.MachineName }));

app.Run();
