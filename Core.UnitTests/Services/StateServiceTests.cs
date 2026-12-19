using Core.Abstractions.Services;
using Core.Services;
using Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Repository.Abstractions;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Core.UnitTests.Services
{
    public class StateServiceTests
    {
        private readonly Mock<IRepository> _repositoryMock;
        private readonly Mock<ILogger<StateService>> _loggerMock;

        private readonly IStateService _sut;

        public StateServiceTests()
        {
            _repositoryMock = new Mock<IRepository>();
            _loggerMock = new Mock<ILogger<StateService>>();
            _sut = new StateService(_repositoryMock.Object, _loggerMock.Object);
        }

        [Theory]
        [InlineData(State.None)]
        [InlineData(State.Config)]
        [InlineData(State.ServerList)]
        public async Task GetState_ShouldReturnCachedState_WhenStateExists(State state)
        {
            // Arrange
            _repositoryMock.Setup(x => x.Get<State?>("state")).ReturnsAsync((State?)state);

            // Act
            var result = await _sut.GetState();

            // Assert
            result.Should().Be(state);
            _repositoryMock.Verify(x => x.Get<State?>("state"), Times.Once);
        }

        [Fact]
        public async Task GetState_ShouldReturnDefaultState_WhenStateDoesNotExist()
        {
            // Arrange
            _repositoryMock.Setup(x => x.Get<State?>("state")).ReturnsAsync((State?)null);

            // Act
            var result = await _sut.GetState();

            // Assert
            result.Should().Be(State.None);
            _repositoryMock.Verify(x => x.Get<State?>("state"), Times.Once);
            _repositoryMock.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<State>(), It.IsAny<TimeSpan?>()), Times.Never);
        }

        [Fact]
        public async Task GetState_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            var exception = new Exception();
            _repositoryMock.Setup(x => x.Get<State?>("state")).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetState();

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _repositoryMock.Verify(x => x.Get<State?>("state"), Times.Once);
        }

        [Theory]
        [InlineData(State.None)]
        [InlineData(State.Config)]
        [InlineData(State.ServerList)]
        public async Task SetState_ShouldSaveStateWithoutExpiration_WhenStateIsProvided(State state)
        {
            // Arrange
            _repositoryMock.Setup(x => x.Set("state", state, null)).Returns(Task.CompletedTask);

            // Act
            await _sut.SetState(state);

            // Assert
            _repositoryMock.Verify(x => x.Set("state", state, null), Times.Once);
        }

        [Fact]
        public async Task SetState_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            var exception = new Exception();
            _repositoryMock.Setup(x => x.Set("state", State.ServerList, null)).ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.SetState(State.ServerList);

            // Assert
            var result = await act.Should().ThrowAsync<Exception>();
            result.Which.Should().BeSameAs(exception);
            _repositoryMock.Verify(x => x.Set("state", State.ServerList, null), Times.Once);
        }
    }
}
