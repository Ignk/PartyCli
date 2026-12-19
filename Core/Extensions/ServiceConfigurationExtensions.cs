using Core.Abstractions.Services;
using Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Extensions
{
    public static class ServiceConfigurationExtensions
    {
        public static void AddCoreServiceConfiguration(this IServiceCollection services)
        {
            services.AddTransient<IListServersService, ListServersService>();
            services.AddTransient<ILocalDataService, LocalDataService>();
            services.AddTransient<IStateService, StateService>();
        }
    }
}
