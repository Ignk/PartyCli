using Microsoft.Extensions.Options;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Abstrations.Queries;
using NordVpn.Integration.Options;
namespace NordVpn.Integration.Services
{
    public class UrlBuilderService : IUrlBuilderService
    {
        private readonly NordVpnSettings _settings;
        public UrlBuilderService(IOptions<NordVpnSettings> options)
        {
            _settings = options.Value;
        }

        public string BuildUrl(VpnServerQuery query)
        {
            var url = _settings.BaseUrl;

            if (query.CountryId.HasValue && query.Protocol.HasValue)
            {
                url += $"?filters[servers_technologies][id]={query.Protocol.Value}&filters[country_id]={query.CountryId.Value}";
            }
            else if (query.CountryId.HasValue)
            {
                url += $"?filters[servers_technologies][id]=35&filters[country_id]={query.CountryId.Value}"; // Assuming 35 is the default protocol ID for country filtering
            }
            else if (query.Protocol.HasValue)
            {
                url += $"?filters[servers_technologies][id]={query.Protocol.Value}";
            }

            return url;
        }
    }
}
