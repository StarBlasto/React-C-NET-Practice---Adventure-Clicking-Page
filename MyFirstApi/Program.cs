var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddSingleton<Random>();

var app = builder.Build();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapPost("/Roll", (Random r) =>
{
    int num = r.Next(1, 7);
    return Results.Ok(new { num = num});
});

app.Run();