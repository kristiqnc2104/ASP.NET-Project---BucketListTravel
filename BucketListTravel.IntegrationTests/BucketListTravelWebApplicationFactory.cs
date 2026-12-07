using BucketListTravel.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BucketListTravel.IntegrationTests
{
    public class BucketListTravelWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
        where TProgram : class
    {
        private readonly string _inMemoryDatabaseName = $"BucketListTravel_InMemory_{Guid.NewGuid():N}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                ServiceDescriptor[] descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(DbContextOptions<BucketListTravelDbContext>) ||
                        (d.ServiceType.IsGenericType &&
                         d.ServiceType.GenericTypeArguments.Contains(typeof(BucketListTravelDbContext))))
                    .ToArray();

                foreach (ServiceDescriptor descriptor in descriptorsToRemove)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<BucketListTravelDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_inMemoryDatabaseName);
                });
            });
        }
    }
}

