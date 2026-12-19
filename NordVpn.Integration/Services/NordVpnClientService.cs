using Domain.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Abstrations.Queries;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace NordVpn.Integration.Services
{
    public class NordVpnClientService : IIntegrationClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IUrlBuilderService _urlBuilderService;
        private readonly ILogger<NordVpnClientService> _logger;

        public NordVpnClientService(
            HttpClient httpClient, 
            IUrlBuilderService urlBuilderService,
            ILogger<NordVpnClientService> logger)
        {
            _httpClient = httpClient;
            _urlBuilderService = urlBuilderService;
            _logger = logger;
        }

        public async Task<IEnumerable<ServerModel>> GetServersListAsync(VpnServerQuery query, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching NordVpn servers list with query: {query}", query);
            try
            {
                var url = _urlBuilderService.BuildUrl(query);
                var serversJson = await GetServersListFromApiAsync(url, cancellationToken);

                return JsonConvert.DeserializeObject<IEnumerable<ServerModel>>(serversJson);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the servers list from NordVpn.");
                throw;
            }
        }

        private async Task<string> GetServersListFromApiAsync(string url, CancellationToken cancellationToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            using (var response = await _httpClient.SendAsync(request, cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}
