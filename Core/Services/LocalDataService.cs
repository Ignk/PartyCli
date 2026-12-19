using Core.Abstractions.Services;
using Core.Mappers;
using Domain.Models;
using Microsoft.Extensions.Logging;
using Repository.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Services
{
    public class LocalDataService : ILocalDataService
    {
        private readonly IRepository _repository;
        private readonly ILogger<LocalDataService> _logger;

        public LocalDataService(
            IRepository repository, 
            ILogger<LocalDataService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<ServerModel>> GetCachedServersAsync(ServerParameters parameters)
        {
            ValidateRequestParameters(parameters);
            var repositoryKey = $"serverlist_{parameters.Country}_{parameters.Protocol}".ToLowerInvariant();

            return await _repository.Get<IEnumerable<ServerModel>>(repositoryKey);
        }

        public async Task SaveServersToLocalCacheAsync(ServerParameters parameters, IEnumerable<ServerModel> serverModelList)
        {
            var repositoryKey = $"serverlist_{parameters.Country}_{parameters.Protocol}".ToLowerInvariant();
            await _repository.Set(repositoryKey, serverModelList, TimeSpan.FromDays(1));

            _logger.LogInformation("Saved new server list to local repository: {repositoryKey}", repositoryKey);
        }

        private void ValidateRequestParameters(ServerParameters parameters)
        {
            ProtocolMapper.MapProtocolNameToId(parameters.Protocol);
            CountryMapper.MapCountryNameToId(parameters.Country);
        }
    }
}
