using Brasiliense.Api.Middleware;
using Brasiliense.Api.Repositories;
using Brasiliense.Api.Services;
using Brasiliense.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var initializeDevelopmentDatabase = builder.Configuration.GetValue<bool>("Database:InitializeDevelopment");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IAppRepository, EfRepository>();
builder.Services.AddScoped<IRankingRepository, RankingRepository>();
builder.Services.AddScoped<ICidadeService, CidadeService>();
builder.Services.AddScoped<IEdificioService, EdificioService>();
builder.Services.AddScoped<IApartamentoService, ApartamentoService>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (initializeDevelopmentDatabase && app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (await DatabaseMigrator.ApplyForDevelopmentAsync(db))
    {
        await DemoData.SeedAsync(db);
    }
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors("Angular");
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/api/health", () => Results.Ok(new { status = "connected" }));
app.MapControllers();
app.Run();
