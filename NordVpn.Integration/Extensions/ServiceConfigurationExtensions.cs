using Microsoft.Extensions.DependencyInjection;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Services;

namespace NordVpn.Integration.Extensions
{
    public static class ServiceConfigurationExtensions
    {
        public static void AddNordVpnConfiguration(this IServiceCollection services)
        {
            services.AddTransient<IUrlBuilderService, UrlBuilderService>();
            services.AddHttpClient<IIntegrationClientService, NordVpnClientService>();
        }
    }
}
