using NordVpn.Integration.Abstrations.Queries;

namespace NordVpn.Integration.Abstrations.Interfaces
{
    public interface IUrlBuilderService
    {
        string BuildUrl(VpnServerQuery query);
    }
}
