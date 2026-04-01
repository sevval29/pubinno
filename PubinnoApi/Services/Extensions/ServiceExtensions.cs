using PubinnoApi.Data;
using PubinnoApi.Repositories.Implementations;
using PubinnoApi.Repositories.Interfaces;
using PubinnoApi.Services.Implementations;
using PubinnoApi.Services.Interfaces;

namespace PubinnoApi.Extensions;

public static class ServiceExtensions
{
    public static void AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<AppDbContext>();
        services.AddScoped<IPourRepository, PourRepository>();
        services.AddScoped<IPourService, PourService>();
    }
}