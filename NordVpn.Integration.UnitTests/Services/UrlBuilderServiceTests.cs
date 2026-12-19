using FluentAssertions;
using NordVpn.Integration.Abstrations.Interfaces;
using NordVpn.Integration.Abstrations.Queries;
using NordVpn.Integration.Options;
using NordVpn.Integration.Services;
using Xunit;

namespace NordVpn.Integration.UnitTests.Services
{
    public class UrlBuilderServiceTests
    {
        private const string Url = "https://test.com/v1/servers";
        private readonly IUrlBuilderService _sut;

        public UrlBuilderServiceTests()
        {
            var settings = new NordVpnSettings{ BaseUrl = Url};
            _sut = new UrlBuilderService(Microsoft.Extensions.Options.Options.Create(settings));
        }

        [Theory]
        [InlineData(null, null, "")]
        [InlineData(35, null, "?filters[servers_technologies][id]=35")]
        [InlineData(5, null, "?filters[servers_technologies][id]=5")]
        [InlineData(null, 74, "?filters[servers_technologies][id]=35&filters[country_id]=74")]
        [InlineData(null, 228, "?filters[servers_technologies][id]=35&filters[country_id]=228")]
        [InlineData(5, 74, "?filters[servers_technologies][id]=5&filters[country_id]=74")]
        [InlineData(3, 228, "?filters[servers_technologies][id]=3&filters[country_id]=228")]
        public void BuildUrl_ShouldReturnCorrectUrl_WhenFiltersAreProvided(
            int? protocol,
            int? countryId,
            string expectedQueryString)
        {
            // Arrange
            var query = new VpnServerQuery(protocol, countryId, null, null, null, null);

            // Act
            var result = _sut.BuildUrl(query);

            // Assert
            result.Should().Be(Url + expectedQueryString);
        }
    }
}
