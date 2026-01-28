using FxNet.Test.Application.Interfaces.Auth;
using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Services;
using FxNet.Test.Infrastructure.Auth;
using FxNet.Test.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FxNet.Test.Infrastructure.Extensions;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IJournalRepository, JournalRepository>();
        services.AddScoped<INodeRepository, NodeRepository>();
        services.AddScoped<ITreeRepository, TreeRepository>();

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IJournalService, JournalService>();
        services.AddScoped<ITreeService, TreeService>();
        services.AddScoped<INodeService, NodeService>();

        return  services;
    }
}