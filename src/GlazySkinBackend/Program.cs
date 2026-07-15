using System.Reflection;
using GlazySkin.Domain.Authentication;
using GlazySkinBackend.Authentication;
using GlazySkinBackend.Domain.DependencyInjection;
using GlazySkinBackend.Extentions;
using GlazySkinBackend.Middleware;
using GlazySkinBackend.Monitoring;
using GlazySkinBackend.Storage.DependencyInjection;
using Serilog;
using Serilog.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging(b => b.AddSerilog(new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.WithProperty("Envairment", builder.Environment.EnvironmentName)
    .WriteTo.Logger(lc=>lc.Filter.ByExcluding(Matching.FromSource("Microsoft"))
        .WriteTo.OpenSearch(builder.Configuration.GetConnectionString("logs")))
    .WriteTo.Logger(lc=>lc.Filter.ByExcluding(Matching.FromSource("Microsoft"))
        .WriteTo.Console())
    .CreateLogger()));

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.CustomConfigureSwagger();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(config => config.AddMaps(Assembly.GetAssembly(typeof(Program)))); 

builder.Services.AddDomainServices();
builder.Services.AddStorageServices(builder.Configuration.GetConnectionString("Default")!);
builder.Services.Configure<AuthenticationConfiguration>(builder.Configuration.GetSection("Authentication").Bind); 
builder.Services.AddApiMetrics(builder.Configuration);
builder.Services.AddOriginExtentions();
builder.Services.AddScoped<IAuthTokenStorage, AuthTokenStorage>(); 

var app = builder.Build();
app.UseMiddleware<ErrorHandleMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPrometheusScrapingEndpoint();
app.UseCors("myPolicy");

app.UseRouting(); 

app.UseMiddleware<AuthenticationMiddleware>();

app.MapControllers();

app.Run();

public partial class Program{};