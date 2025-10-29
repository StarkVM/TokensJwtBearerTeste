using JwtBearer.Services;
using JwtBearer.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<TokenService>();

var app = builder.Build();

app.MapGet("/", (TokenService service) =>
    service.Generate(
        new User(1,
            "testeviktor@gmail.com",
            "12354",
            new[] { "student", "premium" } )));


app.Run();
