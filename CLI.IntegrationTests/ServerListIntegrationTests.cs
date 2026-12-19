using CLI.Abstracions;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Moq.Protected;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Services;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using partycli;

public class ServerListIntegrationTests : IDisposable
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly ServiceProvider _serviceProvider;
    private readonly StringWriter _consoleOutput;
    private readonly TextWriter _originalOutput;
    private readonly ICommandDispatcher _sut;

    public ServerListIntegrationTests()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _originalOutput = Console.Out;
        _consoleOutput = new StringWriter();

        var services = new ServiceCollection();
        services.ConfigureServices();
        services.AddHttpClient<IIntegrationClientService, NordVpnClientService>()
            .ConfigurePrimaryHttpMessageHandler(() => _httpMessageHandlerMock.Object);
        _serviceProvider = services.BuildServiceProvider();
        _sut = _serviceProvider.GetRequiredService<ICommandDispatcher>();

        Console.SetOut(_consoleOutput);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnCachedServers_WhenServersWerePreviouslyRetrieved()
    {
        // Arrange
        var response = File.ReadAllText(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fixtures", "servers.json"));

        SetupHttpResponse(HttpStatusCode.OK, response);

        // Act
        await _sut.ExecuteAsync(new[] { "state", "--set", "server_list" });
        await _sut.ExecuteAsync(new[] { "server_list", "--country", "france" });

        var apiOutput = _consoleOutput.ToString();
        _consoleOutput.GetStringBuilder().Clear();

        await _sut.ExecuteAsync(new[] { "server_list", "--country", "france", "--local" });

        var cachedOutput = _consoleOutput.ToString();

        // Assert
        apiOutput.Should().Contain("France #1");
        apiOutput.Should().Contain("France #2");
        apiOutput.Should().Contain("Total servers: 2");

        cachedOutput.Should().Contain("France #1");
        cachedOutput.Should().Contain("France #2");
        cachedOutput.Should().Contain("Total servers: 2");

        VerifyHttpRequest(Times.Once());
    }

    [Fact]
    public async Task ExecuteAsync_ShouldNotCallApi_WhenStateIsInvalid()
    {
        // Arrange
        var args = new[] { "server_list", "--country", "france" };

        // Act
        await _sut.ExecuteAsync(args);

        // Assert
        var output = _consoleOutput.ToString();

        output.Should().Contain("CLI must be on server list state");

        VerifyHttpRequest(Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync_ShouldNotCallApi_WhenLocalCacheIsEmpty()
    {
        // Arrange
        await _sut.ExecuteAsync(new[] { "state", "--set", "server_list" });

        // Act
        await _sut.ExecuteAsync(new[] { "server_list", "--local" });

        // Assert
        var output = _consoleOutput.ToString();

        output.Should().Contain("No servers found.");

        VerifyHttpRequest(Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync_ShouldHandleError_WhenApiReturnsUnsuccessfulResponse()
    {
        // Arrange
        SetupHttpResponse(HttpStatusCode.InternalServerError, "Internal server error");

        await _sut.ExecuteAsync(new[] { "state", "--set", "server_list" });

        // Act
        await _sut.ExecuteAsync(new[] { "server_list" });

        // Assert
        var output = _consoleOutput.ToString();

        output.Should().Contain("An error occurred while executing the command.");

        VerifyHttpRequest(Times.Once());
    }

    private void SetupHttpResponse(HttpStatusCode statusCode, string content)
    {
        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
    }

    private void VerifyHttpRequest(Times times)
    {
        _httpMessageHandlerMock.Protected()
            .Verify("SendAsync", times, ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
    }

    public void Dispose()
    {
        Console.SetOut(_originalOutput);
        _consoleOutput.Dispose();
        _serviceProvider.Dispose();
    }
}