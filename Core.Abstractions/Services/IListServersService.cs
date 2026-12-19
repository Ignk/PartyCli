using Domain.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Abstractions.Services
{
    public interface IListServersService
    {
        Task<IEnumerable<ServerModel>> GetServersListAsync(ServerParameters parameters, bool local, CancellationToken cancellationToken = default);
    }
}
