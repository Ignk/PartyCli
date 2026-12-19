using FluentAssertions;
using partycli.Helpers;
using System;
using Xunit;

namespace CLI.UnitTests.Helpers
{
    public class CommandHelperTests
    {
        [Theory]
        [InlineData("--country france", "--country", "france")]
        [InlineData("--protocol TCP", "--protocol", "TCP")]
        public void GetOption_ShouldReturnValue_WhenOptionExists(string arguments, string option, string expectedValue)
        {
            // Arrange
            var args = arguments.Split(' ');

            // Act
            var result = CommandHelper.GetOption(args, option);

            // Assert
            result.Should().Be(expectedValue);
        }

        [Theory]
        [InlineData("", "--country")]
        [InlineData("--protocol TCP", "--country")]
        [InlineData("--country france", "--protocol")]
        [InlineData("--local", "--country")]
        public void GetOption_ShouldReturnNull_WhenOptionDoesNotExist(string arguments, string option)
        {
            // Arrange
            var args = arguments.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Act
            var result = CommandHelper.GetOption(args, option);

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [InlineData("--country", "--country")]
        [InlineData("--protocol", "--protocol")]
        [InlineData("--country --local", "--country")]
        [InlineData("--country --protocol TCP", "--country")]
        [InlineData("--protocol TCP --country", "--country")]
        public void GetOption_ShouldThrowArgumentException_WhenOptionValueIsMissing(string arguments, string option)
        {
            // Arrange
            var args = arguments.Split(' ');

            // Act
            Action act = () => CommandHelper.GetOption(args, option);

            // Assert
            var result = act.Should().Throw<ArgumentException>();
            result.Which.Message.Should().Be($"Missing value for {option}.");
        }

        [Fact]
        public void GetOption_ShouldReturnFirstValue_WhenOptionIsDuplicated()
        {
            // Arrange
            var args = new[] { "--country", "france", "--country", "argentina" };

            // Act
            var result = CommandHelper.GetOption(args, "--country");

            // Assert
            result.Should().Be("france");
        }
    }
}
