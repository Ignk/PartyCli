using Core.Abstractions.Services;
using Core.Services;
using Domain.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Repository.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Core.UnitTests.Services
{
    public class LocalDataServiceTests
    {
        private readonly Mock<IRepository> _repositoryMock;
        private readonly Mock<ILogger<LocalDataService>> _loggerMock;
        private readonly ILocalDataService _sut;

        public LocalDataServiceTests()
        {
            _repositoryMock = new Mock<IRepository>();
            _loggerMock = new Mock<ILogger<LocalDataService>>();
            _sut = new LocalDataService(_repositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetCachedServersAsync_ShouldReturnServers_WhenServersAreCached()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" }, new ServerModel { Name = "France 2" } };
            _repositoryMock.Setup(x => x.Get<IEnumerable<ServerModel>>("serverlist_france_tcp")).ReturnsAsync(servers);

            // Act
            var result = await _sut.GetCachedServersAsync(parameters);

            // Assert
            result.Should().BeEquivalentTo(servers);
            _repositoryMock.Verify(x => x.Get<IEnumerable<ServerModel>>("serverlist_france_tcp"), Times.Once);
        }

        [Fact]
        public async Task GetCachedServersAsync_ShouldReturnNull_WhenCacheIsEmpty()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            _repositoryMock.Setup(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>())).ReturnsAsync((IEnumerable<ServerModel>)null);

            // Act
            var result = await _sut.GetCachedServersAsync(parameters);

            // Assert
            result.Should().BeNull();
            _repositoryMock.Verify(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>()), Times.Once);
        }

        [Theory]
        [InlineData(null, null, "serverlist__")]
        [InlineData("France", null, "serverlist_france_")]
        [InlineData(null, "TCP", "serverlist__tcp")]
        [InlineData("France", "TCP", "serverlist_france_tcp")]
        [InlineData("FRANCE", "UDP", "serverlist_france_udp")]
        [InlineData("france", "tcp", "serverlist_france_tcp")]
        public async Task GetCachedServersAsync_ShouldGenerateCorrectRepositoryKey_WhenParametersAreProvided(string country, string protocol, string expectedKey)
        {
            // Arrange
            var parameters = new ServerParameters(country, protocol);
            string capturedKey = null;
            _repositoryMock.Setup(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>())).Callback<string>(key => capturedKey = key).ReturnsAsync(new List<ServerModel>());

            // Act
            await _sut.GetCachedServersAsync(parameters);

            // Assert
            capturedKey.Should().Be(expectedKey);

            _repositoryMock.Verify(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>()), Times.Once);
        }

        [Theory]
        [InlineData("UnknownCountry", "TCP")]
        [InlineData("France", "UnknownProtocol")]
        [InlineData("UnknownCountry", "UnknownProtocol")]
        public async Task GetCachedServersAsync_ShouldThrowArgumentException_WhenParametersAreInvalid(string country, string protocol)
        {
            // Arrange
            var parameters = new ServerParameters(country, protocol);

            // Act
            Func<Task> act = () => _sut.GetCachedServersAsync(parameters);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
            _repositoryMock.Verify(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCachedServersAsync_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            var exception = new Exception();
            _repositoryMock.Setup(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>())).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetCachedServersAsync(parameters);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _repositoryMock.Verify(x => x.Get<IEnumerable<ServerModel>>(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task SaveServersToLocalCacheAsync_ShouldSaveServers_WhenServersAreProvided()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" }, new ServerModel { Name = "France 2" } };
            _repositoryMock.Setup(x => x.Set<IEnumerable<ServerModel>>(It.IsAny<string>(), It.IsAny<IEnumerable<ServerModel>>(), It.IsAny<TimeSpan>())).Returns(Task.CompletedTask);

            // Act
            await _sut.SaveServersToLocalCacheAsync(parameters, servers);

            // Assert
            _repositoryMock.Verify(x => x.Set<IEnumerable<ServerModel>>("serverlist_france_tcp", servers, TimeSpan.FromDays(1)), Times.Once);
        }

        [Theory]
        [InlineData(null, null, "serverlist__")]
        [InlineData("France", null, "serverlist_france_")]
        [InlineData(null, "TCP", "serverlist__tcp")]
        [InlineData("France", "TCP", "serverlist_france_tcp")]
        [InlineData("FRANCE", "UDP", "serverlist_france_udp")]
        [InlineData("france", "tcp", "serverlist_france_tcp")]
        public async Task SaveServersToLocalCacheAsync_ShouldUseCorrectKeyAndExpiration_WhenParametersAreProvided(string country, string protocol, string expectedKey)
        {
            // Arrange
            var parameters = new ServerParameters(country, protocol);
            var servers = new List<ServerModel>();
            string capturedKey = null;
            TimeSpan? capturedExpiration = null;
            IEnumerable<ServerModel> capturedServers = null;

            _repositoryMock.Setup(x => x.Set(It.IsAny<string>(), It.IsAny<IEnumerable<ServerModel>>(), It.IsAny<TimeSpan?>()))
                .Callback<string, IEnumerable<ServerModel>, TimeSpan?>((key, value, expiration) =>
                {
                    capturedKey = key;
                    capturedServers = value;
                    capturedExpiration = expiration;
                }).Returns(Task.CompletedTask);

            // Act
            await _sut.SaveServersToLocalCacheAsync(parameters, servers);

            // Assert
            capturedKey.Should().Be(expectedKey);
            capturedServers.Should().BeSameAs(servers);
            capturedExpiration.Should().Be(TimeSpan.FromDays(1));
            _repositoryMock.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<IEnumerable<ServerModel>>(), It.IsAny<TimeSpan?>()), Times.Once);
        }

        [Fact]
        public async Task SaveServersToLocalCacheAsync_ShouldSaveEmptyList_WhenNoServersAreProvided()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            var servers = new List<ServerModel>();

            // Act
            await _sut.SaveServersToLocalCacheAsync(parameters, servers);

            // Assert
            _repositoryMock.Verify(x => x.Set<IEnumerable<ServerModel>>("serverlist_france_tcp", servers, TimeSpan.FromDays(1)), Times.Once);
        }

        [Fact]
        public async Task SaveServersToLocalCacheAsync_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            var parameters = new ServerParameters("France", "TCP");
            var servers = new List<ServerModel>();
            var exception = new Exception();
            _repositoryMock.Setup(x => x.Set(It.IsAny<string>(), It.IsAny<IEnumerable<ServerModel>>(), It.IsAny<TimeSpan>())).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.SaveServersToLocalCacheAsync(parameters, servers);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _repositoryMock.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<IEnumerable<ServerModel>>(), It.IsAny<TimeSpan>()), Times.Once);
        }
    }
}
