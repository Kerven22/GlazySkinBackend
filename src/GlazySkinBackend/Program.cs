using GlazySkinBackend.Domain.DependencyInjection;
using GlazySkinBackend.Extentions;
using GlazySkinBackend.Storage.DependencyInjection;
using GlazySkinBackend.Stroage.DbContexts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.CustomConfigureSwagger();

builder.Services.AddDomainServices();
builder.Services.AddStorageServices();

builder.Services.AddSqlServer<GlazySkinDbContext>(builder.Configuration.GetConnectionString("Default"),
    b => b.MigrationsAssembly(nameof(GlazySkinBackend)));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
public partial class Program { }; 