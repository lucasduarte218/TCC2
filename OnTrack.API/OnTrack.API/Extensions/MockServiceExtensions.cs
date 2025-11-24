using OnTrack.API.Mock;

namespace OnTrack.API.Extensions;

#if DEBUG
public static class MockServiceExtensions
{
    public static IServiceCollection AddMockServices(this IServiceCollection services)
    {
        services.AddScoped<DeliveryWindowSimulator>();
        return services;
    }
}
#endif