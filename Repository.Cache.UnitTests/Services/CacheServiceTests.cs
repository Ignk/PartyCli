using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Repository.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Repository.Cache.UnitTests.Services
{
    public class CacheServiceTests
    {
        private readonly IMemoryCache _cache;
        private readonly IRepository _sut;

        public CacheServiceTests()
        {
            _cache = new MemoryCache(new MemoryCacheOptions());
            _sut = new CacheService(_cache);
        }

        [Fact]
        public async Task Get_ShouldReturnCachedValue_WhenKeyExists()
        {
            // Arrange
            var key = "test_key";
            var value = "test_value";
            _cache.Set(key, value);

            // Act
            var result = await _sut.Get<string>(key);

            // Assert
            result.Should().Be(value);
        }

        [Fact]
        public async Task Get_ShouldReturnNull_WhenKeyDoesNotExist()
        {
            // Arrange
            var key = "missing_key";

            // Act
            var result = await _sut.Get<string>(key);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Get_ShouldReturnDefaultValue_WhenKeyDoesNotExistAndTypeIsValueType()
        {
            // Arrange
            var key = "missing_key";

            // Act
            var result = await _sut.Get<int>(key);

            // Assert
            result.Should().Be(0);
        }

        [Fact]
        public async Task Get_ShouldReturnNull_WhenKeyDoesNotExistAndTypeIsNullable()
        {
            // Arrange
            var key = "missing_key";

            // Act
            var result = await _sut.Get<int?>(key);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Set_ShouldStoreValue_WhenExpirationIsNotProvided()
        {
            // Arrange
            var key = "test_key";
            var value = "test_value";

            // Act
            await _sut.Set(key, value);

            // Assert
            _cache.TryGetValue<string>(key, out var result).Should().BeTrue();
            result.Should().Be(value);
        }

        [Fact]
        public async Task Set_ShouldStoreValue_WhenExpirationIsProvided()
        {
            // Arrange
            var key = "test_key";
            var value = "test_value";
            var expiration = TimeSpan.FromDays(1);

            // Act
            await _sut.Set(key, value, expiration);

            // Assert
            _cache.TryGetValue<string>(key, out var result).Should().BeTrue();
            result.Should().Be(value);
        }

        [Fact]
        public async Task Set_ShouldOverwriteExistingValue_WhenKeyAlreadyExists()
        {
            // Arrange
            var key = "test_key";
            var value = "new_value";
            _cache.Set(key, "old_value");

            // Act
            await _sut.Set(key, value);

            // Assert
            _cache.TryGetValue<string>(key, out var result).Should().BeTrue();
            result.Should().Be(value);
        }

        [Fact]
        public async Task Set_ShouldStoreCollection_WhenCollectionIsProvided()
        {
            // Arrange
            var key = "test_key";
            var values = new List<string> { "France", "Germany", "Lithuania" };

            // Act
            await _sut.Set(key, values);

            // Assert
            _cache.TryGetValue<List<string>>(key, out var result).Should().BeTrue();
            result.Should().BeEquivalentTo(values);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task Set_ShouldThrowArgumentOutOfRangeException_WhenExpirationIsInvalid(int seconds)
        {
            // Arrange
            var key = "test_key";
            var value = "test_value";
            var expiration = TimeSpan.FromSeconds(seconds);

            // Act
            Func<Task> act = () => _sut.Set(key, value, expiration);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            _cache.TryGetValue(key, out _).Should().BeFalse();
        }

        [Fact]
        public async Task Remove_ShouldRemoveCachedValue_WhenKeyExists()
        {
            // Arrange
            var key = "test_key";
            _cache.Set(key, "test_value");

            // Act
            await _sut.Remove(key);

            // Assert
            _cache.TryGetValue(key, out _).Should().BeFalse();
        }

        [Fact]
        public async Task Remove_ShouldNotThrowException_WhenKeyDoesNotExist()
        {
            // Arrange
            var key = "missing_key";

            // Act
            Func<Task> act = () => _sut.Remove(key);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task Remove_ShouldNotRemoveOtherValues_WhenKeyIsRemoved()
        {
            // Arrange
            _cache.Set("first_key", "first_value");
            _cache.Set("second_key", "second_value");

            // Act
            await _sut.Remove("first_key");

            // Assert
            _cache.TryGetValue("first_key", out _).Should().BeFalse();
            _cache.TryGetValue<string>("second_key", out var result).Should().BeTrue();
            result.Should().Be("second_value");
        }
    }
}
