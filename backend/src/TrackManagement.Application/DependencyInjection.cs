using Microsoft.Extensions.DependencyInjection;
using TrackManagement.Application.Artists;
using TrackManagement.Application.Dsps;
using TrackManagement.Application.Tracks;

namespace TrackManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IDspService, DspService>();
        return services;
    }
}
