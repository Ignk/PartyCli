using Core.Abstractions.Services;
using Core.Mappers;
using Domain.Models;
using Microsoft.Extensions.Logging;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Abstrations.Queries;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Services
{
    public class ListServersService : IListServersService
    {
        private readonly IIntegrationClientService _integrationClientService;
        private readonly ILocalDataService _localDataService;
        private readonly ILogger<ListServersService> _logger;

        public ListServersService(
            IIntegrationClientService integrationClientService, 
            ILocalDataService localDataService,
            ILogger<ListServersService> logger)
        {
            _integrationClientService = integrationClientService;
            _localDataService = localDataService;
            _logger = logger;
        }

        public async Task<IEnumerable<ServerModel>> GetServersListAsync(ServerParameters parameters, bool local, CancellationToken cancellationToken = default)
        {
            try
            {
                if (local)
                {
                    return await _localDataService.GetCachedServersAsync(parameters);
                }
                else
                {
                    return await GetServersFromClientAsync(parameters, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the servers list for country: {country} and protocol: {protocol}. Taken from local cache: {local}", parameters.Country, parameters.Protocol, local);
                throw;
            }
        }

        private async Task<IEnumerable<ServerModel>> GetServersFromClientAsync(ServerParameters parameters, CancellationToken cancellationToken)
        {
            var query = new VpnServerQuery(
                ProtocolMapper.MapProtocolNameToId(parameters.Protocol),
                CountryMapper.MapCountryNameToId(parameters.Country),
                null,
                null,
                null,
                null);

            var serverlist = await _integrationClientService.GetServersListAsync(query, cancellationToken);
            await _localDataService.SaveServersToLocalCacheAsync(parameters, serverlist);

            return serverlist;
        }
    }
}
