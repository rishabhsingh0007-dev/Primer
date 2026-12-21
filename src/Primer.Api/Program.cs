using Microsoft.EntityFrameworkCore;
using Primer.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PrimerDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Primer")));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
