using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NordicGrid.Api.Data;

namespace NordicGrid.Tests;

public sealed class NordicGridApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"NordicGridTestDb_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<NordicGridDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<NordicGridDbContext>>();

            services.AddDbContext<NordicGridDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
