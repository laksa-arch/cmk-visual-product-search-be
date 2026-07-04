using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VisualProductSearch.Common.Options;
using VisualProductSearch.Infrastructure.ExternalServices;
using VisualProductSearch.Infrastructure.Persistence;

namespace VisualProductSearch.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<MlServiceOptions>(configuration.GetSection(MlServiceOptions.SectionName));

        services.AddHttpClient<IMlServiceClient, MlServiceClient>((sp, client) =>
        {
            var mlOptions = configuration.GetSection(MlServiceOptions.SectionName).Get<MlServiceOptions>()
                             ?? new MlServiceOptions();
            client.BaseAddress = new Uri(mlOptions.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(mlOptions.TimeoutSeconds);
        });

        return services;
    }
}
