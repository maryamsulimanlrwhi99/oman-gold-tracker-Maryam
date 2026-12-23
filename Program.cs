var builder = WebApplication.CreateBuilder(args);

// CORS - Allow only our frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();
app.UseCors();

var prices = new List<GoldPrice>
{
    new(18, "18K", 37.20m),
    new(21, "21K", 43.40m),
    new(22, "22K", 45.50m),
    new(24, "24K", 49.60m)
};

var history = new List<object>
{
    new { date = "2026-08-31", price18 = 36.10m, price21 = 42.10m, price22 = 44.10m, price24 = 48.50m },
    new { date = "2026-09-01", price18 = 36.20m, price21 = 42.20m, price22 = 44.20m, price24 = 48.60m },
    new { date = "2026-09-02", price18 = 36.15m, price21 = 42.15m, price22 = 44.15m, price24 = 48.55m },
    new { date = "2026-09-03", price18 = 36.30m, price21 = 42.35m, price22 = 44.35m, price24 = 48.75m },
    new { date = "2026-09-04", price18 = 36.40m, price21 = 42.45m, price22 = 44.45m, price24 = 48.85m },
    new { date = "2026-09-05", price18 = 36.35m, price21 = 42.40m, price22 = 44.40m, price24 = 48.80m },
};

var allowedKarats = new[] { 18, 21, 22, 24 };

// 1. Get all + filter ?karat=21
app.MapGet("/api/goldprices", (int? karat) =>
{
    // Input Validation: karat must be in allowed list
    if (karat.HasValue && !allowedKarats.Contains(karat.Value))
        return Results.BadRequest(new { message = "Karat must be 18, 21, 22 or 24" });

    if (karat.HasValue)
        return Results.Ok(prices.Where(p => p.KaratValue == karat.Value));
    return Results.Ok(prices);
});

// 2. Get by karat - /api/goldprices/24
app.MapGet("/api/goldprices/{karat:int}", (int karat) =>
{
    // Input Validation: reject invalid karat before search
    if (!allowedKarats.Contains(karat))
        return Results.BadRequest(new { message = "Karat must be 18, 21, 22 or 24" });

    var found = prices.FirstOrDefault(p => p.KaratValue == karat);
    return found is null ? Results.NotFound(new { message = $"Gold price for karat {karat} not found" }) : Results.Ok(found);
});

// 3. History
app.MapGet("/api/goldprices/history", () => Results.Ok(history));

app.Run();

record GoldPrice(int KaratValue, string Karat, decimal Price);
