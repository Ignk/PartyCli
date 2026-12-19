using Domain.Models;
using NordVpn.Integration.Abstrations.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NordVpn.Integration.Abstrations.Interfaces
{
    public interface IIntegrationClientService
    {
        Task<IEnumerable<ServerModel>> GetServersListAsync(VpnServerQuery query, CancellationToken cancellationToken = default);
    }
}
