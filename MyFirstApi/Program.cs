using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

// Setup the Builder
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddDbContext<GameDbContext>(options => options.UseSqlite("Data Source=game.db"));

// Setup the App
var app = builder.Build();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapPost("/cash/{id:int}", async (GameDbContext db, int id) => {
    var playerMoney = await db.money
    .Where(m => m.Id == id)
    .FirstOrDefaultAsync();

    // Checks that the money doesnt exists
    if (playerMoney == null)
    {
        playerMoney = new Money
        {
            Id = id,
            Cash = 0,
        };
        db.money.Add(playerMoney);
    }

    playerMoney.Cash += 10;
    
    await db.SaveChangesAsync();
    return Results.Ok(playerMoney);
});

app.MapGet("/cash/{id:int}", async (GameDbContext db, int id) => {
    var playerMoney = await db.money
    .Where(m => m.Id == id)
    .FirstOrDefaultAsync();

    if (playerMoney == null)
    {
        playerMoney = new Money
        {
            Id = id,
            Cash = 0,
        };
        db.Add(playerMoney);
    }

    await db.SaveChangesAsync();
    return Results.Ok(playerMoney);
});

app.Run();