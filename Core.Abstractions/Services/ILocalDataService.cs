using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Abstractions.Services
{
    public interface ILocalDataService
    {
        Task<IEnumerable<ServerModel>> GetCachedServersAsync(ServerParameters parameters);
        Task SaveServersToLocalCacheAsync(ServerParameters parameters, IEnumerable<ServerModel> serverModelList);
    }
}
