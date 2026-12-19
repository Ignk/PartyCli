using Domain.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Abstrations.Queries;
using NordVpn.Integration.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace NordVpn.Integration.UnitTests.Services
{
    public class NordVpnClientServiceTests
    {
        private const string Url = "https://test.com/";
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly Mock<IUrlBuilderService> _urlBuilderServiceMock;
        private readonly Mock<ILogger<NordVpnClientService>> _loggerMock;
        private readonly HttpClient _httpClient;
        private readonly IIntegrationClientService _sut;

        public NordVpnClientServiceTests()
        {
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _urlBuilderServiceMock = new Mock<IUrlBuilderService>();
            _loggerMock = new Mock<ILogger<NordVpnClientService>>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            _urlBuilderServiceMock.Setup(x => x.BuildUrl(It.IsAny<VpnServerQuery>())).Returns(Url);
            _sut = new NordVpnClientService(_httpClient, _urlBuilderServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnServers_WhenApiReturnsSuccessfulResponse()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            var servers = new List<ServerModel>{new ServerModel { Name = "France 1" } ,new ServerModel { Name = "France 2" }};
            SetupHttpResponse(HttpStatusCode.OK, JsonConvert.SerializeObject(servers));

            // Act
            var result = await _sut.GetServersListAsync(query);

            // Assert
            result.Should().BeEquivalentTo(servers);
            _urlBuilderServiceMock.Verify(x => x.BuildUrl(query), Times.Once);
            VerifyHttpRequest(Url, Times.Once());
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnEmptyList_WhenApiReturnsEmptyArray()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            SetupHttpResponse(HttpStatusCode.OK, "[]");

            // Act
            var result = await _sut.GetServersListAsync(query);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
            _urlBuilderServiceMock.Verify(x => x.BuildUrl(query), Times.Once);
            VerifyHttpRequest(Url, Times.Once());
        }

        [Fact]
        public async Task GetServersListAsync_ShouldReturnNull_WhenApiReturnsJsonNull()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            SetupHttpResponse(HttpStatusCode.OK, "null");

            // Act
            var result = await _sut.GetServersListAsync(query);

            // Assert
            result.Should().BeNull();
            VerifyHttpRequest(Url, Times.Once());
        }

        [Fact]
        public async Task GetServersListAsync_ShouldSendGetRequest_WhenUrlIsBuilt()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            var expectedUrl = "https://test123.com/";
            _urlBuilderServiceMock.Setup(x => x.BuildUrl(query)).Returns(expectedUrl);
            SetupHttpResponse(HttpStatusCode.OK, "[]");

            // Act
            await _sut.GetServersListAsync(query);

            // Assert
            _urlBuilderServiceMock.Verify(x => x.BuildUrl(query), Times.Once);
            VerifyHttpRequest(expectedUrl, Times.Once());
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.InternalServerError)]
        [InlineData(HttpStatusCode.BadGateway)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        public async Task GetServersListAsync_ShouldThrowHttpRequestException_WhenApiReturnsUnsuccessfulResponse(
            HttpStatusCode statusCode)
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            SetupHttpResponse(statusCode, "An error occurred.");

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(query);

            // Assert
            await act.Should().ThrowAsync<HttpRequestException>();
            _urlBuilderServiceMock.Verify(x => x.BuildUrl(query), Times.Once);
            VerifyHttpRequest(Url, Times.Once());
        }

        [Theory]
        [InlineData("invalid json")]
        [InlineData("[{")]
        [InlineData("{\"name\":\"France 1\"}")]
        public async Task GetServersListAsync_ShouldThrowJsonException_WhenApiReturnsInvalidJson(
            string response)
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            SetupHttpResponse(HttpStatusCode.OK, response);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(query);

            // Assert
            await act.Should().ThrowAsync<JsonException>();
            VerifyHttpRequest(Url, Times.Once());
        }

        [Fact]
        public async Task GetServersListAsync_ShouldThrowException_WhenHttpClientFails()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            var exception = new HttpRequestException("Network error.");

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(exception);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(query);

            // Assert
            var result = await act.Should().ThrowAsync<HttpRequestException>();
            result.Which.Should().BeSameAs(exception);
            VerifyHttpRequest(Url, Times.Once());
        }

        [Fact]
        public async Task GetServersListAsync_ShouldThrowException_WhenUrlBuilderFails()
        {
            // Arrange
            var query = new VpnServerQuery(null, null, null, null, null, null);
            var exception = new ArgumentException();

            _urlBuilderServiceMock.Setup(x => x.BuildUrl(query)).Throws(exception);

            // Act
            Func<Task> act = () => _sut.GetServersListAsync(query);

            // Assert
            var result = await act.Should().ThrowAsync<ArgumentException>();
            result.Which.Should().BeSameAs(exception);
            _urlBuilderServiceMock.Verify(x => x.BuildUrl(query), Times.Once);
            _httpMessageHandlerMock.Protected()
                .Verify("SendAsync", Times.Never(), ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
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

        private void VerifyHttpRequest(string expectedUrl, Times times)
        {
            _httpMessageHandlerMock.Protected()
                .Verify(
                    "SendAsync",
                    times,
                    ItExpr.Is<HttpRequestMessage>(request =>
                        request.Method == HttpMethod.Get &&
                        request.RequestUri.AbsoluteUri == expectedUrl),
                    ItExpr.IsAny<CancellationToken>());
        }
    }
}
