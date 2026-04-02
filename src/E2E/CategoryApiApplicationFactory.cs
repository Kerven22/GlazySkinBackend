using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Testcontainers.MsSql;

namespace E2E;

public class CategoryApiApplicationFactory:WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder().Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string?, string>
        {
            ["ConnectionStrings:Default"] = _msSqlContainer.GetConnectionString(),
        }).Build();
        
        builder.UseConfiguration(configuration);
        
        base.ConfigureWebHost(builder);
    }

    public async Task InitializeAsync()
    {
        await _msSqlContainer.StartAsync();
        
        var dbContext = new GlazySkinDbContext(new DbContextOptionsBuilder<GlazySkinDbContext>()
            
            .UseSqlServer(_msSqlContainer.GetConnectionString(), b=>b.MigrationsAssembly(nameof(GlazySkinBackend)))
            .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .Options);

        await dbContext.Database.MigrateAsync();
    }
    

    public new async Task DisposeAsync() => await _msSqlContainer.DisposeAsync();
}