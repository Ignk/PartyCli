using CLI.Abstracions;
using Core.Abstractions.Services;
using Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using partycli.Commands;
using System;
using System.Threading.Tasks;
using Xunit;

namespace CLI.UnitTests.Commands
{
    public class StateCommandTests
    {
        private readonly Mock<IConsoleService> _consoleServiceMock;
        private readonly Mock<IStateService> _stateServiceMock;
        private readonly Mock<ILogger<StateCommand>> _loggerMock;

        private readonly ICommand _sut;

        public StateCommandTests()
        {
            _consoleServiceMock = new Mock<IConsoleService>();
            _stateServiceMock = new Mock<IStateService>();
            _loggerMock = new Mock<ILogger<StateCommand>>();
            _sut = new StateCommand(_stateServiceMock.Object, _consoleServiceMock.Object, _loggerMock.Object);
        }

        [Theory]
        [InlineData(State.None)]
        [InlineData(State.ServerList)]
        [InlineData(State.Config)]
        public async Task ExecuteAsync_ShouldDisplayCurrentState_WhenNoArgumentsAreProvided(State expectedState)
        {
            // Arrange
            _stateServiceMock.Setup(x => x.GetState()).ReturnsAsync(expectedState);

            // Act
            await _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            _stateServiceMock.Verify(x => x.GetState(), Times.Once);
            _stateServiceMock.Verify(x => x.SetState(It.IsAny<State>()), Times.Never);
            _consoleServiceMock.Verify(x => x.WriteLine($"Current state: {expectedState}"), Times.Once);
        }

        [Theory]
        [InlineData("none", State.None)]
        [InlineData("server_list", State.ServerList)]
        [InlineData("config", State.Config)]
        public async Task ExecuteAsync_ShouldSetState_WhenStateNameIsValid(string stateName, State expectedState)
        {
            // Arrange
            var args = new[] { "--set", stateName };

            // Act
            await _sut.ExecuteAsync(args);

            // Assert
            _stateServiceMock.Verify(x => x.SetState(expectedState), Times.Once);
            _stateServiceMock.Verify(x => x.GetState(), Times.Never);
            _consoleServiceMock.Verify(x => x.WriteLine($"State set to: {expectedState}"), Times.Once);
        }

        [Theory]
        [InlineData("invalid")]
        [InlineData("unknown")]
        [InlineData("123")]
        public async Task ExecuteAsync_ShouldDisplayError_WhenStateNameIsInvalid(string stateName)
        {
            // Arrange
            var args = new[] { "--set", stateName };

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(args);

            // Assert
            var result = await act.Should().ThrowAsync<ArgumentException>();
            result.Which.Message.Should().Be($"Unknown state name: {stateName}");

            _stateServiceMock.Verify(x => x.SetState(It.IsAny<State>()), Times.Never);
            _stateServiceMock.Verify(x => x.GetState(), Times.Never);
            _consoleServiceMock.Verify(x => x.WriteLine(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData("--set")]
        [InlineData("--unknown")]
        [InlineData("--set --unknown")]
        public async Task ExecuteAsync_ShouldThrowArgumentException_WhenArgumentsAreInvalid(string arguments)
        {
            // Arrange
            var args = arguments.Split(' ');

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(args);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();

            _stateServiceMock.Verify(x => x.GetState(), Times.Never);
            _stateServiceMock.Verify(x => x.SetState(It.IsAny<State>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowException_WhenGettingStateFails()
        {
            // Arrange
            var exception = new Exception();
            _stateServiceMock.Setup(x => x.GetState()).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(Array.Empty<string>());

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _consoleServiceMock.Verify(x => x.WriteLine(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowException_WhenSettingStateFails()
        {
            // Arrange
            var args = new[] { "--set", "server_list" };
            var exception = new Exception();
            _stateServiceMock.Setup(x => x.SetState(State.ServerList)).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.ExecuteAsync(args);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _consoleServiceMock.Verify(x => x.WriteLine(It.IsAny<string>()), Times.Never);
        }
    }
}
