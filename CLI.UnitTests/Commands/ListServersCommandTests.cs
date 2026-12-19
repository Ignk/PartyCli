using CLI.Abstracions;
using Core.Abstractions.Services;
using Domain.Enums;
using Domain.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using partycli.Commands;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using ICommand = CLI.Abstracions.ICommand;

namespace CLI.UnitTests.Commands
{
    public class ListServersCommandTests
    {
        private readonly Mock<IConsoleService> _consoleServiceMock;
        private readonly Mock<IListServersService> _listServersServiceMock;
        private readonly Mock<IStateService> _stateServiceMock;
        private readonly Mock<ILogger<ListServersCommand>> _loggerMock;

        private readonly ICommand _sut;

        public ListServersCommandTests()
        {
            _consoleServiceMock = new Mock<IConsoleService>();
            _listServersServiceMock = new Mock<IListServersService>();
            _stateServiceMock = new Mock<IStateService>();
            _loggerMock = new Mock<ILogger<ListServersCommand>>();

            _stateServiceMock.Setup(x => x.GetState()).ReturnsAsync(State.ServerList);

            _sut = new ListServersCommand(
                _consoleServiceMock.Object,
                _listServersServiceMock.Object,
                _stateServiceMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotRetrieveServers_WhenStateIsInvalid()
        {
            // Arrange
            _stateServiceMock.Setup(x => x.GetState()).ReturnsAsync(State.None);

            // Act
            await _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            _consoleServiceMock.Verify(x => x.WriteLine("CLI must be on server list state to execute this command."), Times.Once);
            _listServersServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<ServerParameters>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()),Times.Never);
            _consoleServiceMock.Verify(x => x.DisplayServerList(It.IsAny<IEnumerable<ServerModel>>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDisplayServers_WhenStateIsValid()
        {
            // Arrange
            var servers = new List<ServerModel> { new ServerModel { Name = "France 1" }, new ServerModel { Name = "France 2" }};
            _listServersServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<ServerParameters>(), false, It.IsAny<CancellationToken>())).ReturnsAsync(servers);

            // Act
            await _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            _consoleServiceMock.Verify(x => x.DisplayServerList(servers), Times.Once);
        }

        [Theory]
        [InlineData("", null, null, false)]
        [InlineData("--country france", "france", null, false)]
        [InlineData("--protocol TCP", null, "TCP", false)]
        [InlineData("--local", null, null, true)]
        [InlineData("--LOCAL", null, null, true)]
        [InlineData("--country france --local", "france", null, true)]
        [InlineData("--protocol UDP --local", null, "UDP", true)]
        [InlineData("--country france --protocol TCP", "france", "TCP", false)]
        [InlineData("--protocol TCP --country france --local", "france", "TCP", true)]
        public async Task ExecuteAsync_ShouldPassCorrectParameters_WhenArgumentsAreProvided(
            string arguments,
            string expectedCountry,
            string expectedProtocol,
            bool expectedLocal)
        {
            // Arrange
            ServerParameters capturedParameters = null;
            bool? capturedLocal = null;
            var args = arguments.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                
            _listServersServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<ServerParameters>(),It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Callback<ServerParameters, bool, CancellationToken>((parameters, local, cancellationToken) =>
                {
                    capturedParameters = parameters;
                    capturedLocal = local;
                }).ReturnsAsync(new List<ServerModel>());

            // Act
            await _sut.ExecuteAsync(args);

            // Assert
            capturedParameters.Should().NotBeNull();
            capturedParameters.Country.Should().Be(expectedCountry);
            capturedParameters.Protocol.Should().Be(expectedProtocol);
            capturedLocal.Should().Be(expectedLocal);

            _listServersServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<ServerParameters>(),It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDisplayEmptyList_WhenNoServersAreFound()
        {
            // Arrange
            var servers = new List<ServerModel>();

            _listServersServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<ServerParameters>(),It.IsAny<bool>(), It.IsAny<CancellationToken>())).ReturnsAsync(servers);

            // Act
            await _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            _consoleServiceMock.Verify(x => x.DisplayServerList(servers), Times.Once);
        }

        [Theory]
        [InlineData("--country")]
        [InlineData("--protocol")]
        [InlineData("--unknown")]
        [InlineData("--country --local")]
        public async Task ExecuteAsync_ShouldThrowArgumentException_WhenArgumentsAreInvalid(string arguments)
        {
            // Arrange
            var args = arguments.Split(' ');

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(args);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();

            _listServersServiceMock.Verify(x => x.GetServersListAsync(It.IsAny<ServerParameters>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowException_WhenServerServiceFails()
        {
            // Arrange
            var exception = new Exception();
            _listServersServiceMock.Setup(x => x.GetServersListAsync(It.IsAny<ServerParameters>(), It.IsAny<bool>(), It.IsAny<CancellationToken>())).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _consoleServiceMock.Verify(x => x.DisplayServerList(It.IsAny<IEnumerable<ServerModel>>()),Times.Never);
        }
    }
}
