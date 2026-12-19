using Core.Abstractions.Services;
using Core.Services;
using Domain.Models;
using NordVpn.Integration.Abstrations.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using FluentAssertions;
using Xunit;
using Microsoft.Extensions.Logging;
using NordVpn.Integration.Abstrations.Queries;
using System.Threading;


namespace Core.UnitTests.Services
{
    public class ListServersServiceTests
    {
        private readonly Mock<IIntegrationClientService> _integrationClientServiceMock;
        private readonly Mock<ILocalDataService> _localDataServiceMock;
        private readonly Mock<ILogger<ListServersService>> _loggerMock;

        private readonly IListServersService _sut;

        public ListServersServiceTests()
        {
            _integrationClientServiceMock = new Mock<IIntegrationClientService>();
            _localDataServiceMock = new Mock<ILocalDataService>();
            _loggerMock = new Mock<ILogger<ListServersService>>();
            _sut = new ListServersService(_integrationClientServiceMock.Object, _localDataServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnCachedServers_WhenLocalIsTrue()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" }, new ServerModel { Name = "France 2" } };

            _localDataServiceMock.Setup(x => x.GetCachedServersAsync(parameters)).ReturnsAsync(servers);

            // Act
            var result = await _sut.GetServersListAsync(parameters, true);

            // Assert
            result.Should().BeEquivalentTo(servers);

            _localDataServiceMock.Verify(x => x.GetCachedServersAsync(parameters), Times.Once);
            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Never);
            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(It.IsAny<ServerParameters>(), It.IsAny<IEnumerable<ServerModel>>()), Times.Never);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnNull_WhenCachedServersDoNotExist()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");

            _localDataServiceMock.Setup(x => x.GetCachedServersAsync(parameters)).ReturnsAsync((IEnumerable<ServerModel>)null);

            // Act
            var result = await _sut.GetServersListAsync(parameters, true);

            // Assert
            result.Should().BeNull();

            _localDataServiceMock.Verify(x => x.GetCachedServersAsync(parameters), Times.Once);
            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldRetrieveAndCacheServers_WhenLocalIsFalse()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" }, new ServerModel { Name = "France 2" } };

            _integrationClientServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(servers);

            // Act
            var result = await _sut.GetServersListAsync(parameters, false);

            // Assert
            result.Should().BeEquivalentTo(servers);

            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Once);
            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(parameters, servers), Times.Once);
            _localDataServiceMock.Verify(x => x.GetCachedServersAsync(It.IsAny<ServerParameters>()), Times.Never);
        }

        [Theory]
        [InlineData(null, null, null, null)]
        [InlineData("france", null, 74, null)]
        [InlineData(null, "TCP", null, 5)]
        [InlineData(null, "UDP", null, 3)]
        [InlineData(null, "NordLynx", null, 35)]
        [InlineData("france", "TCP", 74, 5)]
        [InlineData("albania", "UDP", 2, 3)]
        [InlineData("argentina", "NordLynx", 10, 35)]
        [InlineData("FRANCE", "tcp", 74, 5)]
        public async Task GetServersListAsync_ShouldPassCorrectQuery_WhenParametersAreProvided(
            string country,
            string protocol,
            int? expectedCountryId,
            int? expectedProtocolId)
        {
            // Arrange
            var parameters = new ServerParameters(country, protocol);
            VpnServerQuery capturedQuery = null;

            _integrationClientServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()))
                .Callback<VpnServerQuery, CancellationToken>((query, cancellationToken) => capturedQuery = query)
                .ReturnsAsync(new List<ServerModel>());

            // Act
            await _sut.GetServersListAsync(parameters, false);

            // Assert
            capturedQuery.Should().NotBeNull();
            capturedQuery.CountryId.Should().Be(expectedCountryId);
            capturedQuery.Protocol.Should().Be(expectedProtocolId);

            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnAndCacheEmptyList_WhenNoServersAreFound()
        {
            // Arrange
            var parameters = new ServerParameters(null, null);
            var servers = new List<ServerModel>();

            _integrationClientServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(servers);

            // Act
            var result = await _sut.GetServersListAsync(parameters, false);

            // Assert
            result.Should().BeEmpty();

            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(parameters, servers), Times.Once);
        }

        [Theory]
        [InlineData("invalid", null)]
        [InlineData(null, "invalid")]
        [InlineData("invalid", "invalid")]
        public async Task GetServersListAsync_ShouldThrowArgumentException_WhenParametersAreInvalid(string country, string protocol)
        {
            // Arrange
            var parameters = new ServerParameters(country, protocol);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(parameters, false);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();

            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Never);
            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(It.IsAny<ServerParameters>(), It.IsAny<IEnumerable<ServerModel>>()), Times.Never);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldThrowException_WhenIntegrationClientFails()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");
            var exception = new Exception();

            _integrationClientServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>())).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(parameters, false);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);

            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(It.IsAny<ServerParameters>(), It.IsAny<IEnumerable<ServerModel>>()), Times.Never);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldThrowException_WhenRetrievingCachedServersFails()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");
            var exception = new Exception();

            _localDataServiceMock.Setup(x => x.GetCachedServersAsync(parameters)).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(parameters, true);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);

            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldThrowException_WhenSavingServersToCacheFails()
        {
            // Arrange
            var parameters = new ServerParameters("france", "TCP");
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" } };
            var exception = new Exception();

            _integrationClientServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(servers);
            _localDataServiceMock.Setup(x => x.SaveServersToLocalCacheAsync(parameters, servers)).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(parameters, false);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);

            _integrationClientServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<VpnServerQuery>(), It.IsAny<CancellationToken>()), Times.Once);
            _localDataServiceMock.Verify(x => x.SaveServersToLocalCacheAsync(parameters, servers), Times.Once);
        }
    }
}
