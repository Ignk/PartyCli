using Microsoft.Extensions.DependencyInjection;
using Repository.Abstractions;

namespace Repository.Cache.Extensions
{
    public static class ServiceConfigurationExtensions
    {
        public static void AddCacheConfiguration(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddSingleton<IRepository, CacheService>();
        }
    }
}